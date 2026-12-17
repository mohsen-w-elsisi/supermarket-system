CREATE FUNCTION dbo.GetSuppliers()
RETURNS TABLE
AS
RETURN
(
    WITH ItemCounts AS (
        SELECT ss.SupplierID, COUNT(DISTINCT ss.ItemID) AS DistinctItemsSupplied
        FROM SupplierSupplies ss
        GROUP BY ss.SupplierID
    ),
    RequestCounts AS (
        SELECT esr.Source, COUNT(DISTINCT sr.RequestID) AS RequestsFulfilledLastMonth
        FROM ExternalStockRequest esr JOIN StockRequest sr ON sr.RequestID = esr.RequestID
        WHERE sr.Status = 'Completed'
        AND sr.DateDismissed >= DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
        AND sr.DateDismissed < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
        GROUP BY esr.Source
    )
    SELECT
        s.*,
        COALESCE(ic.DistinctItemsSupplied, 0) AS DistinctItemsSupplied,
        COALESCE(rc.RequestsFulfilledLastMonth, 0) AS RequestsFulfilledLastMonth
    FROM Supplier s
    LEFT JOIN ItemCounts ic ON ic.SupplierID = s.SupplierID
    LEFT JOIN RequestCounts rc ON rc.SupplierID = s.SupplierID
    WHERE s.IsDeleted = 0
);
