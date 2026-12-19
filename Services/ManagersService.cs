using SupermarketSystem.Data;
using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using System.Diagnostics;

namespace SupermarketSystem.Services;

class ManagersService(IDataGateway dataGateway)
{
    private readonly IDataGateway Datagateway = dataGateway;
    private readonly Logger logger = new()
    {
        ServiceName = nameof(ManagersService)
    };

    public async Task CreateManager(UnassignedEmployeeCreationRequest request)
    {
        logger.LogEvent($"Creating manager {request.Name}");
        var completeRequest = request.ToAssigned(null);
        await Datagateway.CreateEmployee(completeRequest);
    }

    public async Task DismissManager(int managerId)
    {
        logger.LogEvent($"Dismissing manager {managerId}");
        await Datagateway.DeleteEmployee(managerId);
    }

    public async Task<IReadOnlyList<ManagerAndLocation>> GetManagers()
    {
        logger.LogEvent($"Getting managers");

        var managers = (await Datagateway.GetEmployees())
            .Where(e => e.Type == EmployeeType.Manager)
            .Cast<Manager>()
            .ToList();

        var locations = managers
            .Select(m => m.EmploymentLocationId)
            .Select(GetEmploymentLocation)
            .Select(t => t.Result)
            .ToList();

        return [.. managers.Zip(
            locations,
            (manager, location) => new ManagerAndLocation(manager, location)
        )];
    }

    private async Task<EmploymentLocation?> GetEmploymentLocation(EmploymentLocationId? locationId)
    {
        if (locationId is not EmploymentLocationId id) return null;
        return id.Type switch
        {
            EmploymentLocationType.Branch => await Datagateway.GetBranch(id.Id),
            EmploymentLocationType.Warehouse => await Datagateway.GetWarehouse(id.Id),
            _ => throw new UnreachableException()
        };
    }
}