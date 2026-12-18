using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Full transactional repository for purchase receipts ([recu], [cal], [entre], [prodhis], [fcredit], [caisse]).
/// </summary>
public sealed class PurchaseRepository
{
    public async Task<IReadOnlyList<PurchaseDocument>> GetDocumentsAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        string? typFilter = null)
    {
        const string sql = """
            SELECT
                r.nmr_r AS NmrR,
                ISNULL(r.idr, 0) AS Idr,
                ISNULL(r.ref, '') AS Ref,
                ISNULL(r.date_r, GETDATE()) AS DateR,
                ISNULL(r.tim, '') AS Tim,
                ISNULL(r.nfour, '0001') AS Nfour,
                ISNULL(f.raison, '') AS Raison,
                ISNULL(r.typ, 'bon') AS Typ,
                ISNULL(r.typ2, '') AS Typ2,
                ISNULL(r.Etat, 'Payé') AS Etat,
                ISNULL(r.paie, 'Espèce') AS Paie,
                ISNULL(r.liv, '') AS Liv,
                ISNULL(r.tex, '') AS Tex,
                ISNULL(r.mont, 0) AS Mont,
                ISNULL(cal.tvan, 0) AS Tvan,
                ISNULL(cal.tva, 0) AS Tva,
                ISNULL(cal.Remise, 0) AS Remise,
                ISNULL(cal.rms, 0) AS Rms,
                ISNULL(cal.tmbn, 0) AS Tmbn,
                ISNULL(cal.tmbr, 0) AS Tmbr,
                ISNULL(cal.ttc, ISNULL(r.mont, 0)) AS Ttc,
                ISNULL(r.vers, 0) AS Vers,
                ISNULL(r.rest, 0) AS Rest,
                ISNULL(r.nom, '') AS Nom,
                ISNULL(r.nom_e, '') AS NomE,
                r.date_e AS DateE,
                ISNULL(r.tim_e, '') AS TimE,
                ISNULL(r.nbr, 0) AS Nbr
            FROM recu r
            LEFT JOIN cal ON cal.nmr_r = r.nmr_r
            LEFT JOIN fournisseur f ON f.nfour = r.nfour
            WHERE (@from IS NULL OR r.date_r >= @from)
              AND (@to IS NULL OR r.date_r < DATEADD(day, 1, @to))
              AND (@typ IS NULL OR @typ = '' OR r.typ = @typ)
              AND (@search IS NULL OR @search = ''
                   OR r.ref LIKE '%' + @search + '%'
                   OR r.nmr_r LIKE '%' + @search + '%'
                   OR ISNULL(f.raison, '') LIKE '%' + @search + '%')
            ORDER BY r.date_r DESC, r.count_r DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PurchaseDocument>(sql, new
        {
            from = from?.Date,
            to = to?.Date,
            typ = typFilter?.Trim(),
            search = search?.Trim()
        });
        return rows.AsList();
    }

    public async Task<PurchaseDocument?> GetDocumentByNumberAsync(string nmrR)
    {
        const string sql = """
            SELECT TOP 1
                r.nmr_r AS NmrR,
                ISNULL(r.idr, 0) AS Idr,
                ISNULL(r.ref, '') AS Ref,
                ISNULL(r.date_r, GETDATE()) AS DateR,
                ISNULL(r.tim, '') AS Tim,
                ISNULL(r.nfour, '0001') AS Nfour,
                ISNULL(f.raison, '') AS Raison,
                ISNULL(r.typ, 'bon') AS Typ,
                ISNULL(r.typ2, '') AS Typ2,
                ISNULL(r.Etat, 'Payé') AS Etat,
                ISNULL(r.paie, 'Espèce') AS Paie,
                ISNULL(r.liv, '') AS Liv,
                ISNULL(r.tex, '') AS Tex,
                ISNULL(r.mont, 0) AS Mont,
                ISNULL(cal.tvan, 0) AS Tvan,
                ISNULL(cal.tva, 0) AS Tva,
                ISNULL(cal.Remise, 0) AS Remise,
                ISNULL(cal.rms, 0) AS Rms,
                ISNULL(cal.tmbn, 0) AS Tmbn,
                ISNULL(cal.tmbr, 0) AS Tmbr,
                ISNULL(cal.ttc, ISNULL(r.mont, 0)) AS Ttc,
                ISNULL(r.vers, 0) AS Vers,
                ISNULL(r.rest, 0) AS Rest,
                ISNULL(r.nom, '') AS Nom,
                ISNULL(r.nom_e, '') AS NomE,
                r.date_e AS DateE,
                ISNULL(r.tim_e, '') AS TimE,
                ISNULL(r.nbr, 0) AS Nbr
            FROM recu r
            LEFT JOIN cal ON cal.nmr_r = r.nmr_r
            LEFT JOIN fournisseur f ON f.nfour = r.nfour
            WHERE r.nmr_r = @nmrR;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<PurchaseDocument>(sql, new { nmrR });
    }

    public async Task<IReadOnlyList<PurchaseLine>> GetLinesAsync(string nmrR)
    {
        const string sql = """
            SELECT
                ide AS Ide,
                ISNULL(nmr_r, '') AS NmrR,
                ISNULL(nbr, 0) AS Nbr,
                ISNULL(idref, '') AS Idref,
                ISNULL(nomp, '') AS Nomp,
                ISNULL(pe, 0) AS Pe,
                ISNULL(qe, 0) AS Qe,
                ISNULL(ue, 0) AS Ue,
                ISNULL(mt, 0) AS Mt,
                ISNULL(mont, 0) AS Mont,
                ISNULL(rms, 0) AS Rms,
                ISNULL(pv1, 0) AS Pv1,
                ISNULL(pv2, 0) AS Pv2,
                ISNULL(lar, 0) AS Lar,
                ISNULL(lan, 0) AS Lan,
                ISNULL(uni, 0) AS Uni,
                ISNULL(typ, 'bon') AS Typ,
                ISNULL(dat, GETDATE()) AS Dat
            FROM entre
            WHERE nmr_r = @nmrR
            ORDER BY nbr ASC, ide ASC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PurchaseLine>(sql, new { nmrR });
        return rows.AsList();
    }

    public async Task<PurchaseDocument> CreateAsync(PurchaseDocument doc, IReadOnlyList<PurchaseLine> lines, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var (seq, @ref, nmr) = await DocumentNumberService.NextPurchaseNumberAsync(conn, tx, doc.Typ);
            doc.Idr = seq;
            doc.Ref = string.IsNullOrWhiteSpace(doc.Ref) ? @ref : doc.Ref;
            doc.NmrR = nmr;
            doc.Tim = string.IsNullOrWhiteSpace(doc.Tim) ? DateTime.Now.ToString("HH:mm:ss") : doc.Tim;
            doc.Nom = operatorName;
            doc.Nbr = lines.Count;

            await InsertLinesAndApplyStockAsync(conn, tx, doc, lines, operatorName);

            await conn.ExecuteAsync("""
                INSERT INTO recu (
                    nmr_r, idr, date_r, date_t, mont, vers, rest, Etat,
                    nfour, typ, ref, bde, stat, tex, typ2, nom, tim, paie, ye, liv, nbr
                )
                VALUES (
                    @NmrR, @Idr, @DateR, @DateR, @Mont, @Vers, @Rest, @Etat,
                    @Nfour, @Typ, @Ref, 0, @Etat, @Tex, @Typ2, @Nom, @Tim, @Paie, 0, @Liv, @Nbr
                );
                """, doc, tx);

            await conn.ExecuteAsync("""
                INSERT INTO cal (tva, ttc, charttc, nmr_r, tvan, Remise, rms, dat, tmbn, tmbr)
                VALUES (@Tva, @Ttc, '', @NmrR, @Tvan, @Remise, @Rms, @DateR, @Tmbn, @Tmbr);
                """, doc, tx);

            await InsertFinancialLedgersAsync(conn, tx, doc, operatorName);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'ACHAT', @Ref, @Four, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Création achat {doc.Typ} N° {doc.Ref}", Ref = doc.NmrR, Four = doc.Nfour, Tim = doc.Tim }, tx);

            await tx.CommitAsync();
            return doc;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(PurchaseDocument doc, IReadOnlyList<PurchaseLine> newLines, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var oldTyp = await conn.ExecuteScalarAsync<string?>(
                "SELECT TOP 1 ISNULL(typ, 'bon') FROM recu WHERE nmr_r = @NmrR;",
                new { doc.NmrR }, tx) ?? doc.Typ;

            var oldLines = (await conn.QueryAsync<PurchaseLine>(
                "SELECT ide AS Ide, idref AS Idref, ISNULL(qe,0) AS Qe, ISNULL(ue,0) AS Ue FROM entre WHERE nmr_r = @NmrR;",
                new { doc.NmrR }, tx)).AsList();

            if (!oldTyp.Equals("CMD", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var old in oldLines)
                {
                    await StockHelper.AdjustStockAsync(conn, tx, old.Idref, -old.Qe, -old.Ue, forceEvenIfNonDestock: true);
                }
            }

            await conn.ExecuteAsync("DELETE FROM entre WHERE nmr_r = @NmrR;", new { doc.NmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM prodhis WHERE nmr_r = @NmrR;", new { doc.NmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM fcredit WHERE ref = @NmrR;", new { doc.NmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_r = @NmrR;", new { doc.NmrR }, tx);

            doc.NomE = operatorName;
            doc.DateE = DateTime.Today;
            doc.TimE = DateTime.Now.ToString("HH:mm:ss");
            doc.Nbr = newLines.Count;

            await InsertLinesAndApplyStockAsync(conn, tx, doc, newLines, operatorName);

            await conn.ExecuteAsync("""
                UPDATE recu
                SET date_r = @DateR,
                    mont = @Mont,
                    vers = @Vers,
                    rest = @Rest,
                    Etat = @Etat,
                    nfour = @Nfour,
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
                WHERE nmr_r = @NmrR;
                """, doc, tx);

            var calRows = await conn.ExecuteAsync("""
                UPDATE cal
                SET tva = @Tva, ttc = @Ttc, tvan = @Tvan, Remise = @Remise, rms = @Rms, dat = @DateR, tmbn = @Tmbn, tmbr = @Tmbr
                WHERE nmr_r = @NmrR;
                """, doc, tx);
            if (calRows == 0)
            {
                await conn.ExecuteAsync("""
                    INSERT INTO cal (tva, ttc, charttc, nmr_r, tvan, Remise, rms, dat, tmbn, tmbr)
                    VALUES (@Tva, @Ttc, '', @NmrR, @Tvan, @Remise, @Rms, @DateR, @Tmbn, @Tmbr);
                    """, doc, tx);
            }

            await InsertFinancialLedgersAsync(conn, tx, doc, operatorName);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'ACHAT', @Ref, @Four, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Modification achat {doc.Typ} N° {doc.Ref}", Ref = doc.NmrR, Four = doc.Nfour, Tim = doc.TimE }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(string nmrR, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var header = await conn.QueryFirstOrDefaultAsync<(string Typ, string Ref, string Nfour)>(
                "SELECT TOP 1 ISNULL(typ, 'bon') AS Typ, ISNULL(ref, '') AS Ref, ISNULL(nfour, '') AS Nfour FROM recu WHERE nmr_r = @nmrR;",
                new { nmrR }, tx);

            var oldLines = (await conn.QueryAsync<PurchaseLine>(
                "SELECT ide AS Ide, idref AS Idref, ISNULL(qe,0) AS Qe, ISNULL(ue,0) AS Ue FROM entre WHERE nmr_r = @nmrR;",
                new { nmrR }, tx)).AsList();

            if (!string.Equals(header.Typ, "CMD", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var old in oldLines)
                {
                    await StockHelper.AdjustStockAsync(conn, tx, old.Idref, -old.Qe, -old.Ue, forceEvenIfNonDestock: true);
                }
            }

            await conn.ExecuteAsync("DELETE FROM entre WHERE nmr_r = @nmrR;", new { nmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM prodhis WHERE nmr_r = @nmrR;", new { nmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM cal WHERE nmr_r = @nmrR;", new { nmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM fcredit WHERE ref = @nmrR;", new { nmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_r = @nmrR;", new { nmrR }, tx);
            await conn.ExecuteAsync("DELETE FROM recu WHERE nmr_r = @nmrR;", new { nmrR }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'ACHAT', @Ref, @Four, GETDATE(), @Tim);",
                new
                {
                    User = operatorName,
                    Op = $"Suppression achat {header.Typ} N° {header.Ref}",
                    Ref = nmrR,
                    Four = header.Nfour,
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

    private static async Task InsertLinesAndApplyStockAsync(
        Microsoft.Data.SqlClient.SqlConnection conn,
        System.Data.Common.DbTransaction tx,
        PurchaseDocument doc,
        IReadOnlyList<PurchaseLine> lines,
        string operatorName)
    {
        decimal totalHt = 0m;
        int index = 1;
        var isCmd = doc.Typ.Equals("CMD", StringComparison.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            line.NmrR = doc.NmrR;
            line.Nbr = index++;
            line.Typ = doc.Typ;
            line.Dat = doc.DateR;

            var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, line.Idref);
            var qu = snap?.Qu ?? (short)1;
            var amount = StockHelper.ComputeLineAmount(line.Pe, line.Qe, line.Ue, qu, line.Rms);
            line.Mt = amount;
            line.Mont = amount;
            totalHt += amount;

            await conn.ExecuteAsync("""
                INSERT INTO entre (
                    nomp, pe, qe, ue, mt, mont, nmr_r, nbr, idref, typ, dat,
                    rms, pv1, pv2, lar, lan, uni, nom, tim
                )
                VALUES (
                    @Nomp, @Pe, @Qe, @Ue, @Mt, @Mont, @NmrR, @Nbr, @Idref, @Typ, @Dat,
                    @Rms, @Pv1, @Pv2, @Lar, @Lan, @Uni, @Nom, @Tim
                );
                """, new
            {
                line.Nomp,
                line.Pe,
                line.Qe,
                line.Ue,
                line.Mt,
                line.Mont,
                line.NmrR,
                line.Nbr,
                line.Idref,
                line.Typ,
                line.Dat,
                line.Rms,
                line.Pv1,
                line.Pv2,
                line.Lar,
                line.Lan,
                line.Uni,
                Nom = operatorName,
                Tim = doc.Tim
            }, tx);

            if (!isCmd && snap != null)
            {
                var oldQty = snap.Value.Qt;
                var oldPa = snap.Value.Pa;

                await StockHelper.AdjustStockAsync(conn, tx, line.Idref, line.Qe, line.Ue, forceEvenIfNonDestock: true);

                var newSnap = await StockHelper.GetStockSnapshotAsync(conn, tx, line.Idref);
                var newQty = newSnap?.Qt ?? (oldQty + line.Qe);

                if (line.Pe > 0m && line.Pe != oldPa)
                {
                    await conn.ExecuteAsync(
                        "INSERT INTO prodhis (idref, nmr_r, qtr, qtt, oldp, newp, dat, tim) VALUES (@Idref, @NmrR, @Qtr, @Qtt, @Oldp, @Newp, @Dat, @Tim);",
                        new
                        {
                            line.Idref,
                            doc.NmrR,
                            Qtr = oldQty,
                            Qtt = newQty,
                            Oldp = oldPa,
                            Newp = line.Pe,
                            Dat = doc.DateR,
                            doc.Tim
                        }, tx);
                }

                await conn.ExecuteAsync("""
                    UPDATE product
                    SET pa = CASE WHEN @Pe > 0 THEN @Pe ELSE pa END,
                        pu = CASE WHEN @Pv1 > 0 THEN @Pv1 ELSE pu END,
                        pch = CASE WHEN @Pv2 > 0 THEN @Pv2 ELSE pch END
                    WHERE idref = @Idref AND idp > 0;
                    """, new { line.Pe, line.Pv1, line.Pv2, line.Idref }, tx);
            }
        }

        doc.Mont = Math.Round(totalHt, 2);
        if (doc.Remise > 0 && doc.Rms <= 0)
            doc.Rms = Math.Round(doc.Mont * (decimal)(doc.Remise / 100.0), 2);
        var netAfterRemise = Math.Max(0m, doc.Mont - doc.Rms);

        if (doc.Tvan > 0 && doc.Tva <= 0)
            doc.Tva = Math.Round(netAfterRemise * (decimal)(doc.Tvan / 100.0), 2);
        if (doc.Tmbn > 0 && doc.Tmbr <= 0)
            doc.Tmbr = Math.Round((netAfterRemise + doc.Tva) * (decimal)(doc.Tmbn / 100.0), 2);

        doc.Ttc = Math.Round(netAfterRemise + doc.Tva + doc.Tmbr, 2);
        doc.Rest = Math.Round(doc.Ttc - doc.Vers, 2);
        doc.Etat = isCmd
            ? "Commande"
            : doc.Rest <= 0m ? "Payé" : doc.Vers > 0m ? "Avance" : "Crédit";
    }

    private static async Task InsertFinancialLedgersAsync(
        Microsoft.Data.SqlClient.SqlConnection conn,
        System.Data.Common.DbTransaction tx,
        PurchaseDocument doc,
        string operatorName)
    {
        if (doc.Typ.Equals("CMD", StringComparison.OrdinalIgnoreCase))
            return;

        await conn.ExecuteAsync("""
            INSERT INTO fcredit (mon, res, ver, dat, nfour, ref, typ, tex, tim, paie)
            VALUES (@Mon, 0, @Ver, @Dat, @Nfour, @Ref, 'Achat', @Tex, @Tim, @Paie);
            """, new
        {
            Mon = doc.Ttc,
            Ver = doc.Vers,
            Dat = doc.DateR,
            doc.Nfour,
            Ref = doc.NmrR,
            Tex = $"Achat {doc.Typ} {doc.Ref} ({operatorName})",
            doc.Tim,
            doc.Paie
        }, tx);

        if (doc.Vers > 0m)
        {
            await conn.ExecuteAsync("""
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, nmr_f, nmr_r, nmr_fc, nmr_c, ncaisse)
                VALUES (@Nm, 'Achat', @Mon, @Dat, @Tex, @Four, @Tim, '', @NmrR, '', '', @Ncaisse);
                """, new
            {
                Nm = doc.Raison,
                Mon = -doc.Vers,
                Dat = doc.DateR,
                Tex = $"Paiement achat {doc.Ref}",
                Four = doc.Nfour,
                doc.Tim,
                doc.NmrR,
                Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber
            }, tx);
        }
    }
}
