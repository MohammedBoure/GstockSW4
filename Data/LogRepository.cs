using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for audit logs ([log]).
/// </summary>
public sealed class LogRepository
{
    public async Task<IReadOnlyList<AuditLogEntry>> GetLogsAsync(string? search = null, int limit = 500)
    {
        const string sql = """
            SELECT TOP (@limit)
                IDD AS Idd,
                ISNULL(userr, '') AS Userr,
                ISNULL(op, '') AS Op,
                ISNULL(typ, '') AS Typ,
                ISNULL(ref, '') AS Ref,
                ISNULL(client, '') AS Client,
                dat AS Dat,
                ISNULL(tim, '') AS Tim
            FROM log
            WHERE (@search IS NULL OR @search = ''
                   OR op LIKE '%' + @search + '%'
                   OR userr LIKE '%' + @search + '%'
                   OR ref LIKE '%' + @search + '%'
                   OR client LIKE '%' + @search + '%')
            ORDER BY IDD DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<AuditLogEntry>(sql, new { search = search?.Trim(), limit });
        return rows.AsList();
    }

    public async Task<int> WriteLogAsync(string user, string operation, string type = "", string reference = "", string client = "")
    {
        const string sql = """
            INSERT INTO log (userr, op, typ, ref, client, dat, tim)
            VALUES (@Userr, @Op, @Typ, @Ref, @Client, GETDATE(), @Tim);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new
        {
            Userr = user ?? string.Empty,
            Op = operation ?? string.Empty,
            Typ = type ?? string.Empty,
            Ref = reference ?? string.Empty,
            Client = client ?? string.Empty,
            Tim = DateTime.Now.ToString("HH:mm:ss")
        });
    }

    public async Task<bool> DeleteLogAsync(int idd)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteAsync("DELETE FROM log WHERE IDD = @Idd;", new { Idd = idd }) > 0;
    }

    public async Task ClearAllLogsAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM log;");
    }
}
