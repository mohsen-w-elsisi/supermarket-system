CREATE FUNCTION dbo.GetCustomer(@customerID INT)
RETURNS TABLE
AS
RETURN(
    SELECT c.CustomerID, c.Name, c.Location, c.Points
    FROM Customer c
    WHERE c.CustomerID = @customerID AND c.IsDeleted = 0
)
