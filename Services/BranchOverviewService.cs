using Microsoft.AspNetCore.Components.Authorization;
using SupermarketSystem.Auth;
using SupermarketSystem.Data;
using SupermarketSystem.DTOs;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Services;

public class BranchOverviewService(
    IDataGateway dataGateway,
    LocationAuthorisationHandler authorisationHandler,
    AuthenticationStateProvider authStateProvider
    ) : BaseLocationService(authorisationHandler)
{
    private readonly IDataGateway DataGateway = dataGateway;
    private readonly AuthenticationStateProvider authStateProvider = authStateProvider;

    public async Task<BranchOverview> GetOverview()
    {
        Logger.LogEvent("Fetching branch overview");
        await AuthorisationHandler.AssertAuthorised();
        AssertBranchLocation();
        return await DataGateway.GetBranchOverview(LocationId.Id);
    }

    public async Task<string> GetManagerName()
    {
        var state = await authStateProvider.GetAuthenticationStateAsync();
        return state.User.Identity?.Name ?? "...";
    }

    private void AssertBranchLocation()
    {
        if (LocationId.Type != EmploymentLocationType.Branch)
            throw new InvalidOperationException("Branch overview requires a branch location.");
    }
}
