namespace SupermarketSystem.Entities;

public class Item(int id, decimal price, string name)
{
    public int Id { get; set; } = id;
    public decimal Price { get; set; } = price;
    public string Name { get; set; } = name;
}

