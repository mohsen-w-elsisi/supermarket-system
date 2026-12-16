using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public sealed record SupplierSummary(
    Supplier Supplier,
    IReadOnlyList<string> Items,
    int FulfilledRequestsLastMonth);