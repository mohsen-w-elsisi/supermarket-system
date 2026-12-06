namespace SupermarketSystem.Entities;

public class Receipt(int id, DateTime date, decimal total, int branchId)
{
    public int Id { get; set; } = id;
    public DateTime Date { get; set; } = date;
    public decimal Total { get; set; } = total;
    public int BranchId { get; set; } = branchId;

}

