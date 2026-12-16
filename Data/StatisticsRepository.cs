using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Read-only analytical queries across sales, POS, trucks, purchases, expenses, and credit ledgers.
/// </summary>
public sealed class StatisticsRepository
{
    public async Task<PeriodFinancialSummary> GetFinancialSummaryAsync(DateTime from, DateTime to)
    {
        var dFrom = from.Date;
        var dTo = to.Date.AddDays(1);
        var summary = new PeriodFinancialSummary();

        await using var conn = SqlConnectionFactory.CreateConnection();

        // 1. Sales documents (facture + cal)
        var salesRow = await conn.QueryFirstAsync<DocAggRow>("""
            SELECT
                ISNULL(SUM(CASE WHEN f.typ IN ('bon', 'Facture') THEN ISNULL(cal.ttc, ISNULL(f.mont, 0)) ELSE 0 END), 0) AS Mont,
                ISNULL(SUM(CASE WHEN f.typ IN ('bon', 'Facture') THEN ISNULL(f.profi, 0) ELSE 0 END), 0) AS Profi,
                ISNULL(SUM(CASE WHEN f.typ IN ('bon', 'Facture') THEN ISNULL(cal.rms, 0) ELSE 0 END), 0) AS Rms,
                ISNULL(SUM(CASE WHEN f.typ IN ('bon', 'Facture') THEN ISNULL(cal.tva, 0) ELSE 0 END), 0) AS Tva,
                ISNULL(SUM(CASE WHEN f.typ = 'Avoire' THEN ISNULL(cal.ttc, ISNULL(f.mont, 0)) ELSE 0 END), 0) AS Avoir
            FROM facture f
            LEFT JOIN cal ON cal.nmr_f = f.nmr_f
            WHERE f.date_f >= @dFrom AND f.date_f < @dTo;
            """, new { dFrom, dTo });

        summary.VenteFacture = salesRow.Mont;
        summary.RemiseVente = salesRow.Rms;
        summary.TvaVente = salesRow.Tva;
        summary.AvoirTotal = salesRow.Avoir;

        // 2. POS sales (bon + bon2 + bon3)
        var posRow = await conn.QueryFirstAsync<DocAggRow>("""
            SELECT ISNULL(SUM(mont), 0) AS Mont, ISNULL(SUM(profi), 0) AS Profi, ISNULL(SUM(rms), 0) AS Rms
            FROM (
                SELECT mont, profi, rms, date_f FROM bon
                UNION ALL
                SELECT mont, profi, rms, date_f FROM bon2
                UNION ALL
                SELECT mont, profi, rms, date_f FROM bon3
            ) b
            WHERE b.date_f >= @dFrom AND b.date_f < @dTo;
            """, new { dFrom, dTo });

        summary.VenteComptoir = posRow.Mont;
        summary.RemiseComptoir = posRow.Rms;

        // 3. Truck sales & route expenses (facturec + cal + camser)
        var truckRow = await conn.QueryFirstAsync<DocAggRow>("""
            SELECT
                ISNULL(SUM(ISNULL(fc.mon, 0)), 0) AS Mont,
                ISNULL(SUM(ISNULL(fc.profi, 0)), 0) AS Profi,
                ISNULL(SUM(ISNULL(cal.rms, 0)), 0) AS Rms
            FROM facturec fc
            LEFT JOIN cal ON cal.nmr_fc = fc.nmr_fc
            WHERE fc.Etat = N'Retourné'
              AND ISNULL(fc.date_fr, fc.date_fc) >= @dFrom
              AND ISNULL(fc.date_fr, fc.date_fc) < @dTo;
            """, new { dFrom, dTo });

        summary.VenteCamion = truckRow.Mont;
        summary.RemiseCamion = truckRow.Rms;

        var camserFrais = await conn.ExecuteScalarAsync<decimal>("""
            SELECT ISNULL(SUM(ISNULL(gaz,0)+ISNULL(pane,0)+ISNULL(piece,0)+ISNULL(REPAS,0)+ISNULL(DIVERS,0)+ISNULL(REMISE,0)), 0)
            FROM camser WHERE dat >= @dFrom AND dat < @dTo;
            """, new { dFrom, dTo });

        summary.TotalVente = Math.Round(summary.VenteFacture + summary.VenteComptoir + summary.VenteCamion - summary.AvoirTotal, 2);
        summary.Benefice = Math.Round(salesRow.Profi + posRow.Profi + truckRow.Profi, 2);

        // 4. Purchases (recu + cal)
        var buyRow = await conn.QueryFirstAsync<DocAggRow>("""
            SELECT
                ISNULL(SUM(ISNULL(cal.ttc, ISNULL(r.mont, 0))), 0) AS Mont,
                ISNULL(SUM(ISNULL(cal.tva, 0)), 0) AS Tva
            FROM recu r
            LEFT JOIN cal ON cal.nmr_r = r.nmr_r
            WHERE r.typ IN ('bon', 'Facture')
              AND r.date_r >= @dFrom AND r.date_r < @dTo;
            """, new { dFrom, dTo });

        summary.TotalAchat = buyRow.Mont;
        summary.TvaAchat = buyRow.Tva;

        // 5. Variable expenses, fixed charges & losses
        var varFrais = await conn.ExecuteScalarAsync<decimal>(
            "SELECT ISNULL(SUM(ISNULL(mon, 0)), 0) FROM frais WHERE dat >= @dFrom AND dat < @dTo;",
            new { dFrom, dTo });
        summary.FraisDepenses = Math.Round(varFrais + camserFrais, 2);

        summary.ChargesFixe = await conn.ExecuteScalarAsync<decimal>(
            "SELECT ISNULL(SUM(ISNULL(mon, 0)), 0) FROM recup;",
            new { dFrom, dTo });

        summary.PerteProcas = await conn.ExecuteScalarAsync<decimal>(
            "SELECT ISNULL(SUM(ISNULL(los, 0)), 0) FROM procas WHERE date_pc >= @dFrom AND date_pc < @dTo;",
            new { dFrom, dTo });

        // 6. Client credits in vs out for the period
        var credRow = await conn.QueryFirstAsync<(decimal InAmt, decimal OutAmt)>("""
            SELECT
                ISNULL(SUM(CASE WHEN ref = '' THEN ISNULL(ver, 0) ELSE 0 END), 0) AS InAmt,
                ISNULL(SUM(CASE WHEN ref <> '' THEN (ISNULL(mon, 0) + ISNULL(res, 0) - ISNULL(ver, 0)) ELSE 0 END), 0) AS OutAmt
            FROM credit
            WHERE dat >= @dFrom AND dat < @dTo;
            """, new { dFrom, dTo });

        summary.CreditsEntrants = credRow.InAmt;
        summary.CreditsSortants = Math.Max(0m, credRow.OutAmt);

        return summary;
    }

    public async Task<ProductStatSummary> GetProductStatsAsync(string idref)
    {
        const string sql = """
            SELECT
                ISNULL(p.idref, '') AS Idref,
                ISNULL(p.desi, '') AS Desi,
                ISNULL((SELECT SUM(ISNULL(qv, 0)) FROM commande WHERE idref = p.idref AND typ IN ('bon','Facture')), 0)
                  + ISNULL((SELECT SUM(ISNULL(qv, 0)) FROM comptoir WHERE idref = p.idref), 0) AS SoldQty,
                ISNULL((SELECT SUM(ISNULL(mont, 0)) FROM commande WHERE idref = p.idref AND typ IN ('bon','Facture')), 0)
                  + ISNULL((SELECT SUM(ISNULL(mont, 0)) FROM comptoir WHERE idref = p.idref), 0) AS SoldAmount,
                ISNULL((SELECT SUM(ISNULL(qe, 0)) FROM entre WHERE idref = p.idref AND typ IN ('bon','Facture')), 0) AS BoughtQty,
                ISNULL((SELECT SUM(ISNULL(mont, 0)) FROM entre WHERE idref = p.idref AND typ IN ('bon','Facture')), 0) AS BoughtAmount
            FROM product p
            WHERE p.idref = @idref AND p.idp > 0;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ProductStatSummary>(sql, new { idref })
            ?? new ProductStatSummary { Idref = idref };
    }

    public async Task<ProductStatSummary?> GetTopSoldProductAsync()
    {
        const string sql = """
            SELECT TOP 1
                idref AS Idref,
                MAX(nomp) AS Desi,
                ISNULL(SUM(ISNULL(qv, 0)), 0) AS SoldQty,
                ISNULL(SUM(ISNULL(mont, 0)), 0) AS SoldAmount
            FROM (
                SELECT idref, nomp, qv, mont FROM commande WHERE typ IN ('bon','Facture')
                UNION ALL
                SELECT idref, nomp, qv, mont FROM comptoir
            ) s
            GROUP BY idref
            ORDER BY SUM(ISNULL(qv, 0)) DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ProductStatSummary>(sql);
    }

    public async Task<ProductStatSummary?> GetTopBoughtProductAsync()
    {
        const string sql = """
            SELECT TOP 1
                idref AS Idref,
                MAX(nomp) AS Desi,
                ISNULL(SUM(ISNULL(qe, 0)), 0) AS BoughtQty,
                ISNULL(SUM(ISNULL(mont, 0)), 0) AS BoughtAmount
            FROM entre
            WHERE typ IN ('bon', 'Facture')
            GROUP BY idref
            ORDER BY SUM(ISNULL(qe, 0)) DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ProductStatSummary>(sql);
    }

    public async Task<IReadOnlyList<CreditOverviewRow>> GetTopClientsAsync(int top = 5)
    {
        var sql = $"""
            SELECT TOP {Math.Max(1, top)}
                c.nclient AS Code,
                ISNULL(c.raison, '') AS Raison,
                ISNULL(SUM(ISNULL(cr.mon, 0)), 0) AS Mon,
                ISNULL(SUM(ISNULL(cr.ver, 0)), 0) AS Ver,
                ISNULL(SUM(ISNULL(cr.res, 0)), 0) AS Res,
                ISNULL(SUM(ISNULL(cr.mon, 0) + ISNULL(cr.res, 0) - ISNULL(cr.ver, 0)), 0) AS Cred
            FROM client c
            LEFT JOIN credit cr ON cr.nclient = c.nclient
            GROUP BY c.nclient, c.raison
            ORDER BY ISNULL(SUM(ISNULL(cr.mon, 0)), 0) DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<CreditOverviewRow>(sql)).AsList();
    }

    public async Task<IReadOnlyList<CreditOverviewRow>> GetCreditOverviewAsync(string entityKind, string? search = null)
    {
        var sql = entityKind switch
        {
            "Fournisseurs" => """
                SELECT
                    f.nfour AS Code,
                    ISNULL(f.raison, '') AS Raison,
                    ISNULL(SUM(ISNULL(cr.mon, 0)), 0) AS Mon,
                    ISNULL(SUM(ISNULL(cr.ver, 0)), 0) AS Ver,
                    ISNULL(SUM(ISNULL(cr.res, 0)), 0) AS Res,
                    ISNULL(SUM(ISNULL(cr.mon, 0) + ISNULL(cr.res, 0) - ISNULL(cr.ver, 0)), 0) AS Cred
                FROM fournisseur f
                LEFT JOIN fcredit cr ON cr.nfour = f.nfour
                WHERE (@search IS NULL OR @search = '' OR f.raison LIKE '%' + @search + '%' OR f.nfour LIKE '%' + @search + '%')
                GROUP BY f.nfour, f.raison
                ORDER BY Cred DESC, f.raison ASC;
                """,
            "Camions" => """
                SELECT
                    c.idca AS Code,
                    ISNULL(c.driver, c.matricule) AS Raison,
                    ISNULL(SUM(ISNULL(cr.mon, 0)), 0) AS Mon,
                    ISNULL(SUM(ISNULL(cr.ver, 0)), 0) AS Ver,
                    ISNULL(SUM(ISNULL(cr.res, 0)), 0) AS Res,
                    ISNULL(SUM(ISNULL(cr.mon, 0) + ISNULL(cr.res, 0) - ISNULL(cr.ver, 0)), 0) AS Cred
                FROM camion c
                LEFT JOIN ccredit cr ON cr.idca = c.idca
                WHERE (@search IS NULL OR @search = '' OR c.driver LIKE '%' + @search + '%' OR c.matricule LIKE '%' + @search + '%' OR c.idca LIKE '%' + @search + '%')
                GROUP BY c.idca, c.driver, c.matricule
                ORDER BY Cred DESC, Raison ASC;
                """,
            _ => """
                SELECT
                    c.nclient AS Code,
                    ISNULL(c.raison, '') AS Raison,
                    ISNULL(SUM(ISNULL(cr.mon, 0)), 0) AS Mon,
                    ISNULL(SUM(ISNULL(cr.ver, 0)), 0) AS Ver,
                    ISNULL(SUM(ISNULL(cr.res, 0)), 0) AS Res,
                    ISNULL(SUM(ISNULL(cr.mon, 0) + ISNULL(cr.res, 0) - ISNULL(cr.ver, 0)), 0) AS Cred
                FROM client c
                LEFT JOIN credit cr ON cr.nclient = c.nclient
                WHERE (@search IS NULL OR @search = '' OR c.raison LIKE '%' + @search + '%' OR c.nclient LIKE '%' + @search + '%')
                GROUP BY c.nclient, c.raison
                ORDER BY Cred DESC, c.raison ASC;
                """
        };

        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<CreditOverviewRow>(sql, new { search = search?.Trim() })).AsList();
    }

    public async Task<IReadOnlyList<SaleLine>> GetSoldLinesAsync(DateTime? from = null, DateTime? to = null)
    {
        const string sql = """
            SELECT
                idc AS Idc, ISNULL(nmr_f,'') AS NmrF, ISNULL(nbr,0) AS Nbr,
                ISNULL(idref,'') AS Idref, ISNULL(nomp,'') AS Nomp,
                ISNULL(pv,0) AS Pv, ISNULL(qv,0) AS Qv, ISNULL(uv,0) AS Uv,
                ISNULL(mt,0) AS Mt, ISNULL(mont,0) AS Mont, ISNULL(profi,0) AS Profi,
                ISNULL(lar,0) AS Lar, ISNULL(lan,0) AS Lan, ISNULL(uni,0) AS Uni,
                ISNULL(unim,'Pcs') AS Unim, ISNULL(typ,'bon') AS Typ, ISNULL(dat, GETDATE()) AS Dat
            FROM commande
            WHERE typ IN ('bon', 'Facture')
              AND (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat < DATEADD(day, 1, @to))
            ORDER BY dat DESC, idc DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<SaleLine>(sql, new { from = from?.Date, to = to?.Date })).AsList();
    }

    private sealed class DocAggRow
    {
        public decimal Mont { get; set; }
        public decimal Profi { get; set; }
        public decimal Rms { get; set; }
        public decimal Tva { get; set; }
        public decimal Avoir { get; set; }
    }
}
