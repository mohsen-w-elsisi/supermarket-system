CREATE FUNCTION dbo.WarehouseExecutiveSummary
( )
RETURNS TABLE 
AS
RETURN 
    WITH   EmployeeCount (WarehouseId, ECount)
    AS     (SELECT   W1.WarehouseId AS WarehouseId,
                     COUNT(E.EmployeeId) AS ECount
            FROM     Employees AS E
                     INNER JOIN
                     Warehousees AS W1
                     ON E.WarehouseId = W1.WarehouseId
            GROUP BY W1.WarehouseId),
           MonthlyReqests (WarehouseId, OCount)
    AS     (SELECT   W2.WarehouseId AS WarehouseId,
                     COUNT(RC.ReceiptId) AS OCount
            FROM     InternalStockRequests AS SR
                     INNER JOIN
                     Warehousees AS W2
                     ON W2.WarehouseId = SR.WarehouseId
            WHERE    SR.Date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                     AND SR.Date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            GROUP BY W2.WarehouseId)
    SELECT W3.WarehouseId,
           W3.Location,
           EC.ECount,
           MR.OCount
    FROM   Warehousees AS W3
           INNER JOIN
           EmployeeCount AS EC
           ON W3.WarehouseId = EC.WarehouseId
           INNER JOIN
           MonthlyReqests AS MR
           ON W3.WarehouseId = MR.WarehouseId
