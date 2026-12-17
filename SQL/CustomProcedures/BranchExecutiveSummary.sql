CREATE FUNCTION dbo.BranchExecutiveSummary
( )
RETURNS TABLE 
AS
RETURN 
    WITH   EmployeeCount (BranchId, ECount)
    AS     (SELECT   B1.BranchId AS BranchId,
                     COUNT(E.EmployeeId) AS ECount
            FROM     Employees AS E
                     INNER JOIN
                     Branches AS B1
                     ON E.BranchId = B1.BranchId
            GROUP BY B1.BranchId),
           MonthlyOrders (BranchId, OCount)
    AS     (SELECT   B2.BranchId AS BranchId,
                     COUNT(RC.ReceiptId) AS OCount
            FROM     Reciepts AS RC
                     INNER JOIN
                     Branches AS B2
                     ON B2.BranchId = RC.BranchId
            WHERE    RC.Date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                     AND RC.Date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            GROUP BY B2.BranchId)
    SELECT B3.BranchId,
           B3.Location,
           EC.ECount,
           MO.OCount
    FROM   Branches AS B3
           INNER JOIN
           EmployeeCount AS EC
           ON B3.BranchId = EC.BranchId
           INNER JOIN
           MonthlyOrders AS MO
           ON B3.BranchId = MO.BranchId
