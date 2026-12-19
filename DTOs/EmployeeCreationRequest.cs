using SupermarketSystem.Entities;

namespace SupermarketSystem.DTOs;

public record UnassignedEmployeeCreationRequest(
    string Name,
    decimal Salary,
    EmployeeType Type,
    string? Vehicle
)
{
    public AssignedEmployeeCreationRequest ToAssigned(EmploymentLocationId? locationId) => new(
        Name,
        Salary,
        Type,
        Vehicle,
        locationId
    );
}

public record AssignedEmployeeCreationRequest(
    string Name,
    decimal Salary,
    EmployeeType Type,
    string? Vehicle,
    EmploymentLocationId? LocationId
) : UnassignedEmployeeCreationRequest(
    Name,
    Salary,
    Type,
    Vehicle
);
