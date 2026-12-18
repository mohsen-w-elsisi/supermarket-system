using Microsoft.AspNetCore.Components.Authorization;
using SupermarketSystem.Auth;
using SupermarketSystem.Data;
using SupermarketSystem.DTOs;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Services;

public class WarehouseOverviewService(
    IDataGateway dataGateway,
    AuthenticationStateProvider authStateProvider,
    LocationAuthorisationHandler authorisationHandler
    ) : BaseLocationService(authorisationHandler, EmploymentLocationType.Warehouse)
{
    private readonly IDataGateway DataGateway = dataGateway;
    private readonly AuthenticationStateProvider AuthStateProvider = authStateProvider;

    public async Task<WarehouseOverview> GetOverview()
    {
        Logger.LogEvent("Fetching warehouse overview");
        await AuthorisationHandler.AssertAuthorised();
        return await DataGateway.GetWarehouseOverview(LocationId.Id);
    }

    public async Task<string> GetUserName()
    {
        var authState = await AuthStateProvider.GetAuthenticationStateAsync();
        return authState.User.Identity.Name;
    }
}
