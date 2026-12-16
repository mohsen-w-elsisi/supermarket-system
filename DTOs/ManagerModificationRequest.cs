namespace SupermarketSystem.DTOs;

using SupermarketSystem.Entities;

public sealed record ManagerModificationRequest(
    EmploymentLocationType LocationType,
    string? LocationId,
    int NewManagerId,
    OldManagerAction OldManagerAction
);

public enum OldManagerAction
{
    Leave,
    Dismiss,
}
