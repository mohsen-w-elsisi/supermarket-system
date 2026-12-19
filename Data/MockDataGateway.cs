using Microsoft.AspNetCore.Identity;
using SupermarketSystem.Auth;
using SupermarketSystem.DTOs;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Data;

public class MockDataGateway : IDataGateway
{
    // User Auth
    public Task<bool> SetEmployeePassword(int employeeId, string passwordHash) => Task.FromResult(true);

    public Task<bool> SetCustomerPassword(int customerId, string passwordHash) => Task.FromResult(true);

    public Task<string> GetEmployeePasswordHash(int employeeId)
    {
        string hash = MockData.EmployeePasswordHashes.TryGetValue(employeeId, out string? value)
            ? value
            : string.Empty;

        return Task.FromResult(hash);
    }

    public Task<string> GetCustomerPasswordHash(int customerId)
    {
        string hash = MockData.CustomerPasswordHashes.TryGetValue(customerId, out string? value)
            ? value
            : string.Empty;

        return Task.FromResult(hash);
    }

    public Task<User?> GetUserByName(string username)
    {
        var entry = MockData.Users
            .FirstOrDefault(u => u.Value.Username.Equals(username, StringComparison.InvariantCultureIgnoreCase));

        Console.WriteLine($"GetUserByName: Found user entry for username '{username}': {entry.Key}, {entry.Value.Username}, {entry.Value.UserType}");

        User? user = entry.Value.Username == null
            ? null
            : new User(
                new UserId(
                    entry.Value.UserType == "Customer" ? UserType.Customer : UserType.Employee,
                    entry.Key),
                entry.Value.Username,
                entry.Value.PasswordHash);

        return Task.FromResult(user);
    }

    // Employee
    public Task<Employee?> GetEmployee(int employeeId) =>
        Task.FromResult(MockData.Employees.FirstOrDefault(e => e.Id == employeeId));

    public Task<IReadOnlyList<Employee>> GetEmployees() =>
        Task.FromResult(MockData.Employees);

    public Task<bool> CreateEmployee(AssignedEmployeeCreationRequest request) => Task.FromResult(true);

    public Task<bool> DeleteEmployee(int employeeId) => Task.FromResult(true);

    public Task<bool> AssignBonus(Bonus bonus) => Task.FromResult(true);

    public Task<IReadOnlyList<EmployeeAndBonus>> GetEmployeesAndBonuses(EmploymentLocationId locationId)
    {
        IReadOnlyList<EmployeeAndBonus> result = MockData.Employees
            .Where(e => e.EmploymentLocationId == locationId)
            .Select(e =>
            {
                Bonus bonus = MockData.Bonuses.FirstOrDefault(b => b.EmployeeId == e.Id)
                    ?? new Bonus(e.Id, DateTime.Today, 0m);
                return new EmployeeAndBonus(e, bonus);
            })
            .ToArray();

        return Task.FromResult(result);
    }

    public Task<int> GetEmployeeTotal(EmploymentLocationId locationId) =>
        Task.FromResult(CountEmployees(locationId));

    public Task<decimal> GetMonthlyPayroll(EmploymentLocationId locationId) =>
        Task.FromResult(CalculateMonthlyPayroll(locationId));

    // Warehouse
    public Task<bool> CreateWarehouse(string location) => Task.FromResult(true);

    public Task<bool> DeleteWarehouse(int warehouseId) => Task.FromResult(true);

    public Task<Warehouse?> GetWarehouse(int warehouseId) =>
        Task.FromResult(MockData.Warehouses.FirstOrDefault(w => w.Id == warehouseId));

    public Task<WarehouseOverview> GetWarehouseOverview(int warehouseId)
    {
        Warehouse warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == warehouseId)
            ?? throw new KeyNotFoundException($"Warehouse {warehouseId} was not found.");

        return Task.FromResult(BuildWarehouseOverview(warehouse));
    }

    public Task<IReadOnlyList<WarehouseOverview>> GetWarehouseOverviews()
    {
        IReadOnlyList<WarehouseOverview> overviews = MockData.Warehouses
            .Select(BuildWarehouseOverview)
            .ToArray();

        return Task.FromResult(overviews);
    }

    public Task<IReadOnlyList<QuantisedItem>> GetInventoryOfWarehouse(int warehouseId) =>
        Task.FromResult(GetWarehouseInventory(warehouseId));

    public Task<bool> SetWarehouseManager(int warehouseId, int managerId) => Task.FromResult(true);

    // Branch
    public Task<bool> CreateBranch(string location) => Task.FromResult(true);

    public Task<bool> CloseBranch(int branchId) => Task.FromResult(true);

    public Task<Branch?> GetBranch(int branchId) =>
        Task.FromResult(MockData.Branches.FirstOrDefault(b => b.Id == branchId));

    public Task<BranchOverview> GetBranchOverview(int branchId)
    {
        Branch branch = MockData.Branches.FirstOrDefault(b => b.Id == branchId)
            ?? throw new KeyNotFoundException($"Branch {branchId} was not found.");

        return Task.FromResult(BuildBranchOverview(branch));
    }

    public Task<IReadOnlyList<BranchOverview>> GetBranchesOverview()
    {
        IReadOnlyList<BranchOverview> overviews = MockData.Branches
            .Select(BuildBranchOverview)
            .ToArray();

        return Task.FromResult(overviews);
    }

    public Task<IReadOnlyList<QuantisedItem>> GetInventoryOfBranch(int branchId) =>
        Task.FromResult(GetBranchInventory(branchId));

    public Task<int> GetItemStockInBranch(int branchId, int itemId)
    {
        int stock = GetBranchInventory(branchId)
            .FirstOrDefault(q => q.Item.Id == itemId)?.Quantity ?? 0;

        return Task.FromResult(stock);
    }

    public Task<IReadOnlyList<Receipt>> GetOnlinePurchasesBranch(int branchId)
    {
        IReadOnlyList<Receipt> result = MockData.Receipts
            .Where(r => r.BranchId == branchId && r is OnlineOrder)
            .ToArray();

        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Receipt>> GetOnSitePurchasesBranch(int branchId)
    {
        IReadOnlyList<Receipt> result = MockData.Receipts
            .Where(r => r.BranchId == branchId && r is not OnlineOrder)
            .ToArray();

        return Task.FromResult(result);
    }

    public Task<int> GetBranchTotalReceipts(int branchId) =>
        Task.FromResult(MockData.Receipts.Count(r => r.BranchId == branchId));

    public Task<bool> SetBranchManager(int branchId, int managerId) => Task.FromResult(true);

    // Discount
    public Task<bool> CreateDiscount(DiscountCreationRequest request, out int discountId)
    {
        discountId = MockData.Discounts.Count == 0 ? 1 : MockData.Discounts.Max(discount => discount.Id) + 1;
        return Task.FromResult(true);
    }

    public Task<bool> UpdateDiscount(int discountId, DiscountCreationRequest request, out int newDiscountId)
    {
        newDiscountId = discountId;
        return Task.FromResult(true);
    }

    public Task<bool> ApplyDiscountInBranch(int branchId, int discountId) => Task.FromResult(true);

    public Task<bool> UnapplyDiscountInBranch(int branchId, int discountId) => Task.FromResult(true);

    public Task<IReadOnlyList<Branch>> GetBranchesThatDiscount(int discountId)
    {
        IReadOnlyList<Branch> result = MockData.BranchDiscounts.TryGetValue(discountId, out IReadOnlySet<int>? branchIds)
            ? MockData.Branches.Where(branch => branchIds.Contains(branch.Id)).ToArray()
            : [];

        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<DiscountedItem>> GetDiscountedItems()
    {
        List<DiscountedItem> result = [];
        foreach (Discount discount in MockData.Discounts.Where(discount => discount.EndDate >= DateTime.Today))
        {
            if (!MockData.DiscountItems.TryGetValue(discount.Id, out IReadOnlyList<Item>? items))
            {
                continue;
            }

            foreach (Item item in items)
            {
                int stock = MockData.BranchInventories.Values
                    .SelectMany(inventory => inventory)
                    .Where(quantisedItem => quantisedItem.Item.Id == item.Id)
                    .Sum(quantisedItem => quantisedItem.Quantity);
                result.Add(new DiscountedItem(item, discount.Amount, stock));
            }
        }

        return Task.FromResult<IReadOnlyList<DiscountedItem>>(result);
    }

    public Task<IReadOnlyList<DiscountSummary>> GetDiscountSummaries()
    {
        IReadOnlyList<DiscountSummary> result = MockData.Discounts
            .Select(discount =>
            {
                IReadOnlyList<Item> items = MockData.DiscountItems.TryGetValue(discount.Id, out IReadOnlyList<Item>? list)
                    ? list
                    : [];
                return new DiscountSummary(discount, items.Count, items.Count * 9, items);
            })
            .ToArray();

        return Task.FromResult(result);
    }

    public async Task<IReadOnlyList<DiscountSummary>> DiscountSummariesForBranch(int branchId)
    {
        IReadOnlyList<DiscountSummary> summaries = await GetDiscountSummaries();
        return summaries
            .Where(summary =>
                MockData.BranchDiscounts.TryGetValue(summary.Discount.Id, out IReadOnlySet<int>? branchIds) &&
                branchIds.Contains(branchId))
            .ToArray();
    }

    public Task<IReadOnlyList<Discount>> GetExistingDiscounts() =>
        Task.FromResult(MockData.Discounts);

    public Task<bool> TerminateDiscount(int discountId) => Task.FromResult(true);

    // Customer
    public Task<bool> DeleteCustomer(int customerId) => Task.FromResult(true);

    public Task<Customer> GetCustomer(int customerId)
    {
        Customer customer = MockData.Customers.FirstOrDefault(c => c.Id == customerId)
            ?? throw new KeyNotFoundException($"Customer {customerId} was not found.");

        return Task.FromResult(customer);
    }

    public Task<bool> UpdateCustomerLocation(int customerId, string newLocation) => Task.FromResult(true);

    public Task<bool> SetDefaultPaymentMethodForCustomer(int customerId, string newDefaultPaymentMethod) =>
        Task.FromResult(true);

    public Task<bool> CartAddItem(int itemId, int customerId, int quantity) => Task.FromResult(true);

    public Task<bool> CartIncrement(int itemId, int customerId, int quantityIncrementation) => Task.FromResult(true);

    public Task<bool> RemoveItemFromCart(int itemId, int customerId) => Task.FromResult(true);

    public Task<IReadOnlyList<Item>> GetItemsCustomer(int customerId)
    {
        IReadOnlyList<Item> items = MockData.CustomerCarts.TryGetValue(customerId, out IReadOnlyList<QuantisedItem>? cart)
            ? cart.Select(q => q.Item).ToArray()
            : [];

        return Task.FromResult(items);
    }

    public Task<decimal> GetCartTotal(int customerId)
    {
        decimal total = MockData.CustomerCarts.TryGetValue(customerId, out IReadOnlyList<QuantisedItem>? cart)
            ? cart.Sum(q => q.Item.Price * q.Quantity)
            : 0m;

        return Task.FromResult(total);
    }

    public Task<OnlineOrder?> GetActiveOnlineOrder(int customerId)
    {
        OnlineOrder? order = MockData.Receipts
            .OfType<OnlineOrder>()
            .FirstOrDefault(o => o.CustomerId == customerId &&
                (o.Status == OnlineOrderStatus.Preparing || o.Status == OnlineOrderStatus.OutForDelivery));

        return Task.FromResult(order);
    }

    // StockRequest
    public Task<bool> CreateInternalStockRequest(StockRequestCreationRequest request) => Task.FromResult(true);

    public Task<bool> CreateExternalStockRequest(StockRequestCreationRequest request) => Task.FromResult(true);

    public Task<bool> FulfillInternalStockRequest(int requestId, int warehouse) => Task.FromResult(true);

    public Task<IReadOnlyList<InternalStockRequest>> GetActiveStockRequests(int branchId) =>
        Task.FromResult(GetActiveBranchStockRequests(branchId));

    public Task<IReadOnlyList<FulfillableStockRequest>> GetFulfillableStockRequestsForWarehouse(int warehouseId)
    {
        IReadOnlyList<QuantisedItem> inventory = GetWarehouseInventory(warehouseId);

        IReadOnlyList<FulfillableStockRequest> result = MockData.InternalStockRequests
            .Where(r => r.Status != StockRequestStatus.Completed && r.Status != StockRequestStatus.Dismissed)
            .Select(r =>
            {
                IReadOnlyList<QuantisedItem> required = r.Id is int id &&
                    MockData.StockRequestContents.TryGetValue(id, out IReadOnlyList<QuantisedItem>? items)
                    ? items
                    : [];

                bool isFulfillable = required.All(reqItem =>
                    (inventory.FirstOrDefault(inv => inv.Item.Id == reqItem.Item.Id)?.Quantity ?? 0) >= reqItem.Quantity);

                return new FulfillableStockRequest(r, isFulfillable);
            })
            .ToArray();

        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Item>> GetStockRequestItems(int requestId)
    {
        IReadOnlyList<Item> items = MockData.StockRequestContents.TryGetValue(requestId, out IReadOnlyList<QuantisedItem>? contents)
            ? contents.Select(q => q.Item).ToArray()
            : [];

        return Task.FromResult(items);
    }

    // Supplier
    public Task<bool> CreateSupplier(string name) => Task.FromResult(true);

    public Task<bool> RemoveSupplier(int supplierId) => Task.FromResult(true);

    public Task<IReadOnlyList<SupplierSummary>> GetSuppliers() =>
        Task.FromResult(MockData.Suppliers);

    // Item & Receipt
    public Task<IReadOnlyList<Item>> GetItemCatalog() =>
        Task.FromResult(MockData.Items);

    public Task<IReadOnlyList<QuantisedItem>> GetItemsInReceipt(int receiptId)
    {
        IReadOnlyList<QuantisedItem> items = MockData.ReceiptContents.TryGetValue(receiptId, out IReadOnlyList<QuantisedItem>? contents)
            ? contents
            : [];

        return Task.FromResult(items);
    }

    public Task<bool> SetItemPrice(int itemId, decimal price) => Task.FromResult(true);

    // User
    public Task<string> GetUserType(string username)
    {
        string userType = MockData.Users.Values
            .FirstOrDefault(u => u.Username == username).UserType ?? string.Empty;

        return Task.FromResult(userType);
    }

    public Task<bool> UpdateUsername(int userId, string newUsername) => Task.FromResult(true);

    public Task<string> GetPasswordHash(int userId)
    {
        string hash = MockData.Users.TryGetValue(userId, out var user)
            ? user.PasswordHash
            : string.Empty;

        return Task.FromResult(hash);
    }

    public Task<bool> UpdatePasswordHash(int userId, string newPasswordHash) => Task.FromResult(true);

    private static int CountEmployees(EmploymentLocationId locationId) =>
        MockData.Employees.Count(e => e.EmploymentLocationId == locationId);

    private static decimal CalculateMonthlyPayroll(EmploymentLocationId locationId)
    {
        DateTime monthStart = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        DateTime monthEnd = monthStart.AddMonths(1);

        return MockData.Employees
            .Where(e => e.EmploymentLocationId == locationId)
            .Sum(e =>
            {
                decimal bonus = MockData.Bonuses
                    .Where(b => b.EmployeeId == e.Id && b.Date >= monthStart && b.Date < monthEnd)
                    .Sum(b => b.Amount);
                return e.Salary + bonus;
            });
    }

    private static IReadOnlyList<QuantisedItem> GetBranchInventory(int branchId) =>
        MockData.BranchInventories.TryGetValue(branchId, out IReadOnlyList<QuantisedItem>? items)
            ? items
            : [];

    private static IReadOnlyList<QuantisedItem> GetWarehouseInventory(int warehouseId) =>
        MockData.WarehouseInventories.TryGetValue(warehouseId, out IReadOnlyList<QuantisedItem>? items)
            ? items
            : [];

    private static IReadOnlyList<InternalStockRequest> GetActiveBranchStockRequests(int branchId) =>
        MockData.InternalStockRequests
            .Where(r => r.BranchId == branchId &&
                (r.Status == StockRequestStatus.PendingCommitment || r.Status == StockRequestStatus.PendingDelivery))
            .ToArray();

    private static BranchOverview BuildBranchOverview(Branch branch)
    {
        EmploymentLocationId locationId = branch.EmploymentLocationId;
        IReadOnlyList<QuantisedItem> inventory = GetBranchInventory(branch.Id);
        IReadOnlyList<Receipt> receipts = MockData.Receipts.Where(r => r.BranchId == branch.Id).ToArray();
        int onlineCount = receipts.Count(r => r is OnlineOrder);
        decimal onlinePct = receipts.Count == 0 ? 0m : Math.Round((decimal)onlineCount / receipts.Count * 100m, 1);

        return new BranchOverview(
            branch.Id,
            branch.Location,
            CountEmployees(locationId),
            CalculateMonthlyPayroll(locationId),
            inventory.Sum(i => i.Quantity),
            branch.IsOperational,
            branch.IsOperational ? "All systems operational" : "Closed for maintenance",
            receipts.Count,
            receipts.Sum(r => r.Total),
            onlinePct,
            GetActiveBranchStockRequests(branch.Id).Count);
    }

    private static WarehouseOverview BuildWarehouseOverview(Warehouse warehouse)
    {
        decimal stockValue = GetWarehouseInventory(warehouse.Id).Sum(q => q.Item.Price * q.Quantity);
        int fulfilledLastMonth = warehouse.Id switch
        {
            1 => 1_250,
            2 => 980,
            3 => 710,
            _ => 1_430
        };

        return new WarehouseOverview(
            warehouse.Id,
            stockValue,
            fulfilledLastMonth,
            "+8% from previous month",
            stockValue * 0.65m,
            "+5% from previous month");
    }
}

internal static class MockData
{
    private static readonly EmploymentLocationId Branch1Id = new(EmploymentLocationType.Branch, 1);
    private static readonly EmploymentLocationId Branch2Id = new(EmploymentLocationType.Branch, 2);
    private static readonly EmploymentLocationId Branch3Id = new(EmploymentLocationType.Branch, 3);
    private static readonly EmploymentLocationId Branch4Id = new(EmploymentLocationType.Branch, 4);
    private static readonly EmploymentLocationId Warehouse1Id = new(EmploymentLocationType.Warehouse, 1);
    private static readonly EmploymentLocationId Warehouse2Id = new(EmploymentLocationType.Warehouse, 2);

    private static readonly Item Apples = new(1, 2.49m, "Apples");
    private static readonly Item Bread = new(2, 1.79m, "Bread");
    private static readonly Item Milk = new(3, 4.25m, "Milk");
    private static readonly Item Coffee = new(4, 8.99m, "Coffee");
    private static readonly Item Eggs = new(5, 3.49m, "Eggs");
    private static readonly Item Cheese = new(6, 5.99m, "Cheese");

    public static IReadOnlyList<Item> Items { get; } =
    [
        Apples,
        Bread,
        Milk,
        Coffee,
        Eggs,
        Cheese
    ];

    public static IReadOnlyList<Employee> Employees { get; } =
    [
        new Manager(101, "Alex Morgan", 5_000m, Branch1Id),
        new Manager(102, "Jordan Lee", 5_000m, Branch2Id),
        new Manager(103, "Taylor Kim", 5_000m, Branch3Id),
        new Manager(104, "Sam Patel", 5_000m, Branch4Id),
        new Manager(105, "Casey Brooks", 5_500m, Warehouse1Id),
        new Manager(106, "Morgan Reed", 4_800m, null),
        new DeliveryMan(107, "Jamie Rivera", 2_600m, Branch1Id, "Van #12"),
        new DeliveryMan(108, "Chris Diaz", 2_550m, Branch2Id, "Bike #4"),
        new Otherstaff(109, "Dana Scott", 2_200m, Branch1Id),
        new Otherstaff(110, "Riley Adams", 2_300m, Warehouse1Id),
        new Otherstaff(111, "Avery Clark", 2_250m, Warehouse2Id)
    ];

    public static IReadOnlyList<Bonus> Bonuses { get; } =
    [
        new(101, DateTime.Today, 500m),
        new(105, DateTime.Today, 450m),
        new(107, DateTime.Today, 150m),
        new(109, DateTime.Today.AddMonths(-1), 200m),
        new(110, DateTime.Today, 175m)
    ];

    public static IReadOnlyList<Warehouse> Warehouses { get; } =
    [
        new(1, "Central Distribution", 105, true),
        new(2, "Riverside Warehouse", 106, true),
        new(3, "Northside Warehouse", 0, false),
        new(4, "Market Street Warehouse", 0, true)
    ];

    public static IReadOnlyDictionary<int, IReadOnlyList<QuantisedItem>> WarehouseInventories { get; } =
        new Dictionary<int, IReadOnlyList<QuantisedItem>>
        {
            [1] = [new(Apples, 50), new(Bread, 8), new(Milk, 4), new(Coffee, 0), new(Eggs, 40)],
            [2] = [new(Apples, 30), new(Bread, 25), new(Milk, 20), new(Coffee, 15), new(Cheese, 12)],
            [3] = [new(Apples, 10), new(Eggs, 15)],
            [4] = [new(Bread, 40), new(Milk, 35), new(Coffee, 20), new(Cheese, 18)]
        };

    public static IReadOnlyList<Branch> Branches { get; } =
    [
        new(1, "Downtown", 101, true),
        new(2, "Riverside", 102, true),
        new(3, "Hilltop", 103, false),
        new(4, "Market Street", 104, true)
    ];

    public static IReadOnlyDictionary<int, IReadOnlyList<QuantisedItem>> BranchInventories { get; } =
        new Dictionary<int, IReadOnlyList<QuantisedItem>>
        {
            [1] = [new(Apples, 34), new(Bread, 18), new(Milk, 12), new(Coffee, 9)],
            [2] = [new(Apples, 20), new(Bread, 14), new(Eggs, 24)],
            [3] = [new(Milk, 5), new(Cheese, 6)],
            [4] = [new(Apples, 45), new(Coffee, 22), new(Cheese, 16)]
        };

    public static IReadOnlyList<Discount> Discounts { get; } =
    [
        new(1, DateTime.Today.AddDays(-5), DateTime.Today.AddDays(10), 15m),
        new(2, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(14), 20m)
    ];

    public static IReadOnlyDictionary<int, IReadOnlySet<int>> BranchDiscounts { get; } =
        new Dictionary<int, IReadOnlySet<int>>
        {
            [1] = new HashSet<int> { 1, 2 },
            [2] = new HashSet<int> { 1, 4 }
        };

    public static IReadOnlyDictionary<int, IReadOnlyList<Item>> DiscountItems { get; } =
        new Dictionary<int, IReadOnlyList<Item>>
        {
            [1] = [Apples, Bread],
            [2] = [Milk]
        };

    public static IReadOnlyList<Customer> Customers { get; } =
    [
        new(1, "Alice Johnson", "123 Main St", 240),
        new(2, "Bob Williams", "45 Oak Ave", 115),
        new(3, "Clara Chen", "78 River Rd", 420)
    ];

    public static IReadOnlyDictionary<int, IReadOnlyList<QuantisedItem>> CustomerCarts { get; } =
        new Dictionary<int, IReadOnlyList<QuantisedItem>>
        {
            [1] = [new(Apples, 3), new(Milk, 1)],
            [2] = [new(Bread, 2), new(Coffee, 1)],
            [3] = []
        };

    public static IReadOnlyList<Receipt> Receipts { get; } =
    [
        new ReceiptWithCustomer(1, DateTime.Today.AddDays(-3), 11.72m, 1, 1),
        new OnlineOrder(2, DateTime.Today.AddDays(-1), 12.57m, 1, OnlineOrderStatus.Preparing, 1, 107, 1),
        new OnlineOrder(3, DateTime.Today.AddDays(-2), 14.98m, 2, OnlineOrderStatus.OutForDelivery, 2, 108, 2),
        new ReceiptWithCustomer(4, DateTime.Today.AddDays(-4), 7.07m, 2, 3),
        new OnlineOrder(5, DateTime.Today.AddDays(-7), 8.50m, 4, OnlineOrderStatus.Delivered, 3, 107, 3)
    ];

    public static IReadOnlyDictionary<int, IReadOnlyList<QuantisedItem>> ReceiptContents { get; } =
        new Dictionary<int, IReadOnlyList<QuantisedItem>>
        {
            [1] = [new(Apples, 3), new(Milk, 1)],
            [2] = [new(Bread, 2), new(Coffee, 1)],
            [3] = [new(Cheese, 1), new(Coffee, 1)],
            [4] = [new(Bread, 2), new(Eggs, 1)],
            [5] = [new(Milk, 2)]
        };

    public static IReadOnlyList<InternalStockRequest> InternalStockRequests { get; } =
    [
        new(101, StockRequestStatus.PendingDelivery, DateTime.Today.AddDays(-2), null, 1, 1),
        new(102, StockRequestStatus.PendingDelivery, DateTime.Today.AddDays(-1), null, 2, 1),
        new(103, StockRequestStatus.PendingCommitment, DateTime.Today.AddDays(-3), null, 3, null),
        new(104, StockRequestStatus.Completed, DateTime.Today.AddDays(-5), null, 4, 2)
    ];

    public static IReadOnlyDictionary<int, IReadOnlyList<QuantisedItem>> StockRequestContents { get; } =
        new Dictionary<int, IReadOnlyList<QuantisedItem>>
        {
            [101] = [new(Apples, 12), new(Bread, 5)],
            [102] = [new(Milk, 3)],
            [103] = [new(Milk, 9), new(Bread, 6)],
            [104] = [new(Coffee, 2)]
        };

    public static IReadOnlyList<SupplierSummary> Suppliers { get; } =
    [
        new(new Supplier(1, "Fresh Farms Co."), ["Apples", "Milk", "Eggs"], 14),
        new(new Supplier(2, "Golden Crust Bakery"), ["Bread"], 9),
        new(new Supplier(3, "Roast & Co."), ["Coffee", "Cheese"], 6)
    ];

    private static readonly PasswordHasher<User> PasswordHasher = new();

    private static string HashPassword(UserId id, string username, string password) =>
        PasswordHasher.HashPassword(new User(id, username, string.Empty), password);

    public static IReadOnlyDictionary<int, (string Username, string UserType, string PasswordHash)> Users { get; } =
        new Dictionary<int, (string Username, string UserType, string PasswordHash)>
        {
            [1] = ("exec", "Executive", HashPassword(new(UserType.Employee, 1), "exec", "exec_123")),
            [101] = ("alex.morgan", "BranchManager", HashPassword(new(UserType.Employee, 101), "alex.morgan", "alex_123")),
            [105] = ("casey.brooks", "WarehouseManager", HashPassword(new(UserType.Employee, 105), "casey.brooks", "casey_123")),
            [1001] = ("alice.j", "Customer", HashPassword(new(UserType.Customer, 1001), "alice.j", "alice_123"))
        };

    public static IReadOnlyDictionary<int, string> EmployeePasswordHashes { get; } =
        new Dictionary<int, string>
        {
            [101] = HashPassword(new(UserType.Employee, 101), "alex.morgan", "alex_123"),
            [102] = HashPassword(new(UserType.Employee, 102), "jordan", "jordan_123"),
            [103] = HashPassword(new(UserType.Employee, 103), "taylor", "taylor_123"),
            [104] = HashPassword(new(UserType.Employee, 104), "sam", "sam_123"),
            [105] = HashPassword(new(UserType.Employee, 105), "casey.brooks", "casey_123"),
            [106] = HashPassword(new(UserType.Employee, 106), "morgan", "morgan_123"),
            [107] = HashPassword(new(UserType.Employee, 107), "jamie", "jamie_123"),
            [108] = HashPassword(new(UserType.Employee, 108), "chris", "chris_123"),
            [109] = HashPassword(new(UserType.Employee, 109), "dana", "dana_123"),
            [110] = HashPassword(new(UserType.Employee, 110), "riley", "riley_123"),
            [111] = HashPassword(new(UserType.Employee, 111), "avery", "avery_123")
        };

    public static IReadOnlyDictionary<int, string> CustomerPasswordHashes { get; } =
        new Dictionary<int, string>
        {
            [1] = HashPassword(new(UserType.Customer, 1), "alice.j", "alice_123"),
            [2] = HashPassword(new(UserType.Customer, 2), "bob", "bob_123"),
            [3] = HashPassword(new(UserType.Customer, 3), "clara", "clara_123")
        };
}
