CREATE FUNCTION dbo.GetItemsQuantityBranch(@branchID INT = NULL)
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price, bh.Quantity
    FROM BranchHas bh JOIN Item i ON bh.ItemID = i.ItemID
    WHERE (bh.BranchID = @branchID) AND i.IsDeleted = 0
    )
