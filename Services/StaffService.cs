using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Data;

namespace SupermarketSystem.Services;

public class StaffService(IDataGateway dataGateway)
{
    private readonly IDataGateway DataGateway = dataGateway;

    private EmploymentLocationId? locationId;
    public EmploymentLocationId LocationId
    {
        get => locationId ?? throw new InvalidOperationException("LocationId is not set.");
        set => locationId = value;
    }

    public async Task<List<Employee>> GetStaff()
    {
        Logger.LogEvent($"Fetching staff for location {LocationId.Type} with ID {LocationId.Id}");
        var employeesAndBonuses = await DataGateway.GetEmployeesAndBonuses(LocationId);
        return [.. employeesAndBonuses.Select(e => e.Employee)];
    }

    public async Task<decimal> GetTotalPayroll()
    {
        Logger.LogEvent($"Calculating total payroll for location {LocationId.Type} with ID {LocationId.Id}");
        return await DataGateway.GetMonthlyPayroll(LocationId);
    }

    public async Task AssignBonus(int employeeId, decimal bonusAmount)
    {
        Logger.LogEvent($"Assigning bonus of {bonusAmount} to employee ID {employeeId}");
        await DataGateway.AssignBonus(new Bonus(employeeId, DateTime.Now, bonusAmount));
    }

    public async Task DismissEmployee(int employeeId)
    {
        Logger.LogEvent($"Dismissing employee ID {employeeId}");
        await DataGateway.DeleteEmployee(employeeId);
    }

    public async Task AddEmployee(UnassignedEmployeeCreationRequest request)
    {
        Logger.LogEvent($"Adding employee {request.Name}");
        await DataGateway.CreateEmployee(request.ToAssigned(LocationId));
    }
}
