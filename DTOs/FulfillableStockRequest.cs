using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public sealed record FulfillableStockRequest(
    StockRequest Request,
    bool IsFulfillable
);
