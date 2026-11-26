namespace SupermarketSystem.Entities;

public class Branch(int id, string location, int managerId)
{
    public int Id { get; set; } = id;
    public string Location { get; set; } = location;
    public int ManagerId { get; set; } = managerId;

    public string Manager => "Someone do this class, this is example";
    public bool IsOperational => false;
}
