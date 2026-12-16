using GStockSW4.Services;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Data;

/// <summary>
/// Creates and tests SQL Server connections against database [gstock].
/// </summary>
public static class SqlConnectionFactory
{
    public static SqlConnection CreateConnection(string? serverOverride = null)
    {
        return new SqlConnection(DatabaseSettings.GetConnectionString(serverOverride));
    }

    public static async Task<(bool Success, string Message)> TestConnectionAsync(string? serverOverride = null)
    {
        try
        {
            await using var conn = CreateConnection(serverOverride);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1";
            await cmd.ExecuteScalarAsync();
            return (true, "Connecté");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}
