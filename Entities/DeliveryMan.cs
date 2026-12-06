namespace SupermarketSystem.Entities;

public class DeliveryMan(int id, string name, decimal salary, int WarehouseId, int BranchId, string vehicle) : Employee(id, name, salary, WarehouseId, BranchId)
{
    public string Vehicle { get; set; } = vehicle;
}

