CREATE FUNCTION dbo.GetDiscountsItems()
RETURNS TABLE
AS
RETURN(
    SELECT d.DiscountID, d.StartDate, d.EndDate, d.Amount, i.ItemID, i.Name, i.Price
    FROM Discount d
    JOIN DiscountAffects da ON da.DiscountID = d.DiscountID
    JOIN Item i ON i.ItemID = da.ItemID
    WHERE d.IsDeleted = 0 AND i.IsDeleted = 0
)
