using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public sealed record DiscountSummary(
    Discount Discount,
    int ItemCount,
    int TimesUsed,
    IReadOnlyList<Item> Items);
