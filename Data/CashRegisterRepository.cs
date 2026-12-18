using Dapper;
using GStockSW4.Models;
using GStockSW4.Services.Hardware;

namespace GStockSW4.Data;

public sealed record StationCashSummary(short Ncaisse, decimal TotalIn, decimal TotalOut, decimal Balance, int TxCount);

/// <summary>
/// Data access repository for cash register inflows/outflows ([caisse]) with per-terminal separation (ncaisse).
/// </summary>
public sealed class CashRegisterRepository
{
    public async Task<IReadOnlyList<CashEntry>> GetEntriesAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? directionFilter = null,
        string? typeFilter = null,
        string? search = null,
        int? stationFilter = null)
    {
        const string sql = """
            SELECT
                id AS Id,
                ISNULL(nm, '') AS Nm,
                ISNULL(typ, '') AS Typ,
                ISNULL(mon, 0) AS Mon,
                ISNULL(dat, GETDATE()) AS Dat,
                ISNULL(tex, '') AS Tex,
                ISNULL(ref, '') AS Ref,
                ISNULL(ref_c, '') AS RefC,
                ISNULL(tim, '') AS Tim,
                ISNULL(nmr_f, '') AS NmrF,
                ISNULL(nmr_r, '') AS NmrR,
                ISNULL(nmr_fc, '') AS NmrFc,
                ISNULL(nmr_c, '') AS NmrC,
                ISNULL(ncaisse, 1) AS Ncaisse
            FROM caisse
            WHERE (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat < DATEADD(day, 1, @to))
              AND (@dir IS NULL OR @dir = '' OR @dir = 'Tous'
                   OR (@dir = 'Entrée' AND ISNULL(mon, 0) > 0)
                   OR (@dir = 'Sortie' AND ISNULL(mon, 0) < 0))
              AND (@typ IS NULL OR @typ = '' OR @typ = 'Tous' OR typ = @typ)
              AND (@ncaisse IS NULL OR ISNULL(ncaisse, 1) = @ncaisse)
              AND (@search IS NULL OR @search = ''
                   OR nm LIKE '%' + @search + '%'
                   OR tex LIKE '%' + @search + '%'
                   OR typ LIKE '%' + @search + '%'
                   OR ref LIKE '%' + @search + '%')
            ORDER BY dat DESC, id DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<CashEntry>(sql, new
        {
            from = from?.Date,
            to = to?.Date,
            dir = directionFilter?.Trim(),
            typ = typeFilter?.Trim(),
            ncaisse = stationFilter is >= 1 ? stationFilter : null,
            search = search?.Trim()
        })).AsList();
    }

    public async Task<IReadOnlyList<StationCashSummary>> GetStationBalancesAsync(
        DateTime? from = null,
        DateTime? to = null)
    {
        const string sql = """
            SELECT
                CAST(ISNULL(ncaisse, 1) AS SMALLINT) AS Ncaisse,
                SUM(CASE WHEN ISNULL(mon, 0) > 0 THEN mon ELSE 0 END) AS TotalIn,
                SUM(CASE WHEN ISNULL(mon, 0) < 0 THEN -mon ELSE 0 END) AS TotalOut,
                SUM(ISNULL(mon, 0)) AS Balance,
                COUNT(1) AS TxCount
            FROM caisse
            WHERE (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat < DATEADD(day, 1, @to))
            GROUP BY ISNULL(ncaisse, 1)
            ORDER BY ISNULL(ncaisse, 1) ASC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<StationCashSummary>(sql, new { from = from?.Date, to = to?.Date })).AsList();
    }

    public async Task<IReadOnlyList<string>> GetTypesAsync()
    {
        var defaults = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Vente", "Achat", "Comptoir", "Camion", "Versement Client",
            "Versement Fournisseur", "Dépense", "Apport", "Retrait", "Divers"
        };

        await using var conn = SqlConnectionFactory.CreateConnection();
        var existing = await conn.QueryAsync<string>("SELECT DISTINCT typ FROM caisse WHERE typ IS NOT NULL AND typ <> '';");
        foreach (var t in existing) defaults.Add(t);
        return defaults.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task<int> AddEntryAsync(CashEntry entry, string operatorName)
    {
        entry.Nm = string.IsNullOrWhiteSpace(entry.Nm) ? operatorName : entry.Nm;
        entry.Tim = string.IsNullOrWhiteSpace(entry.Tim) ? DateTime.Now.ToString("HH:mm:ss") : entry.Tim;
        entry.Dat = entry.Dat == default ? DateTime.Today : entry.Dat;
        if (entry.Ncaisse < 1)
            entry.Ncaisse = HardwareSettings.CurrentTerminalNumber;

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var id = await conn.ExecuteScalarAsync<int>("""
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, ref_c, tim, nmr_f, nmr_r, nmr_fc, nmr_c, ncaisse)
                VALUES (@Nm, @Typ, @Mon, @Dat, @Tex, @Ref, @RefC, @Tim, @NmrF, @NmrR, @NmrFc, @NmrC, @Ncaisse);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """, entry, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAISSE', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Caisse P{entry.Ncaisse:D2} - {entry.Typ}: {entry.Mon:0.00} DA ({entry.Tex})", Ref = $"CAISSE-{id}", entry.Tim }, tx);

            await tx.CommitAsync();
            return id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteEntryAsync(int id, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var info = await conn.QueryFirstOrDefaultAsync<(string Typ, decimal Mon, short Ncaisse)>(
                "SELECT TOP 1 ISNULL(typ,'') AS Typ, ISNULL(mon,0) AS Mon, CAST(ISNULL(ncaisse,1) AS SMALLINT) AS Ncaisse FROM caisse WHERE id = @id;",
                new { id }, tx);

            await conn.ExecuteAsync("DELETE FROM caisse WHERE id = @id;", new { id }, tx);
            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAISSE', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression caisse P{info.Ncaisse:D2} ({info.Typ} {info.Mon:0.00})", Ref = $"CAISSE-{id}", Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
