CREATE FUNCTION dbo.GetBranchesOverview() -- not done yet
RETURNS TABLE
AS
RETURN(
    SELECT b.BranchID, b.Location, b.ManagerID, COUNT(sf.ReceiptID) AS TotalReceipts, COUNT(e.EmployeeID) AS TotalEmployees, SUM(bh.Quantity) AS TotalItems
    FROM Branch b
    LEFT JOIN SourcedFrom sf ON b.BranchID = sf.BranchID
    LEFT JOIN Employee e ON b.BranchID = e.BranchID
    LEFT JOIN BranchHas bh ON b.BranchID = bh.BranchID
    WHERE b.IsDeleted = 0 AND (e.IsDeleted = 0 OR e.IsDeleted IS NULL)
)
