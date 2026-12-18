using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Data;
using SupermarketSystem.Auth;

namespace SupermarketSystem.Services;

public class StaffService(
    IDataGateway dataGateway,
    LocationAuthorisationHandler authorisationHandler
    ) : BaseLocationService(authorisationHandler)
{
    private readonly IDataGateway DataGateway = dataGateway;

    public async Task<List<Employee>> GetStaff()
    {
        Logger.LogEvent("Fetching staff");
        await AuthorisationHandler.AssertAuthorised();
        var employeesAndBonuses = await DataGateway.GetEmployeesAndBonuses(LocationId);
        return [.. employeesAndBonuses.Select(e => e.Employee)];
    }

    public async Task<decimal> GetTotalPayroll()
    {
        Logger.LogEvent("Calculating total payroll");
        await AuthorisationHandler.AssertAuthorised();
        return await DataGateway.GetMonthlyPayroll(LocationId);
    }

    public async Task AssignBonus(int employeeId, decimal bonusAmount)
    {
        Logger.LogEvent($"Assigning bonus of {bonusAmount} to employee #{employeeId}");
        await AuthorisationHandler.AssertAuthorised();
        await DataGateway.AssignBonus(new Bonus(employeeId, DateTime.Now, bonusAmount));
    }

    public async Task DismissEmployee(int employeeId)
    {
        Logger.LogEvent($"Dismissing employee #{employeeId}");
        await AuthorisationHandler.AssertAuthorised();
        await DataGateway.DeleteEmployee(employeeId);
    }

    public async Task AddEmployee(UnassignedEmployeeCreationRequest request)
    {
        Logger.LogEvent($"Adding employee {request.Name}");
        await AuthorisationHandler.AssertAuthorised();
        await DataGateway.CreateEmployee(request.ToAssigned(LocationId));
    }
}
