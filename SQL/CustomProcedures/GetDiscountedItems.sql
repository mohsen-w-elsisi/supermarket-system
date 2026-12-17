CREATE FUNCTION dbo.GetDiscountedItems()
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price, (i.Price - d.Amount) AS DiscountedPrice, d.EndDate
    FROM Item i
    JOIN DiscountAffects da ON da.ItemID = i.ItemID
    JOIN Discount d ON d.DiscountID = da.DiscountID
    WHERE i.IsDeleted = 0 AND d.IsDeleted = 0
)
