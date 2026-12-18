using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Full transactional repository for truck loadings ([facturec], [charge]),
/// truck returns ([tvent], [retour], [camser]), and truck ledgers ([cal], [ccredit], [caisse], [log]).
/// </summary>
public sealed class TruckLoadingRepository
{
    public async Task<IReadOnlyList<TruckLoadingDocument>> GetLoadingsAsync(
        string? search = null,
        bool? returnedOnly = null)
    {
        const string sql = """
            SELECT
                fc.nmr_fc AS NmrFc,
                ISNULL(fc.idf, 0) AS Idf,
                ISNULL(fc.ref, '') AS Ref,
                ISNULL(fc.date_fc, GETDATE()) AS DateFc,
                fc.date_fr AS DateFr,
                ISNULL(fc.tim, '') AS Tim,
                ISNULL(fc.timr, '') AS Timr,
                ISNULL(fc.idca, '') AS Idca,
                ISNULL(c.driver, '') AS Driver,
                ISNULL(c.seller, '') AS Seller,
                ISNULL(c.matricule, '') AS Matricule,
                ISNULL(fc.mont, 0) AS Mont,
                ISNULL(fc.mon, 0) AS Mon,
                ISNULL(fc.monr, 0) AS Monr,
                ISNULL(fc.profi, 0) AS Profi,
                ISNULL(fc.vers, 0) AS Vers,
                ISNULL(fc.rest, 0) AS Rest,
                ISNULL(fc.Etat, 'En cours') AS Etat,
                ISNULL(fc.typ, 'bon') AS Typ,
                ISNULL(fc.nom, '') AS Nom,
                ISNULL(fc.nom_r, '') AS NomR,
                ISNULL(fc.nom_e, '') AS NomE,
                fc.date_e AS DateE,
                ISNULL(fc.tim_e, '') AS TimE,
                ISNULL(fc.nbr, 0) AS Nbr
            FROM facturec fc
            LEFT JOIN camion c ON c.idca = fc.idca
            WHERE (@ret IS NULL
                   OR (@ret = 1 AND ISNULL(fc.Etat, '') = 'Retourné')
                   OR (@ret = 0 AND ISNULL(fc.Etat, '') <> 'Retourné'))
              AND (@search IS NULL OR @search = ''
                   OR fc.nmr_fc LIKE '%' + @search + '%'
                   OR fc.ref LIKE '%' + @search + '%'
                   OR ISNULL(c.driver, '') LIKE '%' + @search + '%'
                   OR ISNULL(c.seller, '') LIKE '%' + @search + '%'
                   OR ISNULL(fc.idca, '') LIKE '%' + @search + '%')
            ORDER BY fc.date_fc DESC, fc.count_fc DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<TruckLoadingDocument>(sql, new
        {
            ret = returnedOnly.HasValue ? (returnedOnly.Value ? 1 : 0) : (int?)null,
            search = search?.Trim()
        });
        return rows.AsList();
    }

    public async Task<TruckLoadingDocument?> GetLoadingByNumberAsync(string nmrFc)
    {
        const string sql = """
            SELECT TOP 1
                fc.nmr_fc AS NmrFc,
                ISNULL(fc.idf, 0) AS Idf,
                ISNULL(fc.ref, '') AS Ref,
                ISNULL(fc.date_fc, GETDATE()) AS DateFc,
                fc.date_fr AS DateFr,
                ISNULL(fc.tim, '') AS Tim,
                ISNULL(fc.timr, '') AS Timr,
                ISNULL(fc.idca, '') AS Idca,
                ISNULL(c.driver, '') AS Driver,
                ISNULL(c.seller, '') AS Seller,
                ISNULL(c.matricule, '') AS Matricule,
                ISNULL(fc.mont, 0) AS Mont,
                ISNULL(fc.mon, 0) AS Mon,
                ISNULL(fc.monr, 0) AS Monr,
                ISNULL(fc.profi, 0) AS Profi,
                ISNULL(fc.vers, 0) AS Vers,
                ISNULL(fc.rest, 0) AS Rest,
                ISNULL(fc.Etat, 'En cours') AS Etat,
                ISNULL(fc.typ, 'bon') AS Typ,
                ISNULL(fc.nom, '') AS Nom,
                ISNULL(fc.nom_r, '') AS NomR,
                ISNULL(fc.nom_e, '') AS NomE,
                fc.date_e AS DateE,
                ISNULL(fc.tim_e, '') AS TimE,
                ISNULL(fc.nbr, 0) AS Nbr
            FROM facturec fc
            LEFT JOIN camion c ON c.idca = fc.idca
            WHERE fc.nmr_fc = @nmrFc;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<TruckLoadingDocument>(sql, new { nmrFc });
    }

    public async Task<IReadOnlyList<TruckChargeLine>> GetChargeLinesAsync(string nmrFc)
    {
        const string sql = """
            SELECT
                idch AS Idch, ISNULL(nmr_fc,'') AS NmrFc, ISNULL(nbrc,0) AS Nbrc,
                ISNULL(idref,'') AS Idref, ISNULL(nompc,'') AS Nompc,
                ISNULL(pc,0) AS Pc, ISNULL(qc,0) AS Qc, ISNULL(uc,0) AS Uc,
                ISNULL(mt,0) AS Mt, ISNULL(montc,0) AS Montc, ISNULL(profic,0) AS Profic,
                ISNULL(rms,0) AS Rms, ISNULL(dat, GETDATE()) AS Dat
            FROM charge WHERE nmr_fc = @nmrFc ORDER BY nbrc ASC, idch ASC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<TruckChargeLine>(sql, new { nmrFc })).AsList();
    }

    public async Task<IReadOnlyList<TruckSoldLine>> GetSoldLinesAsync(string nmrFc)
    {
        const string sql = """
            SELECT
                idtv AS Idtv, ISNULL(nmr_fc,'') AS NmrFc, ISNULL(nbrt,0) AS Nbrt,
                ISNULL(idref,'') AS Idref, ISNULL(nompt,'') AS Nompt,
                ISNULL(pt,0) AS Pt, ISNULL(qt,0) AS Qt, ISNULL(ut,0) AS Ut,
                ISNULL(mt,0) AS Mt, ISNULL(montt,0) AS Montt, ISNULL(profit,0) AS Profit,
                ISNULL(dat, GETDATE()) AS Dat
            FROM tvent WHERE nmr_fc = @nmrFc ORDER BY nbrt ASC, idtv ASC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<TruckSoldLine>(sql, new { nmrFc })).AsList();
    }

    public async Task<IReadOnlyList<TruckReturnLine>> GetReturnLinesAsync(string nmrFc)
    {
        const string sql = """
            SELECT
                idre AS Idre, ISNULL(nmr_fc,'') AS NmrFc, ISNULL(nbrr,0) AS Nbrr,
                ISNULL(idref,'') AS Idref, ISNULL(nompr,'') AS Nompr,
                ISNULL(pr,0) AS Pr, ISNULL(qr,0) AS Qr, ISNULL(ur,0) AS Ur,
                ISNULL(mt,0) AS Mt, ISNULL(montr,0) AS Montr, ISNULL(profir,0) AS Profir,
                ISNULL(dat, GETDATE()) AS Dat
            FROM retour WHERE nmr_fc = @nmrFc ORDER BY nbrr ASC, idre ASC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<TruckReturnLine>(sql, new { nmrFc })).AsList();
    }

    public async Task<TruckExpense?> GetExpensesAsync(string nmrFc)
    {
        const string sql = """
            SELECT TOP 1
                id AS Id, ISNULL(idca,'') AS Idca, ISNULL(nmr_fc,'') AS NmrFc,
                ISNULL(dat, GETDATE()) AS Dat, ISNULL(gaz,0) AS Gaz,
                ISNULL(pane,0) AS Pane, ISNULL(piece,0) AS Piece,
                ISNULL(REPAS,0) AS Repas, ISNULL(DIVERS,0) AS Divers,
                ISNULL(REMISE,0) AS Remise, ISNULL(tex,'') AS Tex
            FROM camser WHERE nmr_fc = @nmrFc ORDER BY id DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<TruckExpense>(sql, new { nmrFc });
    }

    public async Task<TruckLoadingDocument> CreateLoadingAsync(
        TruckLoadingDocument doc,
        IReadOnlyList<TruckChargeLine> lines,
        string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var (seq, @ref, nmrFc) = await DocumentNumberService.NextTruckLoadingNumberAsync(conn, tx);
            doc.Idf = seq;
            doc.Ref = string.IsNullOrWhiteSpace(doc.Ref) ? @ref : doc.Ref;
            doc.NmrFc = nmrFc;
            doc.Tim = string.IsNullOrWhiteSpace(doc.Tim) ? DateTime.Now.ToString("HH:mm:ss") : doc.Tim;
            doc.Nom = operatorName;
            doc.Etat = "En cours";
            doc.Nbr = lines.Count;

            await InsertChargeAndTventLinesAsync(conn, tx, doc, lines, operatorName);

            await conn.ExecuteAsync("""
                INSERT INTO facturec (
                    nmr_fc, idf, date_fc, date_fct, mont, profi, vers, rest, Etat,
                    idca, mon, monr, typ, ref, bde, stat, typ2, nom, tim, ye, nbr
                )
                VALUES (
                    @NmrFc, @Idf, @DateFc, @DateFc, @Mont, @Profi, 0, @Mont, @Etat,
                    @Idca, @Mon, 0, @Typ, @Ref, 0, @Etat, 'Camion', @Nom, @Tim, 0, @Nbr
                );
                """, doc, tx);

            await conn.ExecuteAsync("""
                INSERT INTO cal (tva, ttc, charttc, nmr_fc, tvan, Remise, rms, dat, tmbn, tmbr)
                VALUES (0, @Mont, '', @NmrFc, 0, 0, 0, @DateFc, 0, 0);
                """, doc, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Idca, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Chargement camion N° {doc.Ref}", Ref = doc.NmrFc, doc.Idca, doc.Tim }, tx);

            await tx.CommitAsync();
            return doc;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateLoadingAsync(
        TruckLoadingDocument doc,
        IReadOnlyList<TruckChargeLine> newLines,
        string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var oldCharges = (await conn.QueryAsync<TruckChargeLine>(
                "SELECT idch AS Idch, idref AS Idref, ISNULL(qc,0) AS Qc, ISNULL(uc,0) AS Uc FROM charge WHERE nmr_fc = @NmrFc;",
                new { doc.NmrFc }, tx)).AsList();

            foreach (var old in oldCharges)
            {
                await StockHelper.AdjustStockAsync(conn, tx, old.Idref, old.Qc, old.Uc);
            }

            await conn.ExecuteAsync("DELETE FROM charge WHERE nmr_fc = @NmrFc;", new { doc.NmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM tvent WHERE nmr_fc = @NmrFc;", new { doc.NmrFc }, tx);

            doc.NomE = operatorName;
            doc.DateE = DateTime.Today;
            doc.TimE = DateTime.Now.ToString("HH:mm:ss");
            doc.Nbr = newLines.Count;

            await InsertChargeAndTventLinesAsync(conn, tx, doc, newLines, operatorName);

            await conn.ExecuteAsync("""
                UPDATE facturec
                SET date_fc = @DateFc, mont = @Mont, mon = @Mon, profi = @Profi,
                    idca = @Idca, nbr = @Nbr, nom_e = @NomE, date_e = @DateE, tim_e = @TimE
                WHERE nmr_fc = @NmrFc;
                """, doc, tx);

            await conn.ExecuteAsync(
                "UPDATE cal SET ttc = @Mont, dat = @DateFc WHERE nmr_fc = @NmrFc;",
                doc, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Idca, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Modification chargement {doc.Ref}", Ref = doc.NmrFc, doc.Idca, Tim = doc.TimE }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task CompleteReturnAsync(
        string nmrFc,
        IReadOnlyList<TruckSoldLine> soldLines,
        IReadOnlyList<TruckReturnLine> returnLines,
        TruckExpense expense,
        decimal vers,
        string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var doc = await conn.QueryFirstOrDefaultAsync<TruckLoadingDocument>(
                """
                SELECT TOP 1 fc.nmr_fc AS NmrFc, ISNULL(fc.ref,'') AS Ref, ISNULL(fc.idca,'') AS Idca,
                       ISNULL(c.driver,'') AS Driver, ISNULL(fc.date_fc, GETDATE()) AS DateFc
                FROM facturec fc LEFT JOIN camion c ON c.idca = fc.idca
                WHERE fc.nmr_fc = @nmrFc;
                """, new { nmrFc }, tx)
                ?? throw new InvalidOperationException($"Chargement introuvable: {nmrFc}");

            var prevReturns = (await conn.QueryAsync<TruckReturnLine>(
                "SELECT idre AS Idre, idref AS Idref, ISNULL(qr,0) AS Qr, ISNULL(ur,0) AS Ur FROM retour WHERE nmr_fc = @nmrFc;",
                new { nmrFc }, tx)).AsList();
            foreach (var pr in prevReturns)
            {
                await StockHelper.AdjustStockAsync(conn, tx, pr.Idref, -pr.Qr, -pr.Ur);
            }

            await conn.ExecuteAsync("DELETE FROM tvent WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM retour WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM camser WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM ccredit WHERE ref = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);

            var tim = DateTime.Now.ToString("HH:mm:ss");
            var today = DateTime.Today;

            decimal soldMont = 0m;
            decimal soldProfit = 0m;
            var soldIdx = 1;
            foreach (var s in soldLines)
            {
                var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, s.Idref);
                var qu = snap?.Qu ?? (short)1;
                var pa = s.Pa > 0 ? s.Pa : (snap?.Pa ?? 0m);
                var effQty = StockHelper.EffectiveQty(s.Qt, s.Ut, qu);
                var mont = StockHelper.ComputeLineAmount(s.Pt, s.Qt, s.Ut, qu);
                var profit = Math.Round((s.Pt - pa) * effQty, 2);

                s.NmrFc = nmrFc;
                s.Nbrt = soldIdx++;
                s.Montt = mont;
                s.Mt = (int)Math.Round(mont);
                s.Profit = profit;
                s.Dat = today;
                soldMont += mont;
                soldProfit += profit;

                await conn.ExecuteAsync("""
                    INSERT INTO tvent (nompt, pt, qt, ut, mt, montt, profit, nmr_fc, nbrt, idref, typ, dat, rms, nom, tim)
                    VALUES (@Nompt, @Pt, @Qt, @Ut, @Mt, @Montt, @Profit, @NmrFc, @Nbrt, @Idref, 'Camion', @Dat, 0, @Nom, @Tim);
                    """, new
                {
                    s.Nompt, s.Pt, s.Qt, s.Ut, s.Mt, s.Montt, s.Profit,
                    s.NmrFc, s.Nbrt, s.Idref, s.Dat, Nom = operatorName, Tim = tim
                }, tx);
            }

            decimal retMont = 0m;
            var retIdx = 1;
            foreach (var r in returnLines)
            {
                var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, r.Idref);
                var qu = snap?.Qu ?? (short)1;
                var mont = StockHelper.ComputeLineAmount(r.Pr, r.Qr, r.Ur, qu);

                r.NmrFc = nmrFc;
                r.Nbrr = retIdx++;
                r.Montr = mont;
                r.Mt = (double)mont;
                r.Dat = today;
                retMont += mont;

                await conn.ExecuteAsync("""
                    INSERT INTO retour (nompr, pr, qr, ur, mt, montr, profir, nmr_fc, nbrr, idref, typ, dat, rms, nom, tim)
                    VALUES (@Nompr, @Pr, @Qr, @Ur, @Mt, @Montr, 0, @NmrFc, @Nbrr, @Idref, 'Camion', @Dat, 0, @Nom, @Tim);
                    """, new
                {
                    r.Nompr, r.Pr, r.Qr, r.Ur, r.Mt, r.Montr,
                    r.NmrFc, r.Nbrr, r.Idref, r.Dat, Nom = operatorName, Tim = tim
                }, tx);

                await StockHelper.AdjustStockAsync(conn, tx, r.Idref, r.Qr, r.Ur);
            }

            expense.Idca = doc.Idca;
            expense.NmrFc = nmrFc;
            expense.Dat = today;
            await conn.ExecuteAsync("""
                INSERT INTO camser (gaz, pane, piece, idca, nmr_fc, REPAS, DIVERS, REMISE, dat, tex)
                VALUES (@Gaz, @Pane, @Piece, @Idca, @NmrFc, @Repas, @Divers, @Remise, @Dat, @Tex);
                """, expense, tx);

            var netDue = Math.Round(Math.Max(0m, soldMont - expense.TotalFrais), 2);
            var rest = Math.Round(netDue - vers, 2);

            await conn.ExecuteAsync("""
                UPDATE facturec
                SET date_fr = @Dat, date_frt = @Dat, timr = @Tim, nom_r = @Op,
                    mon = @SoldMont, monr = @RetMont, profi = @SoldProfit,
                    vers = @Vers, rest = @Rest, Etat = N'Retourné'
                WHERE nmr_fc = @NmrFc;
                """, new
            {
                Dat = today, Tim = tim, Op = operatorName,
                SoldMont = soldMont, RetMont = retMont, SoldProfit = soldProfit,
                Vers = vers, Rest = rest, NmrFc = nmrFc
            }, tx);

            var calUpd = await conn.ExecuteAsync(
                "UPDATE cal SET rms = @Remise, ttc = @NetDue, dat = @Dat WHERE nmr_fc = @NmrFc;",
                new { expense.Remise, NetDue = netDue, Dat = today, NmrFc = nmrFc }, tx);
            if (calUpd == 0)
            {
                await conn.ExecuteAsync(
                    "INSERT INTO cal (tva, ttc, charttc, nmr_fc, tvan, Remise, rms, dat, tmbn, tmbr) VALUES (0, @NetDue, '', @NmrFc, 0, 0, @Remise, @Dat, 0, 0);",
                    new { NetDue = netDue, NmrFc = nmrFc, expense.Remise, Dat = today }, tx);
            }

            await conn.ExecuteAsync("""
                INSERT INTO ccredit (mon, res, ver, dat, idca, ref, typ, tex, paie)
                VALUES (@Mon, 0, @Ver, @Dat, @Idca, @Ref, 'Camion', @Tex, 'Espèce');
                """, new
            {
                Mon = netDue, Ver = vers, Dat = today, doc.Idca, Ref = nmrFc,
                Tex = $"Retour camion {doc.Ref} ({operatorName})"
            }, tx);

            if (vers > 0m)
            {
                await conn.ExecuteAsync("""
                    INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, nmr_f, nmr_r, nmr_fc, nmr_c, ncaisse)
                    VALUES (@Nm, 'Camion', @Mon, @Dat, @Tex, @Idca, @Tim, '', '', @NmrFc, '', @Ncaisse);
                    """, new
                {
                    Nm = string.IsNullOrWhiteSpace(doc.Driver) ? operatorName : doc.Driver,
                    Mon = vers, Dat = today, Tex = $"Versement camion {doc.Ref}",
                    doc.Idca, Tim = tim, NmrFc = nmrFc,
                    Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber
                }, tx);
            }

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Idca, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Retour camion N° {doc.Ref} (Net={netDue:0.00})", Ref = nmrFc, doc.Idca, Tim = tim }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteLoadingAsync(string nmrFc, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var charges = (await conn.QueryAsync<TruckChargeLine>(
                "SELECT idch AS Idch, idref AS Idref, ISNULL(qc,0) AS Qc, ISNULL(uc,0) AS Uc FROM charge WHERE nmr_fc = @nmrFc;",
                new { nmrFc }, tx)).AsList();
            var returns = (await conn.QueryAsync<TruckReturnLine>(
                "SELECT idre AS Idre, idref AS Idref, ISNULL(qr,0) AS Qr, ISNULL(ur,0) AS Ur FROM retour WHERE nmr_fc = @nmrFc;",
                new { nmrFc }, tx)).AsList();

            foreach (var c in charges)
                await StockHelper.AdjustStockAsync(conn, tx, c.Idref, c.Qc, c.Uc);
            foreach (var r in returns)
                await StockHelper.AdjustStockAsync(conn, tx, r.Idref, -r.Qr, -r.Ur);

            await conn.ExecuteAsync("DELETE FROM charge WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM tvent WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM retour WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM camser WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM cal WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM ccredit WHERE ref = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);
            await conn.ExecuteAsync("DELETE FROM facturec WHERE nmr_fc = @nmrFc;", new { nmrFc }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression chargement {nmrFc}", Ref = nmrFc, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task InsertChargeAndTventLinesAsync(
        Microsoft.Data.SqlClient.SqlConnection conn,
        System.Data.Common.DbTransaction tx,
        TruckLoadingDocument doc,
        IReadOnlyList<TruckChargeLine> lines,
        string operatorName)
    {
        decimal totalMont = 0m;
        decimal totalProfit = 0m;
        var idx = 1;

        foreach (var line in lines)
        {
            var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, line.Idref);
            var qu = snap?.Qu ?? (short)1;
            var pa = line.Pa > 0 ? line.Pa : (snap?.Pa ?? 0m);
            var effQty = StockHelper.EffectiveQty(line.Qc, line.Uc, qu);
            var mont = StockHelper.ComputeLineAmount(line.Pc, line.Qc, line.Uc, qu, line.Rms);
            var profit = Math.Round((line.Pc - pa) * effQty, 2);

            line.NmrFc = doc.NmrFc;
            line.Nbrc = idx++;
            line.Montc = mont;
            line.Mt = (double)mont;
            line.Profic = profit;
            line.Dat = doc.DateFc;
            totalMont += mont;
            totalProfit += profit;

            await conn.ExecuteAsync("""
                INSERT INTO charge (nompc, pc, qc, uc, mt, montc, profic, nmr_fc, nbrc, idref, typ, dat, rms, nom, tim)
                VALUES (@Nompc, @Pc, @Qc, @Uc, @Mt, @Montc, @Profic, @NmrFc, @Nbrc, @Idref, @Typ, @Dat, @Rms, @Nom, @Tim);
                """, new
            {
                line.Nompc, line.Pc, line.Qc, line.Uc, line.Mt, line.Montc, line.Profic,
                line.NmrFc, line.Nbrc, line.Idref, Typ = doc.Typ, line.Dat, line.Rms,
                Nom = operatorName, doc.Tim
            }, tx);

            await conn.ExecuteAsync("""
                INSERT INTO tvent (nompt, pt, qt, ut, mt, montt, profit, nmr_fc, nbrt, idref, typ, dat, rms, nom, tim)
                VALUES (@Nompc, @Pc, @Qc, @Uc, @Mt, @Montc, @Profic, @NmrFc, @Nbrc, @Idref, 'Camion', @Dat, @Rms, @Nom, @Tim);
                """, new
            {
                line.Nompc, line.Pc, line.Qc, Uc = (int)line.Uc, Mt = (int)Math.Round(mont),
                line.Montc, line.Profic, line.NmrFc, line.Nbrc, line.Idref,
                line.Dat, line.Rms, Nom = operatorName, doc.Tim
            }, tx);

            await StockHelper.AdjustStockAsync(conn, tx, line.Idref, -line.Qc, -line.Uc);
        }

        doc.Mont = Math.Round(totalMont, 2);
        doc.Mon = doc.Mont;
        doc.Profi = Math.Round(totalProfit, 2);
    }
}
