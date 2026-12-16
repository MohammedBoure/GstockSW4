namespace GStockSW4.Services;

/// <summary>
/// SQL Server connection configuration placeholder for backend integration.
/// Reads GSTOCK_CONNECTION_STRING from environment variables if defined.
/// </summary>
public static class DatabaseSettings
{
    public const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=gstock;Integrated Security=True;TrustServerCertificate=True;";

    public static string GetConnectionString()
    {
        var env = Environment.GetEnvironmentVariable("GSTOCK_CONNECTION_STRING");
        return string.IsNullOrWhiteSpace(env) ? DefaultConnectionString : env;
    }
}
