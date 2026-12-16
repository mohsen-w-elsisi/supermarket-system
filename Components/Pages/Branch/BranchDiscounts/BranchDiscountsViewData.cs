using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;

namespace SupermarketSystem.Components.Pages;

public static class BranchDiscountsViewData
{
    private static readonly Item Apples = new(1, 2.49m, "Apples");
    private static readonly Item Bread = new(2, 1.79m, "Bread");
    private static readonly Item Milk = new(3, 4.25m, "Milk");

    private static readonly Discount ProduceDiscount =
        new(1, DateTime.Today.AddDays(-5), DateTime.Today.AddDays(10), 15m);
    private static readonly Discount BakeryDiscount =
        new(2, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(14), 20m);

    public static IReadOnlyList<Item> AvailableItems { get; } = [Apples, Bread, Milk];

    public static IReadOnlyList<DiscountSummary> ActiveDiscounts { get; } =
    [
        new(ProduceDiscount, 2, 18, [Apples, Bread]),
        new(BakeryDiscount, 1, 9, [Milk])
    ];

    public static IReadOnlyList<DiscountedItem> DiscountedItems { get; } =
    [
        new(Apples, 15m, 34),
        new(Bread, 15m, 18),
        new(Milk, 20m, 12)
    ];
}
