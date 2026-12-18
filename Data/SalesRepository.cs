using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Full transactional repository for sales documents ([facture], [cal], [commande], [credit], [caisse]).
/// </summary>
public sealed class SalesRepository
{
    public async Task<IReadOnlyList<SaleDocument>> GetDocumentsAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        string? typFilter = null)
    {
        const string sql = """
            SELECT
                f.nmr_f AS NmrF,
                ISNULL(f.idf, 0) AS Idf,
                ISNULL(f.ref, '') AS Ref,
                ISNULL(f.date_f, GETDATE()) AS DateF,
                ISNULL(f.tim, '') AS Tim,
                ISNULL(f.nclient, '0001') AS Nclient,
                ISNULL(c.raison, '') AS Raison,
                ISNULL(f.typ, 'bon') AS Typ,
                ISNULL(f.typ2, 'Détail') AS Typ2,
                ISNULL(f.Etat, 'Payé') AS Etat,
                ISNULL(f.paie, 'Espèce') AS Paie,
                ISNULL(f.liv, '') AS Liv,
                ISNULL(f.tex, '') AS Tex,
                ISNULL(f.mont, 0) AS Mont,
                ISNULL(f.profi, 0) AS Profi,
                ISNULL(cal.tvan, 0) AS Tvan,
                ISNULL(cal.tva, 0) AS Tva,
                ISNULL(cal.Remise, 0) AS Remise,
                ISNULL(cal.rms, 0) AS Rms,
                ISNULL(cal.tmbn, 0) AS Tmbn,
                ISNULL(cal.tmbr, 0) AS Tmbr,
                ISNULL(cal.ttc, ISNULL(f.mont, 0)) AS Ttc,
                ISNULL(f.vers, 0) AS Vers,
                ISNULL(f.rest, 0) AS Rest,
                ISNULL(f.nom, '') AS Nom,
                ISNULL(f.nom_e, '') AS NomE,
                f.date_e AS DateE,
                ISNULL(f.tim_e, '') AS TimE,
                ISNULL(f.nbr, 0) AS Nbr
            FROM facture f
            LEFT JOIN cal ON cal.nmr_f = f.nmr_f
            LEFT JOIN client c ON c.nclient = f.nclient
            WHERE (@from IS NULL OR f.date_f >= @from)
              AND (@to IS NULL OR f.date_f < DATEADD(day, 1, @to))
              AND (@typ IS NULL OR @typ = '' OR f.typ = @typ)
              AND (@search IS NULL OR @search = ''
                   OR f.ref LIKE '%' + @search + '%'
                   OR f.nmr_f LIKE '%' + @search + '%'
                   OR ISNULL(c.raison, '') LIKE '%' + @search + '%')
            ORDER BY f.date_f DESC, f.coun_f DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<SaleDocument>(sql, new
        {
            from = from?.Date,
            to = to?.Date,
            typ = typFilter?.Trim(),
            search = search?.Trim()
        });
        return rows.AsList();
    }

    public async Task<SaleDocument?> GetDocumentByNumberAsync(string nmrF)
    {
        const string sql = """
            SELECT TOP 1
                f.nmr_f AS NmrF,
                ISNULL(f.idf, 0) AS Idf,
                ISNULL(f.ref, '') AS Ref,
                ISNULL(f.date_f, GETDATE()) AS DateF,
                ISNULL(f.tim, '') AS Tim,
                ISNULL(f.nclient, '0001') AS Nclient,
                ISNULL(c.raison, '') AS Raison,
                ISNULL(f.typ, 'bon') AS Typ,
                ISNULL(f.typ2, 'Détail') AS Typ2,
                ISNULL(f.Etat, 'Payé') AS Etat,
                ISNULL(f.paie, 'Espèce') AS Paie,
                ISNULL(f.liv, '') AS Liv,
                ISNULL(f.tex, '') AS Tex,
                ISNULL(f.mont, 0) AS Mont,
                ISNULL(f.profi, 0) AS Profi,
                ISNULL(cal.tvan, 0) AS Tvan,
                ISNULL(cal.tva, 0) AS Tva,
                ISNULL(cal.Remise, 0) AS Remise,
                ISNULL(cal.rms, 0) AS Rms,
                ISNULL(cal.tmbn, 0) AS Tmbn,
                ISNULL(cal.tmbr, 0) AS Tmbr,
                ISNULL(cal.ttc, ISNULL(f.mont, 0)) AS Ttc,
                ISNULL(f.vers, 0) AS Vers,
                ISNULL(f.rest, 0) AS Rest,
                ISNULL(f.nom, '') AS Nom,
                ISNULL(f.nom_e, '') AS NomE,
                f.date_e AS DateE,
                ISNULL(f.tim_e, '') AS TimE,
                ISNULL(f.nbr, 0) AS Nbr
            FROM facture f
            LEFT JOIN cal ON cal.nmr_f = f.nmr_f
            LEFT JOIN client c ON c.nclient = f.nclient
            WHERE f.nmr_f = @nmrF;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<SaleDocument>(sql, new { nmrF });
    }

    public async Task<IReadOnlyList<SaleLine>> GetLinesAsync(string nmrF)
    {
        const string sql = """
            SELECT
                idc AS Idc,
                ISNULL(nmr_f, '') AS NmrF,
                ISNULL(nbr, 0) AS Nbr,
                ISNULL(idref, '') AS Idref,
                ISNULL(nomp, '') AS Nomp,
                ISNULL(pv, 0) AS Pv,
                ISNULL(qv, 0) AS Qv,
                ISNULL(uv, 0) AS Uv,
                ISNULL(mt, 0) AS Mt,
                ISNULL(mont, 0) AS Mont,
                ISNULL(profi, 0) AS Profi,
                ISNULL(rmsc, 0) AS Rmsc,
                ISNULL(pv1, 0) AS Pv1,
                ISNULL(pv2, 0) AS Pv2,
                ISNULL(lar, 0) AS Lar,
                ISNULL(lan, 0) AS Lan,
                ISNULL(uni, 0) AS Uni,
                ISNULL(unim, 'Pcs') AS Unim,
                ISNULL(typ, 'bon') AS Typ,
                ISNULL(dat, GETDATE()) AS Dat
            FROM commande
            WHERE nmr_f = @nmrF
            ORDER BY nbr ASC, idc ASC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<SaleLine>(sql, new { nmrF });
        return rows.AsList();
    }

    public async Task<SaleDocument> CreateAsync(SaleDocument doc, IReadOnlyList<SaleLine> lines, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var (seq, @ref, nmr) = await DocumentNumberService.NextSaleNumberAsync(conn, tx, doc.Typ);
            doc.Idf = seq;
            doc.Ref = string.IsNullOrWhiteSpace(doc.Ref) ? @ref : doc.Ref;
            doc.NmrF = nmr;
            doc.Tim = string.IsNullOrWhiteSpace(doc.Tim) ? DateTime.Now.ToString("HH:mm:ss") : doc.Tim;
            doc.Nom = operatorName;
            doc.Nbr = lines.Count;

            await InsertLinesAndRecalculateTotalsAsync(conn, tx, doc, lines, applyStock: true, operatorName);

            await conn.ExecuteAsync("""
                INSERT INTO facture (
                    nmr_f, idf, date_f, date_t, mont, profi, vers, rest, Etat,
                    nclient, typ, ref, bde, stat, tex, typ2, nom, tim, paie, ye, liv, nbr
                )
                VALUES (
                    @NmrF, @Idf, @DateF, @DateF, @Mont, @Profi, @Vers, @Rest, @Etat,
                    @Nclient, @Typ, @Ref, 0, @Etat, @Tex, @Typ2, @Nom, @Tim, @Paie, 0, @Liv, @Nbr
                );
                """, doc, tx);

            await conn.ExecuteAsync("""
                INSERT INTO cal (tva, ttc, charttc, nmr_f, tvan, Remise, rms, dat, tmbn, tmbr)
                VALUES (@Tva, @Ttc, '', @NmrF, @Tvan, @Remise, @Rms, @DateF, @Tmbn, @Tmbr);
                """, doc, tx);

            await InsertFinancialLedgersAsync(conn, tx, doc, operatorName);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'VENTE', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Création {doc.Typ} N° {doc.Ref}", Ref = doc.NmrF, Client = doc.Nclient, Tim = doc.Tim }, tx);

            await tx.CommitAsync();
            return doc;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(SaleDocument doc, IReadOnlyList<SaleLine> newLines, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var oldTyp = await conn.ExecuteScalarAsync<string?>(
                "SELECT TOP 1 ISNULL(typ, 'bon') FROM facture WHERE nmr_f = @NmrF;",
                new { doc.NmrF }, tx) ?? doc.Typ;

            var oldLines = (await conn.QueryAsync<SaleLine>(
                "SELECT idc AS Idc, idref AS Idref, ISNULL(qv,0) AS Qv, ISNULL(uv,0) AS Uv FROM commande WHERE nmr_f = @NmrF;",
                new { doc.NmrF }, tx)).AsList();

            await ReverseStockForLinesAsync(conn, tx, oldTyp, oldLines);

            await conn.ExecuteAsync("DELETE FROM commande WHERE nmr_f = @NmrF;", new { doc.NmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM credit WHERE ref = @NmrF;", new { doc.NmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_f = @NmrF;", new { doc.NmrF }, tx);

            doc.NomE = operatorName;
            doc.DateE = DateTime.Today;
            doc.TimE = DateTime.Now.ToString("HH:mm:ss");
            doc.Nbr = newLines.Count;

            await InsertLinesAndRecalculateTotalsAsync(conn, tx, doc, newLines, applyStock: true, operatorName);

            await conn.ExecuteAsync("""
                UPDATE facture
                SET date_f = @DateF,
                    mont = @Mont,
                    profi = @Profi,
                    vers = @Vers,
                    rest = @Rest,
                    Etat = @Etat,
                    nclient = @Nclient,
                    typ = @Typ,
                    typ2 = @Typ2,
                    tex = @Tex,
                    paie = @Paie,
                    liv = @Liv,
                    stat = @Etat,
                    nbr = @Nbr,
                    nom_e = @NomE,
                    date_e = @DateE,
                    tim_e = @TimE
                WHERE nmr_f = @NmrF;
                """, doc, tx);

            var calRows = await conn.ExecuteAsync("""
                UPDATE cal
                SET tva = @Tva, ttc = @Ttc, tvan = @Tvan, Remise = @Remise, rms = @Rms, dat = @DateF, tmbn = @Tmbn, tmbr = @Tmbr
                WHERE nmr_f = @NmrF;
                """, doc, tx);
            if (calRows == 0)
            {
                await conn.ExecuteAsync("""
                    INSERT INTO cal (tva, ttc, charttc, nmr_f, tvan, Remise, rms, dat, tmbn, tmbr)
                    VALUES (@Tva, @Ttc, '', @NmrF, @Tvan, @Remise, @Rms, @DateF, @Tmbn, @Tmbr);
                    """, doc, tx);
            }

            await InsertFinancialLedgersAsync(conn, tx, doc, operatorName);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'VENTE', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Modification {doc.Typ} N° {doc.Ref}", Ref = doc.NmrF, Client = doc.Nclient, Tim = doc.TimE }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(string nmrF, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var header = await conn.QueryFirstOrDefaultAsync<(string Typ, string Ref, string Nclient)>(
                "SELECT TOP 1 ISNULL(typ, 'bon') AS Typ, ISNULL(ref, '') AS Ref, ISNULL(nclient, '') AS Nclient FROM facture WHERE nmr_f = @nmrF;",
                new { nmrF }, tx);

            var oldLines = (await conn.QueryAsync<SaleLine>(
                "SELECT idc AS Idc, idref AS Idref, ISNULL(qv,0) AS Qv, ISNULL(uv,0) AS Uv FROM commande WHERE nmr_f = @nmrF;",
                new { nmrF }, tx)).AsList();

            if (!string.IsNullOrEmpty(header.Typ))
            {
                await ReverseStockForLinesAsync(conn, tx, header.Typ, oldLines);
            }

            await conn.ExecuteAsync("DELETE FROM commande WHERE nmr_f = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM cal WHERE nmr_f = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM credit WHERE ref = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_f = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM facture WHERE nmr_f = @nmrF;", new { nmrF }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'VENTE', @Ref, @Client, GETDATE(), @Tim);",
                new
                {
                    User = operatorName,
                    Op = $"Suppression document {header.Typ} N° {header.Ref}",
                    Ref = nmrF,
                    Client = header.Nclient,
                    Tim = DateTime.Now.ToString("HH:mm:ss")
                }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task InsertLinesAndRecalculateTotalsAsync(
        Microsoft.Data.SqlClient.SqlConnection conn,
        System.Data.Common.DbTransaction tx,
        SaleDocument doc,
        IReadOnlyList<SaleLine> lines,
        bool applyStock,
        string operatorName)
    {
        decimal totalHt = 0m;
        decimal totalProfit = 0m;
        short index = 1;
        var sign = StockDirectionForSaleType(doc.Typ);

        foreach (var line in lines)
        {
            line.NmrF = doc.NmrF;
            line.Nbr = index++;
            line.Typ = doc.Typ;
            line.Dat = doc.DateF;

            var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, line.Idref);
            var qu = snap?.Qu ?? (short)1;
            var pa = line.Pa > 0 ? line.Pa : (snap?.Pa ?? 0m);
            var effQty = StockHelper.EffectiveQty(line.Qv, line.Uv, qu);
            var amount = StockHelper.ComputeLineAmount(line.Pv, line.Qv, line.Uv, qu, line.Rmsc);
            var profit = doc.Typ.Equals("Avoire", StringComparison.OrdinalIgnoreCase)
                ? 0m
                : Math.Round((line.Pv - pa) * effQty - (amount == 0 ? 0 : line.Pv * effQty * (decimal)(line.Rmsc / 100.0)), 2);

            line.Mont = amount;
            line.Profi = profit;
            totalHt += amount;
            totalProfit += profit;

            await conn.ExecuteAsync("""
                INSERT INTO commande (
                    nomp, pv, qv, uv, mt, mont, profi, nmr_f, nbr, idref, typ, dat,
                    rmsc, pv1, pv2, lar, lan, uni, nom, tim, unim
                )
                VALUES (
                    @Nomp, @Pv, @Qv, @Uv, @Mt, @Mont, @Profi, @NmrF, @Nbr, @Idref, @Typ, @Dat,
                    @Rmsc, @Pv1, @Pv2, @Lar, @Lan, @Uni, @Nom, @Tim, @Unim
                );
                """, new
            {
                line.Nomp,
                line.Pv,
                line.Qv,
                line.Uv,
                Mt = (double)amount,
                line.Mont,
                line.Profi,
                line.NmrF,
                line.Nbr,
                line.Idref,
                line.Typ,
                line.Dat,
                line.Rmsc,
                line.Pv1,
                line.Pv2,
                line.Lar,
                line.Lan,
                line.Uni,
                Nom = operatorName,
                Tim = doc.Tim,
                line.Unim
            }, tx);

            if (applyStock && sign != 0)
            {
                await StockHelper.AdjustStockAsync(conn, tx, line.Idref, sign * line.Qv, sign * line.Uv);
            }
        }

        doc.Mont = Math.Round(totalHt, 2);
        doc.Profi = Math.Round(totalProfit, 2);

        if (doc.Remise > 0 && doc.Rms <= 0)
            doc.Rms = Math.Round(doc.Mont * (decimal)(doc.Remise / 100.0), 2);
        var netAfterRemise = Math.Max(0m, doc.Mont - doc.Rms);

        if (doc.Tvan > 0 && doc.Tva <= 0)
            doc.Tva = Math.Round(netAfterRemise * (decimal)(doc.Tvan / 100.0), 2);

        if (doc.Tmbn > 0 && doc.Tmbr <= 0)
            doc.Tmbr = Math.Round((netAfterRemise + doc.Tva) * (decimal)(doc.Tmbn / 100.0), 2);

        doc.Ttc = Math.Round(netAfterRemise + doc.Tva + doc.Tmbr, 2);
        doc.Rest = Math.Round(doc.Ttc - doc.Vers, 2);
        doc.Etat = doc.Typ.Equals("Proforma", StringComparison.OrdinalIgnoreCase)
            ? "Proforma"
            : doc.Rest <= 0m ? "Payé" : doc.Vers > 0m ? "Avance" : "Crédit";
    }

    private static async Task ReverseStockForLinesAsync(
        Microsoft.Data.SqlClient.SqlConnection conn,
        System.Data.Common.DbTransaction tx,
        string typ,
        IReadOnlyList<SaleLine> lines)
    {
        var sign = StockDirectionForSaleType(typ);
        if (sign == 0) return;

        foreach (var line in lines)
        {
            await StockHelper.AdjustStockAsync(conn, tx, line.Idref, -sign * line.Qv, -sign * line.Uv);
        }
    }

    private static int StockDirectionForSaleType(string? typ) =>
        (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "proforma" => 0,
            "avoire" => 1,
            _ => -1
        };

    private static async Task InsertFinancialLedgersAsync(
        Microsoft.Data.SqlClient.SqlConnection conn,
        System.Data.Common.DbTransaction tx,
        SaleDocument doc,
        string operatorName)
    {
        if (doc.Typ.Equals("Proforma", StringComparison.OrdinalIgnoreCase))
            return;

        if (doc.Typ.Equals("Avoire", StringComparison.OrdinalIgnoreCase))
        {
            await conn.ExecuteAsync("""
                INSERT INTO credit (mon, res, ver, dat, nclient, ref, ref_c, ref_c2, ref_c3, typ, tex, tim, paie)
                VALUES (0, 0, @Ver, @Dat, @Nclient, @Ref, @RefDoc, '', '', 'Avoire', @Tex, @Tim, @Paie);
                """, new
            {
                Ver = doc.Ttc,
                Dat = doc.DateF,
                doc.Nclient,
                Ref = doc.NmrF,
                RefDoc = doc.Ref,
                Tex = $"Avoir {doc.Ref} ({operatorName})",
                doc.Tim,
                doc.Paie
            }, tx);
            return;
        }

        await conn.ExecuteAsync("""
            INSERT INTO credit (mon, res, ver, dat, nclient, ref, ref_c, ref_c2, ref_c3, typ, tex, tim, paie)
            VALUES (@Mon, 0, @Ver, @Dat, @Nclient, @Ref, @RefDoc, '', '', @Typ, @Tex, @Tim, @Paie);
            """, new
        {
            Mon = doc.Ttc,
            Ver = doc.Vers,
            Dat = doc.DateF,
            doc.Nclient,
            Ref = doc.NmrF,
            RefDoc = doc.Ref,
            doc.Typ,
            Tex = $"{doc.Typ} {doc.Ref} ({operatorName})",
            doc.Tim,
            doc.Paie
        }, tx);

        if (doc.Vers > 0m)
        {
            await conn.ExecuteAsync("""
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, nmr_f, nmr_r, nmr_fc, nmr_c, ncaisse)
                VALUES (@Nm, 'Vente', @Mon, @Dat, @Tex, @Client, @Tim, @NmrF, '', '', '', @Ncaisse);
                """, new
            {
                Nm = doc.Raison,
                Mon = doc.Vers,
                Dat = doc.DateF,
                Tex = $"Règlement {doc.Typ} {doc.Ref}",
                Client = doc.Nclient,
                doc.Tim,
                doc.NmrF,
                Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber
            }, tx);
        }
    }
}
