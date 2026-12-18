using SupermarketSystem.Entities;
using SupermarketSystem.Auth;

namespace SupermarketSystem.Services;

public abstract class BaseLocationService
{
    protected readonly LocationAuthorisationHandler AuthorisationHandler;
    protected readonly Logger Logger = new();

    protected EmploymentLocationId? locationId;
    private readonly EmploymentLocationType? LocationType;

    public BaseLocationService(
        LocationAuthorisationHandler authorisationHandler,
        EmploymentLocationType? locationType = null
    )
    {
        AuthorisationHandler = authorisationHandler;
        Logger.ServiceName = GetType().Name;
        LocationType = locationType;
    }

    public EmploymentLocationId LocationId
    {
        get => locationId ?? throw new InvalidOperationException("LocationId is not set.");
        set
        {
            if (LocationType is not null && LocationType != value.Type)
                throw new ArgumentException($"LocationId type must be {LocationType}, but was {value.Type}.");
            locationId = value;
            AuthorisationHandler.LocationId = value;
            Logger.Location = value;
        }
    }
}
