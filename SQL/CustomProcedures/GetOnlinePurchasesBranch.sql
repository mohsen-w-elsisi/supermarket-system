CREATE FUNCTION dbo.GetOnlinePurchasesBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT oo.*
    FROM OnlineReceipt oo JOIN SourcedFrom sf ON oo.ReceiptID = sf.ReceiptID
    WHERE sf.BranchID = @branchID AND sf.BranchID IN (SELECT BranchID FROM Branch WHERE IsDeleted = 0)
)
