using System.Diagnostics;
using SupermarketSystem.Auth;
using SupermarketSystem.Data;
using SupermarketSystem.DTOs;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Services;

public class InventoryService(
    IDataGateway dataGateway,
    LocationAuthorisationHandler authorisationHandler
    ) : BaseLocationService(authorisationHandler)
{
    private readonly IDataGateway DataGateway = dataGateway;

    public async Task<IReadOnlyList<QuantisedItem>> GetInventory()
    {
        Logger.LogEvent("Fetching inventory");
        await AuthorisationHandler.AssertAuthorised();

        return LocationId.Type switch
        {
            EmploymentLocationType.Branch => await DataGateway.GetInventoryOfBranch(LocationId.Id),
            EmploymentLocationType.Warehouse => await DataGateway.GetInventoryOfWarehouse(LocationId.Id),
            _ => throw new UnreachableException()
        };
    }

    public async Task<IReadOnlyList<Item>> GetItemCatalog()
    {
        Logger.LogEvent("Fetching item catalog");
        await AuthorisationHandler.AssertAuthorised();
        return await DataGateway.GetItemCatalog();
    }

    public async Task CreateStockRequest(List<QuantisedItem> requestContents)
    {
        Logger.LogEvent($"Creating stock request");
        await AuthorisationHandler.AssertAuthorised();

        var request = new StockRequestCreationRequest(requestContents, LocationId);
        switch (LocationId.Type)
        {
            case EmploymentLocationType.Branch:
                await DataGateway.CreateInternalStockRequest(request);
                return;
            case EmploymentLocationType.Warehouse:
                await DataGateway.CreateExternalStockRequest(request);
                return;
            default:
                throw new UnreachableException();
        }
    }
}
