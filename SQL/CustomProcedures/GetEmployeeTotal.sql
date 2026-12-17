CREATE FUNCTION dbo.GetEmployeeTotal(@branchID INT)
RETURNS INT
AS BEGIN
    DECLARE @totalEmployees INT;
    SELECT @totalEmployees = COUNT(*)
    FROM dbo.Employee e JOIN Branch b ON e.BranchID = b.BranchID
    WHERE e.BranchID = @branchID AND e.IsDeleted = 0 AND b.IsDeleted = 0
    RETURN @totalEmployees
END;
