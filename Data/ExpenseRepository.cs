using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for variable expenses ([frais]) and fixed overhead charges ([recup]).
/// </summary>
public sealed class ExpenseRepository
{
    public async Task<IReadOnlyList<ExpenseEntry>> GetExpensesAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null)
    {
        const string sql = """
            SELECT
                ID AS Id,
                ISNULL(desi, '') AS Desi,
                ISNULL(Typ, 'Dépense') AS Typ,
                ISNULL(dat, GETDATE()) AS Dat,
                ISNULL(qte, 1) AS Qte,
                ISNULL(prix, 0) AS Prix,
                ISNULL(mon, 0) AS Mon,
                ISNULL(tim, '') AS Tim
            FROM frais
            WHERE (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat < DATEADD(day, 1, @to))
              AND (@search IS NULL OR @search = '' OR desi LIKE '%' + @search + '%' OR Typ LIKE '%' + @search + '%')
            ORDER BY dat DESC, ID DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<ExpenseEntry>(sql, new
        {
            from = from?.Date,
            to = to?.Date,
            search = search?.Trim()
        })).AsList();
    }

    public async Task<int> AddExpenseAsync(ExpenseEntry entry, string operatorName)
    {
        entry.Dat = entry.Dat == default ? DateTime.Today : entry.Dat;
        entry.Tim = string.IsNullOrWhiteSpace(entry.Tim) ? DateTime.Now.ToString("HH:mm:ss") : entry.Tim;
        if (entry.Qte <= 0) entry.Qte = 1;
        entry.Mon = Math.Round((decimal)entry.Qte * entry.Prix, 2);

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var id = await conn.ExecuteScalarAsync<int>("""
                INSERT INTO frais (desi, Typ, dat, qte, prix, mon, tim)
                VALUES (@Desi, @Typ, @Dat, @Qte, @Prix, @Mon, @Tim);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """, entry, tx);

            await conn.ExecuteAsync("""
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, ncaisse)
                VALUES (@Nm, 'Dépense', @Mon, @Dat, @Tex, @Ref, @Tim, @Ncaisse);
                """, new
            {
                Nm = operatorName,
                Mon = -entry.Mon,
                entry.Dat,
                Tex = entry.Desi,
                Ref = $"FRAIS-{id}",
                entry.Tim,
                Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber
            }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FRAIS', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Dépense: {entry.Desi} ({entry.Mon:0.00})", Ref = $"FRAIS-{id}", entry.Tim }, tx);

            await tx.CommitAsync();
            return id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteExpenseAsync(int id, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var refTag = $"FRAIS-{id}";
            await conn.ExecuteAsync("DELETE FROM frais WHERE ID = @id;", new { id }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE ref = @refTag;", new { refTag }, tx);
            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FRAIS', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression dépense #{id}", Ref = refTag, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IReadOnlyList<FixedExpenseEntry>> GetFixedExpensesAsync(string? search = null)
    {
        const string sql = """
            SELECT
                id AS Id,
                ISNULL(desi, '') AS Desi,
                ISNULL(typ, '') AS Typ,
                ISNULL(mon, 0) AS Mon,
                ISNULL(per, '') AS Per,
                ISNULL(jrso, '30') AS Jrso,
                ISNULL(dat, GETDATE()) AS Dat,
                ISNULL(tim, '') AS Tim,
                ISNULL(pernom, 'Mensuel') AS Pernom
            FROM recup
            WHERE (@search IS NULL OR @search = '' OR desi LIKE '%' + @search + '%' OR typ LIKE '%' + @search + '%' OR pernom LIKE '%' + @search + '%')
            ORDER BY id DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<FixedExpenseEntry>(sql, new { search = search?.Trim() })).AsList();
    }

    public async Task<int> AddFixedExpenseAsync(FixedExpenseEntry entry, string operatorName)
    {
        entry.Dat = entry.Dat == default ? DateTime.Today : entry.Dat;
        entry.Tim = string.IsNullOrWhiteSpace(entry.Tim) ? DateTime.Now.ToString("HH:mm:ss") : entry.Tim;

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var id = await conn.ExecuteScalarAsync<int>("""
                INSERT INTO recup (desi, typ, mon, per, jrso, dat, tim, pernom)
                VALUES (@Desi, @Typ, @Mon, @Per, @Jrso, @Dat, @Tim, @Pernom);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """, entry, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CHARGES', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Charge fixe: {entry.Desi} ({entry.Mon:0.00})", Ref = $"RECUP-{id}", entry.Tim }, tx);

            await tx.CommitAsync();
            return id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteFixedExpenseAsync(int id, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            await conn.ExecuteAsync("DELETE FROM recup WHERE id = @id;", new { id }, tx);
            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CHARGES', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression charge fixe #{id}", Ref = $"RECUP-{id}", Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
