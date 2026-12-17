CREATE PROCEDURE dbo.SetDiscountDateToNow(@discountID INT)
AS
BEGIN
    UPDATE Discount
    SET EndDate = GETDATE()
    WHERE DiscountID = @discountID
END;
