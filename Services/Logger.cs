namespace SupermarketSystem.Services;

public static class Logger
{
    public static void LogEvent(string message)
    {
        Console.WriteLine($"[{DateTime.Now}] {message}");
    }

    public static void LogError(string message)
    {
        Console.WriteLine($"[{DateTime.Now}] ERROR: {message}");
    }
}
