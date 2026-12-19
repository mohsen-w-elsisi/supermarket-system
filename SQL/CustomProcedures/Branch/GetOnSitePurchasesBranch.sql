CREATE FUNCTION dbo.GetOnSitePurchasesBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT isr.*
    FROM InStoreReceipt isr JOIN SourcedFrom sf ON isr.ReceiptID = sf.ReceiptID
    WHERE sf.BranchID = @branchID AND sf.BranchID IN (SELECT BranchID FROM Branch WHERE IsDeleted = 0)
)
