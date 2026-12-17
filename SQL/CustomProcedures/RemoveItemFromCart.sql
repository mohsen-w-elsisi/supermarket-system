CREATE PROCEDURE dbo.RemoveItemFromCart(@itemID INT, @customerID INT)
AS
BEGIN
    DELETE FROM CartItems ci
    WHERE ItemID = @itemID
    AND CustomerID = @customerID
END;
