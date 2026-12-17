CREATE FUNCTION dbo.GetEmployeesAndBonuses(@branchID INT = NULL, @warehouseID INT = NULL)
RETURNS TABLE
AS
RETURN(
    SELECT e.EmployeeID, e.Name, b.Amount
    FROM Employee e LEFT JOIN Bonus b ON b.EmployeeID = e.EmployeeID
    WHERE (@branchID IS NULL OR e.BranchID = @branchID) AND (@warehouseID IS NULL OR @warehouseID = e.WarehouseID) AND e.IsDeleted = 0
    )
