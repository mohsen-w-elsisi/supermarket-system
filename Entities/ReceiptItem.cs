namespace SupermarketSystem.Entities;

public class ReceiptItem(int receiptId, int itemId, int quantity)
{
    public int ReceiptId { get; set; } = receiptId;
    public int ItemId { get; set; } = itemId;
    public int Quantity { get; set; } = quantity;
}

