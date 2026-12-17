CREATE PROCEDURE dbo.DeleteEmployee(@employeeId INT)
AS
BEGIN
    DELETE FROM Employee
    WHERE EmployeeId = @employeeId;
END;
