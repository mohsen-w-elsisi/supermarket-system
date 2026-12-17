CREATE PROCEDURE dbo.CartAddItem(@itemID INT, @customerID INT, @quantity INT)
AS
BEGIN
    INSERT INTO CartItems (ItemID, CustomerID, Quantity)
    VALUES (@itemID, @customerID, @quantity);
END;
