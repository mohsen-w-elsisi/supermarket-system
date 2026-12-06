namespace SupermarketSystem.Entities;

public class Branch(int id, string location, bool isOprational, int MangerId)
{
    public int Id { get; set; } = id;
    public string Location { get; set; } = location;
    public bool IsOprational { get; set; } = isOprational;
    public int MangerId { get; set; } = MangerId;
}

