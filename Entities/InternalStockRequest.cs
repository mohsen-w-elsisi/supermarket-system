namespace SupermarketSystem.Entities;

public class InternalStockRequest(int id, string status, DateTime dateCreated, DateTime dateDismissed, int branchId, int warehouseId)
    : StockRequest(id, status, dateCreated, dateDismissed)
{
    public int BranchId { get; set; } = branchId;
    public int WarehouseId { get; set; } = warehouseId;
}

