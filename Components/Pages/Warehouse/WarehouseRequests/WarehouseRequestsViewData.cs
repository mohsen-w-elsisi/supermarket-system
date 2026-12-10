using SupermarketSystem.Entities;

namespace SupermarketSystem.Components.Pages.Warehouse.WarehouseRequests;

internal static class WarehouseRequestsViewData
{
    public static WarehouseRequestsData Create(int warehouseId)
    {
        var apples = new Item(1, 2.49m, "Apples");
        var bread = new Item(2, 1.79m, "Bread");
        var milk = new Item(3, 4.25m, "Milk");
        var coffee = new Item(4, 8.99m, "Coffee");

        IReadOnlyList<QuantisedItem> warehouseInventory =
        [
            new(apples, 50),
            new(bread, 8),
            new(milk, 4),
            new(coffee, 0)
        ];

        IReadOnlyList<WarehouseStockRequest> fulfillableRequests =
        [
            new(
                "Downtown Branch",
                new InternalStockRequest(101, StockRequestStatus.PendingDelivery, DateTime.Today.AddDays(-2), null, 1, warehouseId),
                [new(apples, 12), new(bread, 5)]),
            new(
                "Riverside Branch",
                new InternalStockRequest(102, StockRequestStatus.PendingDelivery, DateTime.Today.AddDays(-1), null, 2, warehouseId),
                [new(milk, 3)])
        ];

        IReadOnlyList<WarehouseStockRequest> unfulfillableRequests =
        [
            new(
                "Hilltop Branch",
                new InternalStockRequest(103, StockRequestStatus.PendingDelivery, DateTime.Today.AddDays(-3), null, 3, warehouseId),
                [new(milk, 9), new(bread, 6)]),
            new(
                "Market Street Branch",
                new InternalStockRequest(104, StockRequestStatus.PendingDelivery, DateTime.Today.AddDays(-4), null, 4, warehouseId),
                [new(coffee, 2)])
        ];

        return new WarehouseRequestsData(warehouseInventory, fulfillableRequests, unfulfillableRequests);
    }
}

internal sealed record WarehouseRequestsData(
    IReadOnlyList<QuantisedItem> WarehouseInventory,
    IReadOnlyList<WarehouseStockRequest> FulfillableRequests,
    IReadOnlyList<WarehouseStockRequest> UnfulfillableRequests);

internal sealed record WarehouseStockRequest(
    string OriginatingLocation,
    InternalStockRequest Request,
    IReadOnlyList<QuantisedItem> Contents);
