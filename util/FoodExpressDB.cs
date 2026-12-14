
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace FoodExpress.Util;

public static class DBConnection
{
    private static string? _connectionString;

    public static string GetConnectionString()
    {
        
        IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        string? connectionString = config.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found in appsettings.json.");

        _connectionString = connectionString;
        return _connectionString;
    }

    public static SqlConnection GetConnection()
    {
        SqlConnection con = new SqlConnection(GetConnectionString());
        con.Open();
        return con;
    }
}
