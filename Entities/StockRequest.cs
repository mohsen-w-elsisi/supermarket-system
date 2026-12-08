namespace SupermarketSystem.Entities;

abstract public class StockRequest(int? id, StockRequestStatus status, DateTime dateCreated, DateTime? dateDismissed)
{
    public int? Id { get; set; } = id;
    public StockRequestStatus Status { get; set; } = status;
    public DateTime DateCreated { get; set; } = dateCreated;
    public DateTime? DateDismissed { get; set; } = dateDismissed;
}

public class InternalStockRequest(int? id, StockRequestStatus status, DateTime dateCreated, DateTime? dateDismissed, int branchId, int? warehouseId)
    : StockRequest(id, status, dateCreated, dateDismissed)
{
    public int BranchId { get; set; } = branchId;
    public int? WarehouseId { get; set; } = warehouseId;
}

public class ExternalStockRequest(int? id, StockRequestStatus status, DateTime dateCreated, DateTime? dateDismissed, int warehouseId, int? supplierId)
    : StockRequest(id, status, dateCreated, dateDismissed)
{
    public int WarehouseId { get; set; } = warehouseId;
    public int? SupplierId { get; set; } = supplierId;
}

public record StockRequestWithContents<T>(T Request, List<QuantisedItem> Contents) where T : StockRequest;

public enum StockRequestStatus
{
    PendingCommitment,
    PendingDelivery,
    Completed,
    Dismissed
}
