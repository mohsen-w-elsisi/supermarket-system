using SupermarketSystem.Entities;

namespace SupermarketSystem.Components.Shared.Inventory;

public sealed record InventoryEntry(Item Item, int Quantity);
