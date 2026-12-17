CREATE FUNCTION dbo.GetExistingDiscounts()
RETURNS TABLE
AS
RETURN(
    SELECT d.DiscountID, d.StartDate, d.EndDate, d.Amount
    FROM Discount d
    WHERE d.EndDate >= GETDATE() AND d.StartDate <= GETDATE() AND d.IsDeleted = 0
)
