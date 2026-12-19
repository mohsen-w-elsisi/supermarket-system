CREATE FUNCTION dbo.GetFulfillableStockRequestsWarehouse
(@warehouseID INT)
RETURNS TABLE 
AS
RETURN 
    (SELECT sr.*,
            CAST (CASE WHEN EXISTS (SELECT 1
                                    FROM   RequestContains AS rc
                                           LEFT OUTER JOIN
                                           WarehouseHas AS wh
                                           ON wh.ItemID = rc.ItemID
                                              AND wh.WarehouseID = @warehouseID
                                    WHERE  rc.RequestID = sr.RequestID
                                           AND (wh.Quantity IS NULL
                                                OR wh.Quantity - rc.Amount <= 0)) THEN 0 ELSE 1 END AS BIT) AS IsFulfillable
     FROM   StockRequest AS sr)