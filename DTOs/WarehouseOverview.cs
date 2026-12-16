namespace SupermarketSystem.DTOs;

public sealed record WarehouseOverview(
    int WarehouseId,
    decimal TotalStockValue,
    int OrdersFulfilledLastMonth,
    string OrdersFulfilledComparisonCaption,
    decimal OrdersShippedValueThisMonth,
    string OrdersShippedValueComparisonCaption);
