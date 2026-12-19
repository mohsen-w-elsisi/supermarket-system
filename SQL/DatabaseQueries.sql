USE superMarketDatabase
GO

CREATE FUNCTION dbo.getUserType (@username VARCHAR(50))
RETURNS VARCHAR(50)
AS BEGIN
    DECLARE @userType VARCHAR(20);
    SELECT @userType = userType
    FROM dbo.Users
    WHERE UserName = @username;
    RETURN @userType;
END;
GO

CREATE FUNCTION dbo.getEmployeesAndBonuses(@branchID INT = NULL, @warehouseID INT = NULL)
RETURNS TABLE
AS
RETURN(
    SELECT e.employeeID, e.name, b.amount
    FROM Employee e LEFT JOIN Bonus b ON b.employeeID = e.employeeID
    WHERE (@branchID IS NULL OR e.branchID = @branchID) AND (@warehouseID IS NULL OR @warehouseID = e.warehouseID) AND e.isDeleted = 0
    )
GO

CREATE FUNCTION dbo.getMonthlyPayrollBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT e.employeeID, e.name, (e.basePay + COALESCE(b.amount,0)) AS Salary
    FROM Employee e LEFT JOIN Bonus b ON b.employeeID = e.employeeID
    AND b.date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
    AND b.date <  DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    WHERE (@branchID IS NULL OR e.branchID = @branchID) AND e.isDeleted = 0
    )
GO

CREATE FUNCTION dbo.getItemsQuantityBranch(@branchID INT = NULL)
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price, bh.quantity
    FROM BranchHas bh JOIN Item i ON bh.itemID = i.itemID
    WHERE (bh.branchID = @branchID) AND i.isDeleted = 0
    )
GO

CREATE FUNCTION dbo.getItemsQuantityWarehouse(@warehouseID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price, wh.quantity
    FROM WarehouseHas wh JOIN Item i ON wh.itemID = i.itemID
    WHERE wh.warehouseID = @warehouseID AND i.isDeleted = 0
    )
GO

CREATE FUNCTION dbo.getEmployeeTotal(@branchID INT)
RETURNS INT
AS BEGIN
    DECLARE @totalEmployees INT;
    SELECT @totalEmployees = COUNT(*)
    FROM dbo.Employee e JOIN Branch b ON e.branchID = b.branchID
    WHERE e.branchID = @branchID AND e.isDeleted = 0 AND b.isDeleted = 0
    RETURN @totalEmployees
END;
GO

CREATE FUNCTION dbo.getItemStockBranch (@branchID INT = NULL, @itemID INT = NULL)
RETURNS INT
AS BEGIN
    DECLARE @itemStock INT;
    SELECT @itemStock = bh.quantity
    FROM BranchHas bh
    WHERE branchID = @branchID AND itemID = @itemID AND branchID IN (SELECT branchID FROM Branch WHERE isDeleted = 0) AND itemID IN (SELECT itemID FROM Item WHERE isDeleted = 0)
    RETURN @itemStock
END;
GO

CREATE FUNCTION dbo.getActiveStockRequests (@branchID INT = NULL)
RETURNS TABLE
AS
RETURN(
    SELECT isr.*, sr.dateCreated
    FROM InternalStockRequest isr 
    JOIN StockRequest sr ON isr.requestID = sr.requestID
    WHERE sr.status = 'Approved' AND isr.destination = @branchID AND isr.destination IN (SELECT branchID FROM Branch WHERE isDeleted = 0)
)
GO

CREATE FUNCTION dbo.getTotalReceipts (@branchID INT = NULL)
RETURNS INT
AS BEGIN
    DECLARE @totalReceipts INT
    SELECT @totalReceipts = COUNT(*)
    FROM SourcedFrom sf JOIN Receipt r ON sf.receiptID = r.receiptID
    WHERE sf.branchID = @branchID 
    AND r.date >= DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    AND r.date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    AND sf.branchID IN (SELECT branchID FROM Branch WHERE isDeleted = 0)
    RETURN @totalReceipts
END;
GO

CREATE FUNCTION dbo.getBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT b.branchID, b.location, b.managerID
    FROM Branch b
    WHERE b.branchID = @branchID AND b.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getExistingDiscounts()
RETURNS TABLE
AS
RETURN(
    SELECT d.discountID, d.startDate, d.endDate, d.amount
    FROM Discount d
    WHERE d.endDate >= GETDATE() AND d.startDate <= GETDATE() AND d.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getOnlinePurchasesBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT oo.*
    FROM OnlineReceipt oo JOIN SourcedFrom sf ON oo.receiptID = sf.receiptID
    WHERE sf.branchID = @branchID AND sf.branchID IN (SELECT branchID FROM Branch WHERE isDeleted = 0)
)
GO

CREATE FUNCTION dbo.getOnSitePurchasesBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT isr.*
    FROM InStoreReceipt isr JOIN SourcedFrom sf ON isr.receiptID = sf.receiptID
    WHERE sf.branchID = @branchID AND sf.branchID IN (SELECT branchID FROM Branch WHERE isDeleted = 0)
)
GO

CREATE FUNCTION dbo.getItemsInReceipt(@receiptID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price
    FROM Item i 
    JOIN ReceiptHas rh ON rh.itemID = i.itemID
    WHERE rh.receiptID = @receiptID AND i.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getStockRequestItems(@requestID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price
    FROM Item i 
    JOIN RequestContains rc ON rc.itemID = i.itemID
    WHERE rc.requestID = @requestID AND i.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getItems()
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price
    FROM Item i
    WHERE i.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getBranchesThatDiscount(@discountID INT)
RETURNS TABLE
AS
RETURN(
    SELECT b.branchID, b.location, b.managerID
    FROM Branch b
    JOIN DiscountValidIn dvi ON dvi.branchID = b.branchID
    WHERE dvi.discountID = @discountID AND b.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getItemsTotal(@customerID INT)
RETURNS DECIMAL(10, 2)
AS BEGIN
    DECLARE @totalItems DECIMAL(10, 2);
    SELECT @totalItems = SUM(i.price * ci.quantity)
    FROM Item i
    JOIN CartItems ci ON ci.itemID = i.itemID
    WHERE ci.customerID = @customerID AND i.isDeleted = 0 AND ci.customerID IN (SELECT customerID FROM Customer WHERE isDeleted = 0)
    RETURN @totalItems
END;
GO

CREATE FUNCTION dbo.getItemsCustomer(@customerID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price, ci.quantity
    FROM Item i
    JOIN CartItems ci ON ci.itemID = i.itemID
    WHERE ci.customerID = @customerID AND i.isDeleted = 0 AND ci.customerID IN (SELECT customerID FROM Customer WHERE isDeleted = 0)
)
GO

CREATE FUNCTION dbo.getActiveOnlineOrder(@customerID INT)
RETURNS TABLE
AS
RETURN(
    SELECT o.*
    FROM OnlineReceipt o
    WHERE o.customerID = @customerID AND o.status = 'Shipped' AND o.customerID IN (SELECT customerID FROM Customer WHERE isDeleted = 0)
)
GO

CREATE FUNCTION dbo.getDiscountsItems()
RETURNS TABLE
AS
RETURN(
    SELECT d.discountID, d.startDate, d.endDate, d.amount, i.itemID, i.name, i.price
    FROM Discount d
    JOIN DiscountAffects da ON da.discountID = d.discountID
    JOIN Item i ON i.itemID = da.itemID
    WHERE d.isDeleted = 0 AND i.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getCustomer(@customerID INT)
RETURNS TABLE
AS
RETURN(
    SELECT c.customerID, c.name, c.location, c.points
    FROM Customer c
    WHERE c.customerID = @customerID AND c.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getDiscountedItems()
RETURNS TABLE
AS
RETURN(
    SELECT i.itemID, i.name, i.price, (i.price - d.amount) AS discountedPrice, d.endDate
    FROM Item i
    JOIN DiscountAffects da ON da.itemID = i.itemID
    JOIN Discount d ON d.discountID = da.discountID
    WHERE i.isDeleted = 0 AND d.isDeleted = 0
)
GO

CREATE FUNCTION dbo.getBranchesOverview() -- not done yet
RETURNS TABLE
AS
RETURN(
    SELECT b.branchID, b.location, b.managerID, COUNT(sf.receiptID) AS totalReceipts, COUNT(e.employeeID) AS totalEmployees, SUM(bh.quantity) AS totalItems
    FROM Branch b
    LEFT JOIN SourcedFrom sf ON b.branchID = sf.branchID
    LEFT JOIN Employee e ON b.branchID = e.branchID
    LEFT JOIN BranchHas bh ON b.branchID = bh.branchID
    WHERE b.isDeleted = 0 AND (e.isDeleted = 0 OR e.isDeleted IS NULL)
)
GO

CREATE FUNCTION dbo.getFulfillableStockRequestsWarehouse(@warehouseID INT)
RETURNS TABLE
AS
RETURN(
    SELECT sr.*,
CAST(
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM RequestContains AS rc
            LEFT JOIN WarehouseHas AS wh
                ON wh.itemID = rc.itemID
                AND wh.warehouseID = @warehouseID
            WHERE rc.requestID = sr.requestID
              AND (
                  wh.quantity IS NULL
                  OR wh.quantity - rc.amount <= 0
              )
        ) THEN 0
        ELSE 1
    END AS BIT
) AS isFulfillable
    FROM StockRequest sr
)
GO

CREATE FUNCTION dbo.getSuppliers()
RETURNS TABLE
AS
RETURN
(
    WITH ItemCounts AS (
        SELECT ss.supplierID, COUNT(DISTINCT ss.itemID) AS distinctItemsSupplied
        FROM SupplierSupplies ss
        GROUP BY ss.supplierID
    ),
    RequestCounts AS (
        SELECT esr.source, COUNT(DISTINCT sr.requestID) AS requestsFulfilledLastMonth
        FROM ExternalStockRequest esr JOIN StockRequest sr ON sr.requestID = esr.requestID
        WHERE sr.status = 'Completed'
        AND sr.dateDismissed >= DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
        AND sr.dateDismissed < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
        GROUP BY esr.source
    )
    SELECT
        s.*,
        COALESCE(ic.distinctItemsSupplied, 0) AS distinctItemsSupplied,
        COALESCE(rc.requestsFulfilledLastMonth, 0) AS requestsFulfilledLastMonth
    FROM Supplier s
    LEFT JOIN ItemCounts ic ON ic.supplierID = s.supplierID
    LEFT JOIN RequestCounts rc ON rc.supplierID = s.supplierID
    WHERE s.isDeleted = 0
);
GO

CREATE FUNCTION dbo.BranchExecutiveSummary
( )
RETURNS TABLE 
AS
RETURN 
    WITH   EmployeeCount (BranchId, ECount)
    AS     (SELECT   B1.BranchId AS BranchId,
                     COUNT(E.EmployeeId) AS ECount
            FROM     Employees AS E
                     INNER JOIN
                     Branches AS B1
                     ON E.BranchId = B1.BranchId
            GROUP BY B1.BranchId),
           MonthlyOrders (BranchId, OCount)
    AS     (SELECT   B2.BranchId AS BranchId,
                     COUNT(RC.ReceiptId) AS OCount
            FROM     Reciepts AS RC
                     INNER JOIN
                     Branches AS B2
                     ON B2.BranchId = RC.BranchId
            WHERE    RC.date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                     AND RC.date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            GROUP BY B2.BranchId)
    SELECT B3.BranchId,
           B3.Location,
           EC.ECount,
           MO.OCount
    FROM   Branches AS B3
           INNER JOIN
           EmployeeCount AS EC
           ON B3.BranchId = EC.BranchId
           INNER JOIN
           MonthlyOrders AS MO
           ON B3.BranchId = MO.BranchId


CREATE FUNCTION dbo.WarehouseExecutiveSummary
( )
RETURNS TABLE 
AS
RETURN 
    WITH   EmployeeCount (WareHouseId, ECount)
    AS     (SELECT   W1.WareHouseId AS WareHouseId,
                     COUNT(E.EmployeeId) AS ECount
            FROM     Employees AS E
                     INNER JOIN
                     WareHousees AS W1
                     ON E.WareHouseId = W1.WareHouseId
            GROUP BY W1.WareHouseId),
           MonthlyReqests (WareHouseId, OCount)
    AS     (SELECT   W2.WareHouseId AS WareHouseId,
                     COUNT(RC.ReceiptId) AS OCount
            FROM     InternalStockRequests AS SR
                     INNER JOIN
                     WareHousees AS W2
                     ON W2.WareHouseId = SR.WareHouseId
            WHERE    SR.date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                     AND SR.date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            GROUP BY W2.WarehouseId)
    SELECT W3.WarehouseId,
           W3.Location,
           EC.ECount,
           MR.OCount
    FROM   Warehousees AS W3
           INNER JOIN
           EmployeeCount AS EC
           ON W3.WarehouseId = EC.WarehouseId
           INNER JOIN
           MonthlyReqests AS MR
           ON W3.WarehouseId = MR.WarehouseId


-- UPDATE PASSWORD GIVEN ID

CREATE PROCEDURE dbo.updateUsername(@userID INT, @newUsername VARCHAR(50))
AS
BEGIN
    UPDATE Users
    SET userName = @newUsername
    WHERE userID = @userID;
END;
GO

CREATE PROCEDURE dbo.deleteCustomer(@customerID INT)
AS
BEGIN
    UPDATE Customer c
    SET isDeleted = 1
    WHERE c.customerID = @customerID
END;
GO

CREATE PROCEDURE dbo.updateCustomerLocation(@customerID INT, @newLocation VARCHAR(50))
AS
BEGIN
    UPDATE Customer c
    SET location = @newLocation
    WHERE c.customerID = @customerID
END;
GO

CREATE PROCEDURE dbo.setDefaultPaymentMethodCustomer(@customerID INT, @newDefaultPaymentMethod VARCHAR(50))
AS
BEGIN
    UPDATE Customer c
    SET paymentMethodID = @newDefaultPaymentMethod
    WHERE c.customerID = @customerID
END;
GO

CREATE PROCEDURE dbo.removeItemFromCart(@itemID INT, @customerID INT)
AS
BEGIN
    DELETE FROM CartItems ci
    WHERE itemID = @itemID
    AND customerID = @customerID
END;
GO

CREATE PROCEDURE dbo.cartIncrementation(@itemID INT, @customerID INT, @quantityIncrementation INT)
AS
BEGIN
    UPDATE CartItems
    SET quantity = (quantity + @quantityIncrementation)
    WHERE itemID = @itemID
    AND customerID = @customerID
END;
GO

CREATE PROCEDURE dbo.cartAddItem(@itemID INT, @customerID INT, @quantity INT)
AS
BEGIN
    INSERT INTO CartItems (itemID, customerID, quantity)
    VALUES (@itemID, @customerID, @quantity);
END;
GO

CREATE PROCEDURE dbo.setDiscountDateToNow(@discountID INT)
AS
BEGIN
    UPDATE Discount
    SET endDate = GETDATE()
    WHERE discountID = @discountID
END;
GO

CREATE PROCEDURE dbo.removeSupplier(@supplierID INT)
AS
BEGIN
    UPDATE Supplier
    SET isDeleted = 1
    WHERE supplierID = @supplierID
END;
GO

CREATE PROCEDURE dbo.addSupplier(@name VARCHAR(50))
AS
BEGIN
    INSERT INTO Supplier(name)
    VALUES (@name);
END;
GO

CREATE PROCEDURE dbo.setPriceItem(@itemID INT, @price DECIMAL(7,2))
AS
BEGIN
    UPDATE Item
    SET price = @price
    WHERE itemID = @itemID
END;
GO

CREATE PROCEDURE dbo.DeleteEmployee(@employeeId INT)
AS
BEGIN
    DELETE FROM Employee
    WHERE employeeId = @employeeId;
END;
GO

CREATE PROCEDURE dbo.CreateInternalStockRequest(@Destination INT, @Id INT)
AS
BEGIN
    INSERT INTO StockRequest (requestID, status, dateCreated)
    VALUES (@Id, 'Unassigned', DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), DAY(GETDATE())));

    INSERT INTO InternalStockRequest (requestId, destination)
    VALUES (@id, @destination);
END;
GO

CREATE PROCEDURE dbo.CreateDiscountForBranch(@BranchId INT, @amount FLOAT, @Id INT)
AS
BEGIN
    INSERT INTO Discounts (discountId, startDate, amount)
    VALUES (@Id, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), DAY(GETDATE())), @amount);
    INSERT INTO DiscountValidIn (discountId, BranchId)
    VALUES (@Id, @branchId);
END;
GO

CREATE PROCEDURE dbo.ApplyDiscountInBranch(@branchID INT, @discountID INT)
AS
BEGIN
    INSERT INTO DiscountValidIn (discountID, branchId)
    VALUES (@discountID, @BranchID);
END;
GO

CREATE PROCEDURE dbo.UnapplyDiscountInBranch(@BranchId INT, @discountId INT)
AS
BEGIN
    DELETE DiscountValidIn
    WHERE branchID = @BranchId
    AND discountID = @discountId;
END;
GO

CREATE PROCEDURE dbo.FulfillInternalStockRequest(@requestID INT, @Warehouse INT)
AS
BEGIN
    UPDATE StockRequest
    SET status = 'completed', dateDismissed = GETDATE()
    WHERE requestID = @requestID;
END;
GO

CREATE PROCEDURE dbo.SetBranchManager(@branchID INT, @ManagerID INT)
AS
BEGIN
    UPDATE Branch
    SET managerId = @ManagerID
    WHERE branchID = @branchID;
END;
GO

CREATE PROCEDURE dbo.CloseBranch(@branchID INT)
AS
BEGIN
    UPDATE Branch
    SET isDeleted = 1
    WHERE  branchID = @branchID;
END;
GO

CREATE PROCEDURE dbo.CreateBranch(@Location VARCHAR (50))
AS
BEGIN
    INSERT INTO Branch (location, isDeleted)
    VALUES (@Location, 0);
END;
GO

CREATE PROCEDURE dbo.SetWarehouseManager(@warehouseID INT, @managerID INT)
AS
BEGIN
    UPDATE Branch
    SET managerID = @managerID
    WHERE warehouseID = @warehouseID;
END;
GO

CREATE PROCEDURE dbo.DeleteWarehouse(@warehouse INT)
AS
BEGIN
    DELETE FROM Warehouse
    WHERE warehouseID = @warehouse;
END;
GO

CREATE PROCEDURE dbo.CreateWarehouse(@Location NVARCHAR (100))
AS
BEGIN
    INSERT INTO Warehouse (location, isDeleted)
    VALUES (@Location, 0);
END;
GO