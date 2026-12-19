CREATE PROCEDURE dbo.UnapplyDiscountInBranch(@branchId INT, @discountId INT)
AS
BEGIN
    DELETE DiscountValidIn
    WHERE BranchID = @branchId
    AND DiscountID = @discountId;
END;
