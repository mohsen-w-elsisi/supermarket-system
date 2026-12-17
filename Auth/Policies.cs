using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SupermarketSystem.Data;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Auth;

public class LocationManagerRequirement : IAuthorizationRequirement
{ }

public class LocationManagerRequirementHandler(
    IDataGateway dataGateway
) : AuthorizationHandler<LocationManagerRequirement, EmploymentLocationId>
{
    private readonly IDataGateway _dataGateway = dataGateway;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        LocationManagerRequirement requirement,
        EmploymentLocationId locationId)
    {
        var serialisedUsserId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (serialisedUsserId is null) return;

        var userId = UserId.FromString(serialisedUsserId);
        if (userId.Type == UserType.Customer) return;

        EmploymentLocation? location = locationId.Type switch
        {
            EmploymentLocationType.Branch => await _dataGateway.GetBranch(locationId.Id),
            EmploymentLocationType.Warehouse => await _dataGateway.GetWarehouse(locationId.Id),
            _ => throw new UnreachableException()
        };
        if (location is null) return;

        if (location.ManagerId == userId.Id) context.Succeed(requirement);
    }
}
