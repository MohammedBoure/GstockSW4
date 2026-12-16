using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Repository for damaged ("Casse") and promotional ("Promo") stock entries ([procas]).
/// </summary>
public sealed class PromoCasseRepository
{
    public async Task<IReadOnlyList<PromoCasseEntry>> GetAllAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? typFilter = null)
    {
        const string sql = """
            SELECT
                idpc AS Idpc,
                ISNULL(typ, 'Casse') AS Typ,
                ISNULL(idref, '') AS Idref,
                ISNULL(nomp, '') AS Nomp,
                ISNULL(date_pc, GETDATE()) AS DatePc,
                ISNULL(ppc, 0) AS Ppc,
                ISNULL(qpc, 0) AS Qpc,
                ISNULL(upc, 0) AS Upc,
                ISNULL(mtpc, 0) AS Mtpc,
                ISNULL(mont, 0) AS Mont,
                ISNULL(los, 0) AS Los,
                ISNULL(nom, '') AS Nom,
                ISNULL(tim, '') AS Tim
            FROM procas
            WHERE (@from IS NULL OR date_pc >= @from)
              AND (@to IS NULL OR date_pc < DATEADD(day, 1, @to))
              AND (@typ IS NULL OR @typ = '' OR @typ = 'Tous' OR typ = @typ)
            ORDER BY date_pc DESC, idpc DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PromoCasseEntry>(sql, new
        {
            from = from?.Date,
            to = to?.Date,
            typ = typFilter?.Trim()
        });
        return rows.AsList();
    }

    public async Task<int> AddAsync(PromoCasseEntry entry, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, entry.Idref);
            var qu = snap?.Qu ?? (short)1;
            var pa = entry.Pa > 0m ? entry.Pa : (snap?.Pa ?? 0m);
            var effQty = StockHelper.EffectiveQty(entry.Qpc, entry.Upc, qu);

            entry.Mont = Math.Round(entry.Ppc * effQty, 2);
            entry.Los = Math.Round(Math.Max(0m, (pa - entry.Ppc) * effQty), 2);
            entry.Mtpc = (double)entry.Mont;
            entry.DatePc = entry.DatePc == default ? DateTime.Today : entry.DatePc;
            entry.Nom = operatorName;
            entry.Tim = string.IsNullOrWhiteSpace(entry.Tim) ? DateTime.Now.ToString("HH:mm:ss") : entry.Tim;

            const string insertSql = """
                INSERT INTO procas (typ, nomp, date_pc, ppc, qpc, upc, mtpc, mont, los, idref, nom, tim)
                VALUES (@Typ, @Nomp, @DatePc, @Ppc, @Qpc, @Upc, @Mtpc, @Mont, @Los, @Idref, @Nom, @Tim);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            var idpc = await conn.ExecuteScalarAsync<int>(insertSql, entry, tx);
            entry.Idpc = idpc;

            await StockHelper.AdjustStockAsync(conn, tx, entry.Idref, -entry.Qpc, -entry.Upc);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'PROCAS', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"{entry.Typ}: {entry.Nomp} (Qté={entry.Qpc})", Ref = entry.Idref, entry.Tim }, tx);

            await tx.CommitAsync();
            return idpc;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(int idpc, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var item = await conn.QueryFirstOrDefaultAsync<PromoCasseEntry>(
                "SELECT idpc AS Idpc, ISNULL(idref,'') AS Idref, ISNULL(nomp,'') AS Nomp, ISNULL(qpc,0) AS Qpc, ISNULL(upc,0) AS Upc, ISNULL(typ,'Casse') AS Typ FROM procas WHERE idpc = @idpc;",
                new { idpc }, tx);

            if (item != null)
            {
                await StockHelper.AdjustStockAsync(conn, tx, item.Idref, item.Qpc, item.Upc);
                await conn.ExecuteAsync("DELETE FROM procas WHERE idpc = @idpc;", new { idpc }, tx);
                await conn.ExecuteAsync(
                    "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'PROCAS', @Ref, '', GETDATE(), @Tim);",
                    new { User = operatorName, Op = $"Annulation {item.Typ}: {item.Nomp}", Ref = item.Idref, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);
            }

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
