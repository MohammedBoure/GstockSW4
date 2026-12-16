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

    public static SqlConnection CreateConnection(NetworkConfig config)
    {
        return new SqlConnection(DatabaseSettings.BuildConnectionString(config));
    }

    public static async Task<(bool Success, string Message)> TestConnectionAsync(
        string? serverOverride = null,
        CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection(serverOverride);
            await conn.OpenAsync(ct);
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1";
            await cmd.ExecuteScalarAsync(ct);
            return (true, "Connecté");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public static async Task<(bool Success, string Message)> TestConnectionAsync(
        NetworkConfig config,
        CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection(config);
            await conn.OpenAsync(ct);
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1";
            await cmd.ExecuteScalarAsync(ct);
            return (true, $"Connecté ({config.ServerName})");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}
