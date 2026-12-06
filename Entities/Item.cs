namespace SupermarketSystem.Entities;

public class Item(int id, decimal price)
{
    public int Id { get; set; } = id;
    public decimal Price { get; set; } = price;
}

