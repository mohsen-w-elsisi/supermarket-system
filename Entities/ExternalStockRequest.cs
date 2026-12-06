namespace SupermarketSystem.Entities;

public class ExternalStockRequest(int id, string status, DateTime dateCreated, DateTime dateDismissed, int warehouseId, int supplierId)
    : StockRequest(id, status, dateCreated, dateDismissed)
{
    public int WarehouseId { get; set; } = warehouseId;
    public int SupplierId { get; set; } = supplierId;
}

