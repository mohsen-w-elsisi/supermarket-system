namespace SupermarketSystem.Entities;

abstract public record Employee(
    int? Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId)
{
    public bool IsAssignedLocation => EmploymentLocationId is not null;
}

public record DeliveryMan(
    int? Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId,
    string Vehicle) : Employee(Id, Name, Salary, EmploymentLocationId);

public record Manager(
    int? Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId) : Employee(Id, Name, Salary, EmploymentLocationId);

public record Otherstaff(
    int? Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId) : Employee(Id, Name, Salary, EmploymentLocationId);

