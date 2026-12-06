namespace SupermarketSystem.Entities;

public class Employee(int id, string name, decimal salary, int WarehouseId, int BranchId)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public decimal Salary { get; set; } = salary;
    public int WarehouseId { get; set; } = WarehouseId;
    public int BranchId { get; set; } = BranchId;
}

