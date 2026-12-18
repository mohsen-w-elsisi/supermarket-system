using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SupermarketSystem.Services;

namespace SupermarketSystem.Auth;

public static class AppExtensions
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var authEndpoints = app.MapGroup("/auth");
        var logger = new Logger { ServiceName = "Auth" };

        authEndpoints.MapPost("/login", async (
            [FromForm] string username,
            [FromForm] string password,
            SignInManager<User> signInManager,
            UserManager<User> userManager
        ) =>
        {
            var user = await userManager.FindByNameAsync(username);
            if (user == null)
            {
                logger.LogEvent($"Login attempt for user {username}: User not found");
                return Results.BadRequest();
            }
            var result = await signInManager.PasswordSignInAsync(user, password, true, false);
            logger.LogEvent($"Login attempt for user {username}: {(result.Succeeded ? "Success" : "Failure")}");
            return result.Succeeded ? Results.Redirect("/") : Results.Unauthorized();
        });

        authEndpoints.MapGet("/logout", async (
            SignInManager<User> signInManager
        ) =>
        {
            await signInManager.SignOutAsync();
            logger.LogEvent("User logged out.");
        });
    }
}
