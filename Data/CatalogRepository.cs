using Dapper;

namespace GStockSW4.Data;

public enum CatalogKind
{
    Unit,
    Category,
    Family,
    Family2,
    Group
}

/// <summary>
/// Data access repository for lookup catalogs: tunit, typmark, fammi, fammi2, Tgroupe.
/// </summary>
public sealed class CatalogRepository
{
    private static (string Table, string Column) ResolveMeta(CatalogKind kind) => kind switch
    {
        CatalogKind.Unit => ("tunit", "Unit"),
        CatalogKind.Category => ("typmark", "mark"),
        CatalogKind.Family => ("fammi", "fammi"),
        CatalogKind.Family2 => ("fammi2", "fammi"),
        CatalogKind.Group => ("Tgroupe", "groupp"),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public async Task<IReadOnlyList<string>> GetItemsAsync(CatalogKind kind)
    {
        var (table, col) = ResolveMeta(kind);
        var sql = $"SELECT ISNULL({col}, '') FROM {table} WHERE ISNULL({col}, '') <> '' ORDER BY {col};";
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<string>(sql);
        return rows.AsList();
    }

    public async Task<bool> AddItemAsync(CatalogKind kind, string value)
    {
        var clean = (value ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(clean)) return false;

        var (table, col) = ResolveMeta(kind);
        await using var conn = SqlConnectionFactory.CreateConnection();
        var existsSql = $"SELECT COUNT(1) FROM {table} WHERE UPPER(LTRIM(RTRIM({col}))) = UPPER(@val);";
        if (await conn.ExecuteScalarAsync<int>(existsSql, new { val = clean }) > 0)
            return false;

        var insertSql = $"INSERT INTO {table} ({col}) VALUES (@val);";
        await conn.ExecuteAsync(insertSql, new { val = clean });
        return true;
    }

    public async Task<bool> DeleteItemAsync(CatalogKind kind, string value)
    {
        var clean = (value ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(clean)) return false;

        var (table, col) = ResolveMeta(kind);
        var sql = $"DELETE FROM {table} WHERE LTRIM(RTRIM({col})) = @val;";
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteAsync(sql, new { val = clean }) > 0;
    }
}
