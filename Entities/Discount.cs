namespace SupermarketSystem.Entities;

public class Discount(int id, DateTime startDate, DateTime endDate, decimal amount)
{
    public int Id { get; set; } = id;
    public DateTime StartDate { get; set; } = startDate;
    public DateTime EndDate { get; set; } = endDate;
    public decimal Amount { get; set; } = amount;
}

public sealed record DiscountSummary(
    Discount Discount,
    int ItemCount,
    int TimesUsed,
    IReadOnlyList<Item> Items);

public sealed record DiscountedItem(
    Item Item,
    decimal DiscountPercentage,
    int StockRemaining)
{
    public decimal DiscountedPrice => Item.Price * (1 - DiscountPercentage / 100);
}
