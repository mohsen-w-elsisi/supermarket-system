namespace SupermarketSystem.Entities;

public class OnlineOrder(int id, DateTime date, decimal total, int branchId, string status, int customerId, int deliveryManId, int paymentMethodId) : Receipt(id, date, total, branchId)
{
    public string Status { get; set; } = status;
    public int CustomerId { get; set; } = customerId;
    public int DeliveryManId { get; set; } = deliveryManId;
    public int PaymentMethodId { get; set; } = paymentMethodId;
}

