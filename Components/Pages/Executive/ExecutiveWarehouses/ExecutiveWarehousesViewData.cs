using SupermarketSystem.Entities;

namespace SupermarketSystem.Components.Pages.Executive.ExecutiveWarehouses;

internal static class ExecutiveWarehousesViewData
{
    public static ExecutiveWarehousesData Create()
    {
        IReadOnlyList<global::Warehouse> warehouses =
        [
            new(1, "Central Distribution", 105, true),
            new(2, "Riverside Warehouse", 0, true),
            new(3, "Northside Warehouse", 0, false),
            new(4, "Market Street Warehouse", 0, true)
        ];

        IReadOnlyDictionary<int, (int OrdersFulfilled, decimal StockValue)> warehouseFigures =
            new Dictionary<int, (int OrdersFulfilled, decimal StockValue)>
            {
                [1] = (1_250, 53_200m),
                [2] = (980, 38_750m),
                [3] = (710, 21_400m),
                [4] = (1_430, 64_500m)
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

        return new ExecutiveWarehousesData(warehouses, warehouseFigures, managers);
    }
}

internal sealed record ExecutiveWarehousesData(
    IReadOnlyList<global::Warehouse> Warehouses,
    IReadOnlyDictionary<int, (int OrdersFulfilled, decimal StockValue)> WarehouseFigures,
    IReadOnlyList<Manager> Managers);
