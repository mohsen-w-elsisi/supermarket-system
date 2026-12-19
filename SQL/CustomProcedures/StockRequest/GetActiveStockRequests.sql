CREATE FUNCTION dbo.GetActiveStockRequests (@branchID INT = NULL)
RETURNS TABLE
AS
RETURN(
    SELECT isr.*, sr.DateCreated
    FROM InternalStockRequest isr 
    JOIN StockRequest sr ON isr.RequestID = sr.RequestID
    WHERE sr.Status = 'Approved' AND isr.Destination = @branchID AND isr.Destination IN (SELECT BranchID FROM Branch WHERE IsDeleted = 0)
)
