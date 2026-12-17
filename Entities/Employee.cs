namespace SupermarketSystem.Entities;

abstract public record Employee(
    int Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId,
    EmployeeType Type)
{
    public bool IsAssignedLocation => EmploymentLocationId is not null;
}

public record DeliveryMan(
    int Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId,
    string Vehicle) : Employee(
        Id,
        Name,
        Salary,
        EmploymentLocationId,
        EmployeeType.DeliveryMan);

public record Manager(
    int Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId) : Employee(
        Id,
        Name,
        Salary,
        EmploymentLocationId,
        EmployeeType.Manager);

public record Otherstaff(
    int Id,
    string Name,
    decimal Salary,
    EmploymentLocationId? EmploymentLocationId) : Employee(
        Id,
        Name,
        Salary,
        EmploymentLocationId,
        EmployeeType.Otherstaff);

public enum EmployeeType
{
    DeliveryMan,
    Manager,
    Otherstaff
}

