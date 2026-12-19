CREATE FUNCTION dbo.GetItemStockBranch (@branchID INT = NULL, @itemID INT = NULL)
RETURNS INT
AS BEGIN
    DECLARE @itemStock INT;
    SELECT @itemStock = bh.Quantity
    FROM BranchHas bh
    WHERE BranchID = @branchID AND ItemID = @itemID AND BranchID IN (SELECT BranchID FROM Branch WHERE IsDeleted = 0) AND ItemID IN (SELECT ItemID FROM Item WHERE IsDeleted = 0)
    RETURN @itemStock
END;
