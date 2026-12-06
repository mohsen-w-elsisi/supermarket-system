namespace SupermarketSystem.Entities;

public class Customer(int id, string name, string location, int points)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string Location { get; set; } = location;
    public int Points { get; set; } = points;
}

