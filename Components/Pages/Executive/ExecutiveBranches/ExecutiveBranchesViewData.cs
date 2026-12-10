using SupermarketSystem.Entities;

namespace SupermarketSystem.Components.Pages.Executive.ExecutiveBranches;

internal static class ExecutiveBranchesViewData
{
    public static ExecutiveBranchesData Create()
    {
        IReadOnlyList<global::Branch> branches =
        [
            new(1, "Downtown", 101, true),
            new(2, "Riverside", 102, true),
            new(3, "Hilltop", 103, false),
            new(4, "Market Street", 104, true)
        ];

        IReadOnlyDictionary<int, (decimal Sales, decimal StockValue)> branchFigures =
            new Dictionary<int, (decimal Sales, decimal StockValue)>
            {
                [1] = (24_850m, 5_320m),
                [2] = (18_420m, 3_875m),
                [3] = (9_750m, 2_140m),
                [4] = (31_200m, 6_450m)
            };

        IReadOnlyList<Manager> managers =
        [
            new(101, "Alex Morgan", 5_000m, SupermarketSystem.Entities.EmploymentLocation.Branch, 1),
            new(102, "Jordan Lee", 5_000m, SupermarketSystem.Entities.EmploymentLocation.Branch, 2),
            new(103, "Taylor Kim", 5_000m, SupermarketSystem.Entities.EmploymentLocation.Branch, 3),
            new(104, "Sam Patel", 5_000m, SupermarketSystem.Entities.EmploymentLocation.Branch, 4),
            new(105, "Casey Brooks", 5_500m, SupermarketSystem.Entities.EmploymentLocation.Warehouse, 1),
            new Manager(106, "Morgan Reed", 4_800m, SupermarketSystem.Entities.EmploymentLocation.Branch, 0)
            {
                BranchId = null,
                WarehouseId = null
            }
        ];

        return new ExecutiveBranchesData(branches, branchFigures, managers);
    }
}

internal sealed record ExecutiveBranchesData(
    IReadOnlyList<global::Branch> Branches,
    IReadOnlyDictionary<int, (decimal Sales, decimal StockValue)> BranchFigures,
    IReadOnlyList<Manager> Managers);
