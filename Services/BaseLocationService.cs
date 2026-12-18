using SupermarketSystem.Entities;
using SupermarketSystem.Auth;

namespace SupermarketSystem.Services;

public abstract class BaseLocationService
{
    protected readonly LocationAuthorisationHandler AuthorisationHandler;
    protected readonly Logger Logger = new();

    protected EmploymentLocationId? locationId;

    public BaseLocationService(LocationAuthorisationHandler authorisationHandler)
    {
        AuthorisationHandler = authorisationHandler;
        Logger.ServiceName = GetType().Name;
    }

    public EmploymentLocationId LocationId
    {
        get => locationId ?? throw new InvalidOperationException("LocationId is not set.");
        set
        {
            locationId = value;
            AuthorisationHandler.LocationId = value;
            Logger.Location = value;
        }
    }
}
