namespace SupermarketSystem.Entities;

public class StockRequest(int id, string status, DateTime dateCreated, DateTime dateDismissed)
{
    public int Id { get; set; } = id;
    public string Status { get; set; } = status;
    public DateTime DateCreated { get; set; } = dateCreated;
    public DateTime DateDismissed { get; set; } = dateDismissed;
}

