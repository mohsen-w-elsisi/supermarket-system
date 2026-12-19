CREATE PROCEDURE dbo.SetBranchManager(@branchID INT, @managerID INT)
AS
BEGIN
    UPDATE Branch
    SET ManagerId = @managerID
    WHERE BranchID = @branchID;
END;
