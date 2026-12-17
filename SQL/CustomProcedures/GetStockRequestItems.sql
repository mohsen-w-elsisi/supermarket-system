CREATE FUNCTION dbo.GetStockRequestItems(@requestID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price
    FROM Item i 
    JOIN RequestContains rc ON rc.ItemID = i.ItemID
    WHERE rc.RequestID = @requestID AND i.IsDeleted = 0
)
