using SupermarketSystem.Entities;

namespace SupermarketSystem.Components.Shared;

public sealed record InventoryEntry(Item Item, int Quantity);
