CREATE FUNCTION dbo.GetItemsQuantityWarehouse(@warehouseID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price, wh.Quantity
    FROM WarehouseHas wh JOIN Item i ON wh.ItemID = i.ItemID
    WHERE wh.WarehouseID = @warehouseID AND i.IsDeleted = 0
    )
