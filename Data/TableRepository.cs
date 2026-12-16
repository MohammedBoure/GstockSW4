using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for POS table assignments ([tabl]).
/// </summary>
public sealed class TableRepository
{
    public async Task<IReadOnlyList<TableEntry>> GetAllAsync(string? floor = null)
    {
        const string sql = """
            SELECT
                id AS Id,
                ISNULL(tablnbr, '') AS Tablnbr,
                ISNULL(floor, 'Etage 01') AS Floor,
                ISNULL(comptoir, '1') AS Comptoir
            FROM tabl
            WHERE (@floor IS NULL OR @floor = '' OR floor = @floor)
            ORDER BY floor ASC, id ASC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<TableEntry>(sql, new { floor = floor?.Trim() })).AsList();
    }

    public async Task<int> AddAsync(string tablnbr, string floor = "Etage 01", string comptoir = "1")
    {
        const string sql = """
            INSERT INTO tabl (tablnbr, floor, comptoir)
            VALUES (@Tablnbr, @Floor, @Comptoir);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new
        {
            Tablnbr = tablnbr.Trim(),
            Floor = string.IsNullOrWhiteSpace(floor) ? "Etage 01" : floor.Trim(),
            Comptoir = string.IsNullOrWhiteSpace(comptoir) ? "1" : comptoir.Trim()
        });
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM tabl WHERE id = @id;", new { id });
    }
}
