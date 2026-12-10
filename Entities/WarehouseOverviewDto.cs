namespace SupermarketSystem.Models;

public sealed record WarehouseOverviewDto(
    int WarehouseId,
    decimal TotalStockValue,
    int OrdersFulfilledLastMonth,
    string OrdersFulfilledComparisonCaption,
    decimal OrdersShippedValueThisMonth,
    string OrdersShippedValueComparisonCaption);
