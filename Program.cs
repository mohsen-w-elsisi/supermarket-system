using Microsoft.AspNetCore.Authorization;
using MudBlazor.Services;
using SupermarketSystem.Data;
using SupermarketSystem.Components;
using SupermarketSystem.Services;
using SupermarketSystem.Auth;
using Microsoft.AspNetCore.Identity;
using SupermarketSystem.Connection;
using SupermarketSystem.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

builder.Services.AddSingleton<DatabaseConnection>();
builder.Services.AddScoped<BackendRepository>();
builder.Services.AddScoped<IDataGateway, DataGateway>();

builder.Services.AddIdentityCore<User>()
    .AddUserStore<UserStore>()
    .AddSignInManager();

builder.Services.AddAuthentication()
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
    });

builder.Services.AddScoped<IAuthorizationHandler, LocationManagerRequirementHandler>();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("LocationManager", policy =>
        policy.Requirements.Add(new LocationManagerRequirement()));

builder.Services.AddScoped<LocationAuthorisationHandler>();

builder.Services
    .AddScoped<AccountSettingService>()
    .AddScoped<StaffService>()
    .AddScoped<InventoryService>()
    .AddScoped<BranchReceiptService>()
    .AddScoped<BranchDiscountService>()
    .AddScoped<BranchOverviewService>()
    .AddScoped<WarehouseOverviewService>()
    .AddScoped<ManagersService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();
app.MapAuthEndpoints();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
