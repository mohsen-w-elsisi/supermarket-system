CREATE PROCEDURE dbo.ApplyDiscountInBranch(@branchID INT, @discountID INT)
AS
BEGIN
    INSERT INTO DiscountValidIn (DiscountID, BranchId)
    VALUES (@discountID, @branchID);
END;
