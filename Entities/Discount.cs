namespace SupermarketSystem.Entities;

public class Discount(int id, DateTime startDate, DateTime endDate, decimal amount)
{
    public int Id { get; set; } = id;
    public DateTime StartDate { get; set; } = startDate;
    public DateTime EndDate { get; set; } = endDate;
    public decimal Amount { get; set; } = amount;

    public bool IsActive => StartDate <= DateTime.Today && EndDate >= DateTime.Today;
}
