CREATE FUNCTION dbo.GetBranchesThatDiscount(@discountID INT)
RETURNS TABLE
AS
RETURN(
    SELECT b.BranchID, b.Location, b.ManagerID
    FROM Branch b
    JOIN DiscountValidIn dvi ON dvi.BranchID = b.BranchID
    WHERE dvi.DiscountID = @discountID AND b.IsDeleted = 0
)
