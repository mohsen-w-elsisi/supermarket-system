using SupermarketSystem.Entities;

namespace SupermarketSystem.Services;

public class Logger
{
    public EmploymentLocationId? Location { get; set; }
    public string ServiceName { get; set; } = "";

    public void LogEvent(string message)
    {
        LogBase();
        Console.WriteLine(message);
    }

    public void LogError(string message)
    {
        LogBase();
        Console.WriteLine($"ERROR: {message}");
    }

    private void LogBase()
    {
        var locationInfo = Location is EmploymentLocationId location ? $"{location.Type} #{location.Id}" : "No location";
        Console.Write($"[{DateTime.Now}] [{locationInfo}] [{ServiceName}]: ");
    }
}
