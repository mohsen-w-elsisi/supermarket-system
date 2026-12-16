namespace SupermarketSystem.Entities;

public record struct EmploymentLocationId(EmploymentLocationType Type, int Id);

public record EmploymentLocation(
    int Id,
    string Location,
    int ManagerId,
    bool IsOperational,
    EmploymentLocationType Type
)
{
    public EmploymentLocationId EmploymentLocationId => new(Type, Id);

    public Branch ToBranch() => Type == EmploymentLocationType.Branch
        ? new Branch(Id, Location, ManagerId, IsOperational)
        : throw new InvalidOperationException("EmploymentLocation is not a Branch");

    public Warehouse ToWarehouse() => Type == EmploymentLocationType.Warehouse
        ? new Warehouse(Id, Location, ManagerId, IsOperational)
        : throw new InvalidOperationException("EmploymentLocation is not a Warehouse");
};

public sealed record Branch(
    int Id,
    string Location,
    int ManagerId,
    bool IsOperational
) : EmploymentLocation(Id, Location, ManagerId, IsOperational, EmploymentLocationType.Branch);

public sealed record Warehouse(
    int Id,
    string Location,
    int ManagerId,
    bool IsOperational
) : EmploymentLocation(Id, Location, ManagerId, IsOperational, EmploymentLocationType.Warehouse);

public enum EmploymentLocationType
{
    Branch,
    Warehouse
}

