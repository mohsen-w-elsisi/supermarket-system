CREATE FUNCTION dbo.GetActiveOnlineOrder(@customerID INT)
RETURNS TABLE
AS
RETURN(
    SELECT o.*
    FROM OnlineReceipt o
    WHERE o.CustomerID = @customerID AND o.Status = 'Shipped' AND o.CustomerID IN (SELECT CustomerID FROM Customer WHERE IsDeleted = 0)
)
