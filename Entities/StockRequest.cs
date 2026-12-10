namespace SupermarketSystem.Entities;

abstract public record StockRequest(
    int? Id,
    StockRequestStatus Status,
    DateTime DateCreated,
    DateTime? DateDismissed);

public record InternalStockRequest(
    int? Id,
    StockRequestStatus Status,
    DateTime DateCreated,
    DateTime? DateDismissed,
    int BranchId,
    int? WarehouseId)
    : StockRequest(Id, Status, DateCreated, DateDismissed);

public record ExternalStockRequest(
    int? Id,
    StockRequestStatus Status,
    DateTime DateCreated,
    DateTime? DateDismissed,
    int BranchId,
    int? SupplierId)
    : StockRequest(Id, Status, DateCreated, DateDismissed);

public record StockRequestWithContents<T>(T Request, List<QuantisedItem> Contents) where T : StockRequest;

public enum StockRequestStatus
{
    PendingCommitment,
    PendingDelivery,
    Completed,
    Dismissed
}
