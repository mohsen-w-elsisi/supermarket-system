using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using SupermarketSystem.Auth;
using SupermarketSystem.Data;

namespace SupermarketSystem.Services;

public class AccountSettingService(
    IDataGateway dataGateway,
    UserManager<User> userManager,
    AuthenticationStateProvider authenticationStateProvider)
{
    private readonly Logger Logger = new() { ServiceName = "Auth" };

    public async Task<string> GetUserName()
    {
        User user = await GetCurrentUser();
        return user.Name;
    }

    public async Task ChangePassword(string newPassword)
    {
        Logger.LogEvent("Changing current user's password");

        if (string.IsNullOrWhiteSpace(newPassword))
            throw new ArgumentException("Password cannot be empty.", nameof(newPassword));

        User user = await GetCurrentUser();
        foreach (IPasswordValidator<User> validator in userManager.PasswordValidators)
        {
            IdentityResult result = await validator.ValidateAsync(userManager, user, newPassword);
            if (!result.Succeeded)
                throw new ArgumentException(
                    string.Join(" ", result.Errors.Select(error => error.Description)),
                    nameof(newPassword));
        }

        string passwordHash = userManager.PasswordHasher.HashPassword(user, newPassword);
        bool updated = user.Type switch
        {
            UserType.Employee => await dataGateway.SetEmployeePassword(user.Id.Id, passwordHash),
            UserType.Customer => await dataGateway.SetCustomerPassword(user.Id.Id, passwordHash),
            _ => throw new ArgumentOutOfRangeException(nameof(user), user.Type, "Unsupported user type.")
        };

        if (!updated)
            throw new InvalidOperationException("The password could not be updated.");
    }

    private async Task<User> GetCurrentUser()
    {
        ClaimsPrincipal principal = (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
        if (principal.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        return await userManager.GetUserAsync(principal)
            ?? throw new InvalidOperationException("The authenticated user could not be loaded.");
    }
}
