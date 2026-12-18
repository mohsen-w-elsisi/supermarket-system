using SupermarketSystem.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using SupermarketSystem.Services;

namespace SupermarketSystem.Auth;

public class LocationAuthorisationHandler(
    IAuthorizationService authorizationService,
    AuthenticationStateProvider authStateProvider,
    NavigationManager navigationManager
)
{
    private readonly IAuthorizationService authorizationService = authorizationService;
    private readonly AuthenticationStateProvider authStateProvider = authStateProvider;
    private readonly NavigationManager navigationManager = navigationManager;
    private readonly Logger Logger = new() { ServiceName = "Auth" };

    public EmploymentLocationId? LocationId { private get; set; }

    public async Task AssertAuthorised()
    {
        if (LocationId is not EmploymentLocationId locationId)
            throw new InvalidOperationException("LocationId is not set.");

        var authState = authStateProvider.GetAuthenticationStateAsync().Result;
        var user = authState.User;

        var result = await authorizationService.AuthorizeAsync(user, locationId, "LocationManager");

        if (!result.Succeeded)
        {
            Logger.Location = locationId;
            Logger.LogEvent("Attempted unauthorized access");
            navigationManager.NavigateTo("/access-denied");
        }
    }
}
