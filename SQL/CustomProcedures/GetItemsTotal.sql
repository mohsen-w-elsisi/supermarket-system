CREATE FUNCTION dbo.GetItemsTotal(@customerID INT)
RETURNS DECIMAL(10, 2)
AS BEGIN
    DECLARE @totalItems DECIMAL(10, 2);
    SELECT @totalItems = SUM(i.Price * ci.Quantity)
    FROM Item i
    JOIN CartItems ci ON ci.ItemID = i.ItemID
    WHERE ci.CustomerID = @customerID AND i.IsDeleted = 0 AND ci.CustomerID IN (SELECT CustomerID FROM Customer WHERE IsDeleted = 0)
    RETURN @totalItems
END;
