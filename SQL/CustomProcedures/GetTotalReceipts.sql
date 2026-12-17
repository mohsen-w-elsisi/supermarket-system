CREATE FUNCTION dbo.GetTotalReceipts (@branchID INT = NULL)
RETURNS INT
AS BEGIN
    DECLARE @totalReceipts INT
    SELECT @totalReceipts = COUNT(*)
    FROM SourcedFrom sf JOIN Receipt r ON sf.ReceiptID = r.ReceiptID
    WHERE sf.BranchID = @branchID 
    AND r.Date >= DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    AND r.Date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    AND sf.BranchID IN (SELECT BranchID FROM Branch WHERE IsDeleted = 0)
    RETURN @totalReceipts
END;
