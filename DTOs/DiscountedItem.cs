using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public sealed record DiscountedItem(
    Item Item,
    decimal DiscountPercentage,
    int StockRemaining)
{
    public decimal DiscountedPrice => Item.Price * (1 - DiscountPercentage / 100);
}
