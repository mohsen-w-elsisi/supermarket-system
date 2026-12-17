CREATE PROCEDURE dbo.CreateDiscountForBranch(@branchId INT, @amount FLOAT, @id INT)
AS
BEGIN
    INSERT INTO Discounts (DiscountId, StartDate, Amount)
    VALUES (@id, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), DAY(GETDATE())), @amount);
    INSERT INTO DiscountValidIn (DiscountId, BranchId)
    VALUES (@id, @branchId);
END;
