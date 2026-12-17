CREATE PROCEDURE dbo.CartIncrementation(@itemID INT, @customerID INT, @quantityIncrementation INT)
AS
BEGIN
    UPDATE CartItems
    SET Quantity = (Quantity + @quantityIncrementation)
    WHERE ItemID = @itemID
    AND CustomerID = @customerID
END;
