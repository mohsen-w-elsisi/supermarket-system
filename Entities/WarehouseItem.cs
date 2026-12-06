namespace SupermarketSystem.Entities;

public class WarehouseItem(int warehouseId, int itemId, int quantity)
{
    public int WarehouseId { get; set; } = warehouseId;
    public int ItemId { get; set; } = itemId;
    public int Quantity { get; set; } = quantity;
}
