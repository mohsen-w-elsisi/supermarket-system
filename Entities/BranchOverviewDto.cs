namespace SupermarketSystem.Models;

public sealed record BranchOverviewDto(
    int BranchId,
    string Location,
    int TotalEmployees,
    decimal PayrollThisMonth,
    int TotalItems,
    bool? IsOperational,
    string OperationalStatusReason,
    int TotalReceiptsAndOrdersPastMonth,
    decimal RevenuePastMonth,
    decimal OnlineOrderPercentage,
    int ActiveStockRequests);
