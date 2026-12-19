CREATE FUNCTION dbo.GetItemsInReceipt(@receiptID INT)
RETURNS TABLE
AS
RETURN(
    SELECT i.ItemID, i.Name, i.Price
    FROM Item i 
    JOIN ReceiptHas rh ON rh.ItemID = i.ItemID
    WHERE rh.ReceiptID = @receiptID AND i.IsDeleted = 0
)
