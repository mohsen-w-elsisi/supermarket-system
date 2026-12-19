namespace SupermarketSystem.Connection;

using Microsoft.Data.SqlClient;

//FOR MOAMEN
public sealed class DatabaseConnection
{
    private readonly string _connectionString;

    public DatabaseConnection(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SupermarketDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'SupermarketDatabase' is not configured.");

        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'SupermarketDatabase' cannot be empty.");
        }
    }

    public SqlConnection CreateConnection() => new(_connectionString);
}
