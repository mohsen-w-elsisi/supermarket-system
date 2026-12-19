CREATE FUNCTION dbo.GetMonthlyPayrollBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT e.EmployeeID, e.Name, (e.BasePay + COALESCE(b.Amount,0)) AS Salary
    FROM Employee e LEFT JOIN Bonus b ON b.EmployeeID = e.EmployeeID
    AND b.Date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
    AND b.Date <  DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    WHERE (@branchID IS NULL OR e.BranchID = @branchID) AND e.IsDeleted = 0
    )
