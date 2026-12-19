namespace SupermarketSystem.Repositories;

using System.Data;
using System.Globalization;
using Dapper;
using SupermarketSystem.Connection;
using SupermarketSystem.DTOs;
using SupermarketSystem.Entities;

public sealed class BackendRepository
{
    private readonly DatabaseConnection _databaseConnection;

    public BackendRepository(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    public async Task<string?> GetUserTypeAsync(string username)
    {
        const string sql = "SELECT dbo.getUserType(@username);";
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteScalarAsync<string?>(sql, new { username });
    }

    public async Task<IReadOnlyList<EmployeeAndBonus>> GetEmployeesAndBonusesAsync(
        int? branchId = null,
        int? warehouseId = null)
    {
        const string sql = """
            SELECT
                e.employeeID AS EmployeeId,
                e.name AS Name,
                e.basePay AS Salary,
                e.branchID AS BranchId,
                e.warehouseID AS WarehouseId,
                CASE
                    WHEN d.employeeID IS NOT NULL THEN 'DeliveryMan'
                    WHEN m.employeeID IS NOT NULL THEN 'Manager'
                    ELSE 'Otherstaff'
                END AS EmployeeType,
                d.vehicle AS Vehicle,
                COALESCE(b.amount, 0) AS BonusAmount,
                COALESCE(b.date, CAST(GETDATE() AS datetime2)) AS BonusDate
            FROM Employee e
            LEFT JOIN Manager m ON m.employeeID = e.employeeID
            LEFT JOIN DeliveryMan d ON d.employeeID = e.employeeID
            OUTER APPLY (
                SELECT TOP (1) bonus.date, bonus.amount
                FROM Bonus bonus
                WHERE bonus.employeeID = e.employeeID
                ORDER BY bonus.date DESC
            ) b
            WHERE e.isDeleted = 0
                AND (@branchID IS NULL OR e.branchID = @branchID)
                AND (@warehouseID IS NULL OR e.warehouseID = @warehouseID);
            """;

        await using var connection = _databaseConnection.CreateConnection();
        var rows = await connection.QueryAsync<EmployeeBonusRow>(
            sql,
            new { branchID = branchId, warehouseID = warehouseId });

        return rows.Select(row =>
        {
            EmploymentLocationId? locationId = row.BranchId is int rowBranchId
                ? new EmploymentLocationId(EmploymentLocationType.Branch, rowBranchId)
                : row.WarehouseId is int rowWarehouseId
                    ? new EmploymentLocationId(EmploymentLocationType.Warehouse, rowWarehouseId)
                    : null;

            Employee employee = row.EmployeeType switch
            {
                "Manager" => new Manager(row.EmployeeId, row.Name, row.Salary, locationId),
                "DeliveryMan" => new DeliveryMan(
                    row.EmployeeId,
                    row.Name,
                    row.Salary,
                    locationId,
                    row.Vehicle ?? throw new InvalidOperationException(
                        $"Delivery employee {row.EmployeeId} has no vehicle.")),
                "Otherstaff" => new Otherstaff(row.EmployeeId, row.Name, row.Salary, locationId),
                _ => throw new InvalidOperationException(
                    $"Unknown employee type '{row.EmployeeType}'.")
            };

            return new EmployeeAndBonus(
                employee,
                new Bonus(row.EmployeeId, row.BonusDate, row.BonusAmount));
        }).ToArray();
    }

    public async Task<IEnumerable<dynamic>> GetMonthlyPayrollBranchAsync(int? branchId)
    {
        const string sql = "SELECT * FROM dbo.getMonthlyPayrollBranch(@branchID);";
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QueryAsync<dynamic>(sql, new { branchID = branchId });
    }

    public async Task<decimal> GetMonthlyPayrollAsync(EmploymentLocationId locationId)
    {
        const string sql = """
            SELECT COALESCE(SUM(e.basePay + COALESCE(monthlyBonus.amount, 0)), 0)
            FROM Employee e
            OUTER APPLY (
                SELECT SUM(b.amount) AS amount
                FROM Bonus b
                WHERE b.employeeID = e.employeeID
                    AND b.date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                    AND b.date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            ) monthlyBonus
            WHERE e.isDeleted = 0
                AND (
                    (@isBranch = 1 AND e.branchID = @locationId)
                    OR (@isBranch = 0 AND e.warehouseID = @locationId)
                );
            """;

        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteScalarAsync<decimal>(
            sql,
            new
            {
                isBranch = locationId.Type == EmploymentLocationType.Branch,
                locationId = locationId.Id
            });
    }

    public async Task<IEnumerable<dynamic>> GetItemsQuantityBranchAsync(int? branchId = null)
    {
        const string sql = "SELECT * FROM dbo.getItemsQuantityBranch(@branchID);";
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QueryAsync<dynamic>(sql, new { branchID = branchId });
    }

    public async Task<IEnumerable<dynamic>> GetItemsQuantityWarehouseAsync(int warehouseId)
    {
        const string sql = "SELECT * FROM dbo.getItemsQuantityWarehouse(@warehouseID);";
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QueryAsync<dynamic>(sql, new { warehouseID = warehouseId });
    }

    public async Task<Branch?> GetBranchAsync(int branchId)
    {
        const string sql = """
            SELECT
                branchID AS Id,
                location AS Location,
                managerID AS ManagerId,
                CAST(1 AS bit) AS IsOperational
            FROM dbo.getBranch(@branchID);
            """;

        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Branch>(sql, new { branchID = branchId });
    }

    public async Task<IReadOnlyList<OnlineOrder>> GetOnlinePurchasesBranchAsync(int branchId)
    {
        const string sql = """
            SELECT
                online.receiptID AS Id,
                receipt.date AS Date,
                COALESCE(SUM(item.price * receiptItem.quantity), 0) AS Total,
                source.branchID AS BranchId,
                online.status AS Status,
                online.customerID AS CustomerId,
                online.deliveredBy AS DeliveryManId,
                online.paidWith AS PaymentMethodId
            FROM dbo.getOnlinePurchasesBranch(@branchID) online
            JOIN Receipt receipt ON receipt.receiptID = online.receiptID
            JOIN SourcedFrom source ON source.receiptID = online.receiptID
            LEFT JOIN ReceiptHas receiptItem ON receiptItem.receiptID = online.receiptID
            LEFT JOIN Item item ON item.itemID = receiptItem.itemID
            GROUP BY
                online.receiptID,
                receipt.date,
                source.branchID,
                online.status,
                online.customerID,
                online.deliveredBy,
                online.paidWith;
            """;

        await using var connection = _databaseConnection.CreateConnection();
        var rows = await connection.QueryAsync<OnlineOrderRow>(sql, new { branchID = branchId });

        return rows.Select(row => new OnlineOrder(
            row.Id,
            row.Date,
            row.Total,
            row.BranchId,
            ParseOnlineOrderStatus(row.Status),
            row.CustomerId,
            row.DeliveryManId,
            row.PaymentMethodId)).ToArray();
    }

    public async Task<IReadOnlyList<ReceiptWithCustomer>> GetOnSitePurchasesBranchAsync(int branchId)
    {
        const string sql = """
            SELECT
                onsite.receiptID AS Id,
                receipt.date AS Date,
                COALESCE(SUM(item.price * receiptItem.quantity), 0) AS Total,
                source.branchID AS BranchId,
                onsite.customerID AS CustomerId
            FROM dbo.getOnSitePurchasesBranch(@branchID) onsite
            JOIN Receipt receipt ON receipt.receiptID = onsite.receiptID
            JOIN SourcedFrom source ON source.receiptID = onsite.receiptID
            LEFT JOIN ReceiptHas receiptItem ON receiptItem.receiptID = onsite.receiptID
            LEFT JOIN Item item ON item.itemID = receiptItem.itemID
            GROUP BY
                onsite.receiptID,
                receipt.date,
                source.branchID,
                onsite.customerID;
            """;

        await using var connection = _databaseConnection.CreateConnection();
        var rows = await connection.QueryAsync<OnSiteReceiptRow>(sql, new { branchID = branchId });

        return rows.Select(row => new ReceiptWithCustomer(
            row.Id,
            row.Date,
            row.Total,
            row.BranchId,
            row.CustomerId)).ToArray();
    }

    public async Task<IReadOnlyList<QuantisedItem>> GetItemsInReceiptAsync(int receiptId)
    {
        const string sql = """
            SELECT
                item.itemID AS Id,
                item.name AS Name,
                item.price AS Price,
                receiptItem.quantity AS Quantity
            FROM dbo.getItemsInReceipt(@receiptID) item
            JOIN ReceiptHas receiptItem
                ON receiptItem.receiptID = @receiptID
                AND receiptItem.itemID = item.itemID;
            """;

        await using var connection = _databaseConnection.CreateConnection();
        var rows = await connection.QueryAsync<ReceiptItemRow>(sql, new { receiptID = receiptId });
        return rows
            .Select(row => new QuantisedItem(
                new Item(row.Id, row.Price, row.Name),
                row.Quantity))
            .ToArray();
    }

    // Query 10: dbo.getItems (for GetItemCatalog)
    public async Task<IEnumerable<Item>> GetItemsAsync()
    {
        const string sql = """
            SELECT
                itemID AS Id,
                name AS Name,
                price AS Price
            FROM dbo.getItems();
            """;

        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QueryAsync<Item>(sql);
    }

    public async Task<Customer?> GetCustomerAsync(int customerId)
    {
        const string sql = """
            SELECT
                customerID AS Id,
                name AS Name,
                location AS Location,
                points AS Points
            FROM dbo.getCustomer(@customerID);
            """;

        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { customerID = customerId });
    }

    public async Task<BranchOverview?> GetBranchOverviewAsync(int branchId)
    {
        const string sql = """
            DECLARE @periodEnd datetime2 = GETDATE();
            DECLARE @periodStart datetime2 = DATEADD(MONTH, -1, @periodEnd);

            SELECT
                branchData.branchID AS BranchId,
                branchData.location AS Location,
                (SELECT COUNT(*)
                 FROM Employee e
                 WHERE e.branchID = @branchID AND e.isDeleted = 0) AS TotalEmployees,
                COALESCE((
                    SELECT SUM(Salary)
                    FROM dbo.getMonthlyPayrollBranch(@branchID)
                ), 0) AS PayrollThisMonth,
                COALESCE((
                    SELECT SUM(quantity)
                    FROM dbo.getItemsQuantityBranch(@branchID)
                ), 0) AS TotalItems,
                CAST(1 AS bit) AS IsOperational,
                'All systems operational' AS OperationalStatusReason,
                receipts.TotalCount AS TotalReceiptsAndOrdersPastMonth,
                COALESCE(receipts.Revenue, 0) AS RevenuePastMonth,
                CAST(
                    CASE WHEN receipts.TotalCount = 0 THEN 0
                    ELSE 100.0 * receipts.OnlineCount / receipts.TotalCount
                    END AS decimal(5, 1)
                ) AS OnlineOrderPercentage,
                (SELECT COUNT(*)
                 FROM dbo.getActiveStockRequests(@branchID)) AS ActiveStockRequests
            FROM dbo.getBranch(@branchID) branchData
            CROSS APPLY (
                SELECT
                    COUNT(DISTINCT receipt.receiptID) AS TotalCount,
                    COUNT(DISTINCT online.receiptID) AS OnlineCount,
                    COALESCE(SUM(item.price * receiptItem.quantity), 0) AS Revenue
                FROM SourcedFrom source
                JOIN Receipt receipt ON receipt.receiptID = source.receiptID
                LEFT JOIN OnlineReceipt online ON online.receiptID = receipt.receiptID
                LEFT JOIN ReceiptHas receiptItem ON receiptItem.receiptID = receipt.receiptID
                LEFT JOIN Item item ON item.itemID = receiptItem.itemID
                WHERE source.branchID = @branchID
                    AND receipt.date >= @periodStart
                    AND receipt.date < @periodEnd
            ) receipts;
            """;

        await using var connection = _databaseConnection.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<BranchOverview>(sql, new { branchID = branchId });
    }

    public async Task<WarehouseOverview?> GetWarehouseOverviewAsync(int warehouseId)
    {
        const string sql = """
            DECLARE @thisMonthStart date = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
            DECLARE @nextMonthStart date = DATEADD(MONTH, 1, @thisMonthStart);
            DECLARE @lastMonthStart date = DATEADD(MONTH, -1, @thisMonthStart);
            DECLARE @previousMonthStart date = DATEADD(MONTH, -2, @thisMonthStart);

            SELECT
                warehouse.warehouseID AS WarehouseId,
                COALESCE((
                    SELECT SUM(item.price * stock.quantity)
                    FROM WarehouseHas stock
                    JOIN Item item ON item.itemID = stock.itemID AND item.isDeleted = 0
                    WHERE stock.warehouseID = warehouse.warehouseID
                ), 0) AS TotalStockValue,
                (
                    SELECT COUNT(*)
                    FROM InternalStockRequest request
                    JOIN StockRequest stockRequest ON stockRequest.requestID = request.requestID
                    WHERE request.source = warehouse.warehouseID
                        AND stockRequest.status = 'Completed'
                        AND stockRequest.dateDismissed >= @lastMonthStart
                        AND stockRequest.dateDismissed < @thisMonthStart
                ) AS OrdersFulfilledLastMonth,
                (
                    SELECT COUNT(*)
                    FROM InternalStockRequest request
                    JOIN StockRequest stockRequest ON stockRequest.requestID = request.requestID
                    WHERE request.source = warehouse.warehouseID
                        AND stockRequest.status = 'Completed'
                        AND stockRequest.dateDismissed >= @previousMonthStart
                        AND stockRequest.dateDismissed < @lastMonthStart
                ) AS OrdersFulfilledPreviousMonth,
                COALESCE((
                    SELECT SUM(item.price * requestItem.amount)
                    FROM InternalStockRequest request
                    JOIN StockRequest stockRequest ON stockRequest.requestID = request.requestID
                    JOIN RequestContains requestItem ON requestItem.requestID = request.requestID
                    JOIN Item item ON item.itemID = requestItem.itemID AND item.isDeleted = 0
                    WHERE request.source = warehouse.warehouseID
                        AND stockRequest.status = 'Completed'
                        AND stockRequest.dateDismissed >= @thisMonthStart
                        AND stockRequest.dateDismissed < @nextMonthStart
                ), 0) AS OrdersShippedValueThisMonth,
                COALESCE((
                    SELECT SUM(item.price * requestItem.amount)
                    FROM InternalStockRequest request
                    JOIN StockRequest stockRequest ON stockRequest.requestID = request.requestID
                    JOIN RequestContains requestItem ON requestItem.requestID = request.requestID
                    JOIN Item item ON item.itemID = requestItem.itemID AND item.isDeleted = 0
                    WHERE request.source = warehouse.warehouseID
                        AND stockRequest.status = 'Completed'
                        AND stockRequest.dateDismissed >= @lastMonthStart
                        AND stockRequest.dateDismissed < @thisMonthStart
                ), 0) AS OrdersShippedValuePreviousMonth
            FROM Warehouse warehouse
            WHERE warehouse.warehouseID = @warehouseID
                AND warehouse.isDeleted = 0;
            """;

        await using var connection = _databaseConnection.CreateConnection();
        var row = await connection.QuerySingleOrDefaultAsync<WarehouseOverviewRow>(
            sql,
            new { warehouseID = warehouseId });

        return row is null
            ? null
            : new WarehouseOverview(
                row.WarehouseId,
                row.TotalStockValue,
                row.OrdersFulfilledLastMonth,
                FormatComparison(row.OrdersFulfilledLastMonth, row.OrdersFulfilledPreviousMonth),
                row.OrdersShippedValueThisMonth,
                FormatComparison(row.OrdersShippedValueThisMonth, row.OrdersShippedValuePreviousMonth));
    }

    public async Task<int> DeleteCustomerAsync(int customerId)
    {
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteAsync(
            "dbo.deleteCustomer",
            new { customerID = customerId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> DeleteEmployeeAsync(int employeeId)
    {
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteAsync(
            "dbo.DeleteEmployee",
            new { employeeId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateInternalStockRequestAsync(int destination, int id)
    {
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteAsync(
            "dbo.CreateInternalStockRequest",
            new { Destination = destination, Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateDiscountForBranchAsync(int branchId, double amount, int id)
    {
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteAsync(
            "dbo.CreateDiscountForBranch",
            new { BranchId = branchId, amount, Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> ApplyDiscountInBranchAsync(int branchId, int discountId)
    {
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteAsync(
            "dbo.ApplyDiscountInBranch",
            new { branchID = branchId, discountID = discountId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> UnapplyDiscountInBranchAsync(int branchId, int discountId)
    {
        await using var connection = _databaseConnection.CreateConnection();
        return await connection.ExecuteAsync(
            "dbo.UnapplyDiscountInBranch",
            new { BranchId = branchId, discountId },
            commandType: CommandType.StoredProcedure);
    }

    private static OnlineOrderStatus ParseOnlineOrderStatus(string status) => status switch
    {
        "Pending" => OnlineOrderStatus.Preparing,
        "Shipped" => OnlineOrderStatus.OutForDelivery,
        "Delivered" => OnlineOrderStatus.Delivered,
        "Cancelled" => OnlineOrderStatus.Cancelled,
        _ => throw new InvalidOperationException($"Unknown online order status '{status}'.")
    };

    private static string FormatComparison(decimal current, decimal previous)
    {
        if (previous == 0)
        {
            return current == 0 ? "No change from previous month" : "New activity this month";
        }

        decimal percentageChange = (current - previous) / previous * 100;
        string formattedChange = percentageChange.ToString("+0.#;-0.#;0", CultureInfo.InvariantCulture);
        return $"{formattedChange}% from previous month";
    }

    private sealed record EmployeeBonusRow(
        int EmployeeId,
        string Name,
        decimal Salary,
        int? BranchId,
        int? WarehouseId,
        string EmployeeType,
        string? Vehicle,
        decimal BonusAmount,
        DateTime BonusDate);

    private sealed record OnlineOrderRow(
        int Id,
        DateTime Date,
        decimal Total,
        int BranchId,
        string Status,
        int CustomerId,
        int? DeliveryManId,
        int PaymentMethodId);

    private sealed record OnSiteReceiptRow(
        int Id,
        DateTime Date,
        decimal Total,
        int BranchId,
        int? CustomerId);

    private sealed record ReceiptItemRow(int Id, string Name, decimal Price, int Quantity);

    private sealed record WarehouseOverviewRow(
        int WarehouseId,
        decimal TotalStockValue,
        int OrdersFulfilledLastMonth,
        int OrdersFulfilledPreviousMonth,
        decimal OrdersShippedValueThisMonth,
        decimal OrdersShippedValuePreviousMonth);
}
