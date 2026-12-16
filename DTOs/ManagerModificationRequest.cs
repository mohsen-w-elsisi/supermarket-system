namespace SupermarketSystem.DTOs;

using SupermarketSystem.Entities;

public sealed record ManagerModificationRequest(
    EmploymentLocationId LocationId,
    int NewManagerId,
    OldManagerAction OldManagerAction
);

public enum OldManagerAction
{
    Leave,
    Dismiss,
}
