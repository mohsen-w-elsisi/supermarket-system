CREATE PROCEDURE dbo.CloseBranch(@branchID INT)
AS
BEGIN
    UPDATE Branch
    SET IsDeleted = 1
    WHERE  BranchID = @branchID;
END;
