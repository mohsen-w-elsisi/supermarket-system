namespace SupermarketSystem.Entities;

public class Bonus(int employeeId, DateTime date, decimal amount)
{
    public int EmployeeId { get; set; } = employeeId;
    public DateTime Date { get; set; } = date;
    public decimal Amount { get; set; } = amount;
}

