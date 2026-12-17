CREATE FUNCTION dbo.GetItems()
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price
    FROM Item i
    WHERE i.IsDeleted = 0
)
