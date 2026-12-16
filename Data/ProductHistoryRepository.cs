using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Read-only queries for product purchase price history ([prodhis]/[recu]/[fournisseur])
/// and product creation/modification audit trail ([hisprod]).
/// </summary>
public sealed class ProductHistoryRepository
{
    public async Task<IReadOnlyList<ProductPriceHistoryItem>> GetPriceHistoryAsync(
        string idref,
        DateTime? from = null,
        DateTime? to = null)
    {
        const string sql = """
            SELECT
                ISNULL(p.nmr_r, '') AS NmrR,
                ISNULL(f.raison, CASE WHEN p.nmr_r = 'MODIF' THEN 'Modification manuelle' ELSE '' END) AS Raison,
                ISNULL(r.date_r, p.dat) AS DateR,
                ISNULL(p.tim, '') AS Tim,
                ISNULL(p.qtr, 0) AS Qtr,
                ISNULL(p.oldp, 0) AS Oldp,
                ISNULL(p.qtt, 0) AS Qtt,
                ISNULL(p.newp, 0) AS Newp,
                ISNULL(p.idref, '') AS Idref
            FROM prodhis p
            LEFT JOIN recu r ON r.nmr_r = p.nmr_r
            LEFT JOIN fournisseur f ON f.nfour = r.nfour
            WHERE p.idref = @idref
              AND (@from IS NULL OR ISNULL(r.date_r, p.dat) >= @from)
              AND (@to IS NULL OR ISNULL(r.date_r, p.dat) < DATEADD(day, 1, @to))
            ORDER BY p.dat DESC, p.ID DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<ProductPriceHistoryItem>(sql, new
        {
            idref = idref.Trim(),
            from = from?.Date,
            to = to?.Date
        });
        return rows.AsList();
    }

    public async Task<IReadOnlyList<ProductAuditHistoryItem>> GetAuditHistoryAsync(string idref)
    {
        const string sql = """
            SELECT
                ISNULL(idref, '') AS Idref,
                ISNULL(nomin, '') AS Nomin,
                dayin AS Dayin,
                ISNULL(timin, '') AS Timin,
                ISNULL(nom_e, '') AS NomE,
                day_e AS DayE,
                ISNULL(tim_e, '') AS TimE
            FROM hisprod
            WHERE idref = @idref
            ORDER BY ID DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<ProductAuditHistoryItem>(sql, new { idref = idref.Trim() });
        return rows.AsList();
    }
}
