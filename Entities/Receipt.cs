namespace SupermarketSystem.Entities;

public abstract record Receipt(
    int Id,
    DateTime Date,
    decimal Total,
    int BranchId
);

public record ReceiptWithCustomer(
    int Id,
    DateTime Date,
    decimal Total,
    int BranchId,
    int? CustomerId
) : Receipt(Id, Date, Total, BranchId);

public record OnlineOrder(
    int Id,
    DateTime Date,
    decimal Total,
    int BranchId,
    OnlineOrderStatus Status,
    int CustomerId,
    int? DeliveryManId,
    int PaymentMethodId
) : Receipt(Id, Date, Total, BranchId);

public record ReceiptWithItems<T>(T Receipt, List<QuantisedItem> Items) where T : Receipt;

public enum OnlineOrderStatus
{
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled
}
