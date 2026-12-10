namespace SupermarketSystem.Entities;

public sealed record ManagerModificationRequest(
    EmploymentLocation LocationType,
    string? LocationId,
    int NewManagerId,
    OldManagerAction OldManagerAction
);

public enum OldManagerAction
{
    Leave,
    Dismiss,
}
