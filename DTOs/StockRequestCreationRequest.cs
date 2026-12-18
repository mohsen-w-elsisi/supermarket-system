using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public record StockRequestCreationRequest(
    IReadOnlyList<QuantisedItem> Items,
    EmploymentLocationId SourceLocation);
