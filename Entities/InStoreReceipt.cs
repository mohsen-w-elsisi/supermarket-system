namespace SupermarketSystem.Entities;

public class InStoreReceipt(int id, DateTime date, decimal total, int branchId, int customerId)
    : Receipt(id, date, total, branchId)
{
    public int CustomerId { get; set; } = customerId;
}

