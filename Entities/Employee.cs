namespace SupermarketSystem.Entities;

abstract public class Employee
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public int? WarehouseId { get; set; }
    public int? BranchId { get; set; }

    public EmploymentLocation EmploymentLocation => BranchId is null ? EmploymentLocation.Warehouse : EmploymentLocation.Branch;
    public int LocationId => BranchId ?? WarehouseId ?? throw new InvalidOperationException("Employee must have either a WarehouseId or a BranchId.");

    public Employee(int? id, string name, decimal salary, EmploymentLocation employmentLocation, int locationId)
    {
        Id = id;
        Name = name;
        Salary = salary;

        switch (employmentLocation)
        {
            case EmploymentLocation.Warehouse:
                WarehouseId = locationId;
                BranchId = null;
                break;
            case EmploymentLocation.Branch:
                BranchId = locationId;
                WarehouseId = null;
                break;
        }
    }

}

public enum EmploymentLocation
{
    Warehouse,
    Branch
}

public class DeliveryMan(int? id, string name, decimal salary, EmploymentLocation employmentLocation, int locationId, string vehicle) : Employee(id, name, salary, employmentLocation, locationId)
{
    public string Vehicle { get; set; } = vehicle;
}

public class Manager(int? id, string name, decimal salary, EmploymentLocation employmentLocation, int locationId) : Employee(id, name, salary, employmentLocation, locationId)
{
}

public class Otherstaff(int? id, string name, decimal salary, EmploymentLocation employmentLocation, int locationId) : Employee(id, name, salary, employmentLocation, locationId)
{
}

