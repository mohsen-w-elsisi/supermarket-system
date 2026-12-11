namespace SupermarketSystem.Entities;

public record Supplier(
    int Id,
    string Name);

public sealed record SupplierSummary(
    Supplier Supplier,
    IReadOnlyList<string> Items,
    int FulfilledRequestsLastMonth);