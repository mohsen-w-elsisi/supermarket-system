using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;

namespace SupermarketSystem.Services;

public class StaffService(
    IDataGateway dataGateway,
    IAuthorizationService authorizationService,
    AuthenticationStateProvider authStateProvider,
    NavigationManager navigationManager
    )
{
    private readonly IDataGateway DataGateway = dataGateway;
    private readonly IAuthorizationService authorizationService = authorizationService;
    private readonly AuthenticationStateProvider authStateProvider = authStateProvider;
    private readonly NavigationManager navigationManager = navigationManager;

    private EmploymentLocationId? locationId;
    public EmploymentLocationId LocationId
    {
        get => locationId ?? throw new InvalidOperationException("LocationId is not set.");
        set => locationId = value;
    }

    private async Task AssertAuthorised()
    {
        var authState = authStateProvider.GetAuthenticationStateAsync().Result;
        var user = authState.User;

        var result = await authorizationService.AuthorizeAsync(user, LocationId, "LocationManager");

        if (!result.Succeeded)
        {
            Logger.LogEvent("Attempted unauthorized access to staff management for location " + LocationId.Type + " #" + LocationId.Id);
            navigationManager.NavigateTo("/access-denied");
        }
    }

    public async Task<List<Employee>> GetStaff()
    {
        Logger.LogEvent($"Fetching staff for location {LocationId.Type} with ID {LocationId.Id}");
        await AssertAuthorised();
        var employeesAndBonuses = await DataGateway.GetEmployeesAndBonuses(LocationId);
        return [.. employeesAndBonuses.Select(e => e.Employee)];
    }

    public async Task<decimal> GetTotalPayroll()
    {
        Logger.LogEvent($"Calculating total payroll for location {LocationId.Type} with ID {LocationId.Id}");
        await AssertAuthorised();
        return await DataGateway.GetMonthlyPayroll(LocationId);
    }

    public async Task AssignBonus(int employeeId, decimal bonusAmount)
    {
        Logger.LogEvent($"Assigning bonus of {bonusAmount} to employee ID {employeeId}");
        await AssertAuthorised();
        await DataGateway.AssignBonus(new Bonus(employeeId, DateTime.Now, bonusAmount));
    }

    public async Task DismissEmployee(int employeeId)
    {
        Logger.LogEvent($"Dismissing employee ID {employeeId}");
        await AssertAuthorised();
        await DataGateway.DeleteEmployee(employeeId);
    }

    public async Task AddEmployee(UnassignedEmployeeCreationRequest request)
    {
        Logger.LogEvent($"Adding employee {request.Name}");
        await AssertAuthorised();
        await DataGateway.CreateEmployee(request.ToAssigned(LocationId));
    }
}
