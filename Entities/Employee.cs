namespace SupermarketSystem.Entities;

abstract public class Employee
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public int? WarehouseId { get; set; }
    public int? BranchId { get; set; }

    public EmploymentLocationType LocationType => BranchId is null ? EmploymentLocationType.Warehouse : EmploymentLocationType.Branch;
    public int LocationId => BranchId ?? WarehouseId ?? throw new InvalidOperationException("Employee must have either a WarehouseId or a BranchId.");

    public Employee(int? id, string name, decimal salary, EmploymentLocationType locationType, int locationId)
    {
        Id = id;
        Name = name;
        Salary = salary;

        switch (locationType)
        {
            case EmploymentLocationType.Warehouse:
                WarehouseId = locationId;
                BranchId = null;
                break;
            case EmploymentLocationType.Branch:
                BranchId = locationId;
                WarehouseId = null;
                break;
        }
    }

}

public class DeliveryMan(int? id, string name, decimal salary, EmploymentLocationType employmentLocation, int locationId, string vehicle) : Employee(id, name, salary, employmentLocation, locationId)
{
    public string Vehicle { get; set; } = vehicle;
}

public class Manager(int? id, string name, decimal salary, EmploymentLocationType employmentLocation, int locationId) : Employee(id, name, salary, employmentLocation, locationId)
{
}

public class Otherstaff(int? id, string name, decimal salary, EmploymentLocationType employmentLocation, int locationId) : Employee(id, name, salary, employmentLocation, locationId)
{
}

