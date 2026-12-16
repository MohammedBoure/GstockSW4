using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for user accounts ([account]).
/// </summary>
public sealed class AccountRepository
{
    public async Task<IReadOnlyList<Account>> GetSelectableUsersAsync()
    {
        const string sql = """
            SELECT ID, ISNULL(Typ, 'USER') AS Typ, ISNULL(nom, '') AS Nom,
                   ISNULL(mdp, '') AS Mdp, ISNULL(del, '1') AS Del
            FROM account
            WHERE ISNULL(del, '1') <> '0'
            ORDER BY nom;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<Account>(sql);
        return rows.AsList();
    }

    public async Task<Account?> AuthenticateAsync(string username, string password)
    {
        const string sql = """
            SELECT TOP 1 ID, ISNULL(Typ, 'USER') AS Typ, ISNULL(nom, '') AS Nom,
                   ISNULL(mdp, '') AS Mdp, ISNULL(del, '1') AS Del
            FROM account
            WHERE nom = @nom AND ISNULL(mdp, '') = @mdp;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Account>(sql, new
        {
            nom = (username ?? string.Empty).Trim(),
            mdp = password ?? string.Empty
        });
    }

    public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM account
            WHERE UPPER(LTRIM(RTRIM(nom))) = UPPER(LTRIM(RTRIM(@nom)))
              AND (@excludeId IS NULL OR ID <> @excludeId);
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new { nom = username ?? string.Empty, excludeId }) > 0;
    }

    public async Task<int> AddUserAsync(string nom, string typ, string mdp)
    {
        const string sql = """
            INSERT INTO account (Typ, nom, mdp, del)
            VALUES (@Typ, @Nom, @Mdp, '1');
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new
        {
            Typ = string.IsNullOrWhiteSpace(typ) ? "USER" : typ.Trim().ToUpperInvariant(),
            Nom = nom.Trim(),
            Mdp = mdp ?? string.Empty
        });
    }

    public async Task<bool> UpdateUserAsync(int id, string nom, string typ, string mdp)
    {
        const string sql = """
            UPDATE account
            SET Typ = @Typ, nom = @Nom, mdp = @Mdp
            WHERE ID = @Id AND ISNULL(del, '1') <> '0';
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteAsync(sql, new
        {
            Id = id,
            Typ = string.IsNullOrWhiteSpace(typ) ? "USER" : typ.Trim().ToUpperInvariant(),
            Nom = nom.Trim(),
            Mdp = mdp ?? string.Empty
        }) > 0;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        const string sql = """
            DELETE FROM account
            WHERE ID = @Id AND ISNULL(del, '1') <> '0';
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteAsync(sql, new { Id = id }) > 0;
    }
}
