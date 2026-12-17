CREATE PROCEDURE dbo.SetPriceItem(@itemID INT, @price DECIMAL(7,2))
AS
BEGIN
    UPDATE Item
    SET Price = @price
    WHERE ItemID = @itemID
END;
