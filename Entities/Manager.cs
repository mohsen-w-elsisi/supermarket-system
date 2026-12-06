namespace SupermarketSystem.Entities;

public class Manager(int id, string name, decimal salary, int WarehouseId, int BranchId) : Employee(id, name, salary, WarehouseId, BranchId)
{
}

