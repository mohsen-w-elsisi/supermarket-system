namespace SupermarketSystem.Entities;

public class PaymentMethod(int id, string paymentType)
{
    public int Id { get; set; } = id;
    public string PaymentType { get; set; } = paymentType;
}

