namespace SupermarketSystem.Entities;

public class DiscountItem(int discountId, int itemId, decimal discountedPrice)
{
    public int DiscountId { get; set; } = discountId;
    public int ItemId { get; set; } = itemId;
    public decimal DiscountedPrice { get; set; } = discountedPrice;
}

