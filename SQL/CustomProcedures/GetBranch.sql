CREATE FUNCTION dbo.GetBranch(@branchID INT)
RETURNS TABLE
AS
RETURN(
    SELECT b.BranchID, b.Location, b.ManagerID
    FROM Branch b
    WHERE b.BranchID = @branchID AND b.IsDeleted = 0
)
