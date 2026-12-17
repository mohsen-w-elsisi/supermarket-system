CREATE FUNCTION dbo.GetItemsCustomer(@customerID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price, ci.Quantity
    FROM Item i
    JOIN CartItems ci ON ci.ItemID = i.ItemID
    WHERE ci.CustomerID = @customerID AND i.IsDeleted = 0 AND ci.CustomerID IN (SELECT CustomerID FROM Customer WHERE IsDeleted = 0)
)
