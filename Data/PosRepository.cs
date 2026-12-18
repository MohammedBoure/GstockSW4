using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Transactional repository for POS / Comptoir sales ([bon*], [comptoir*], [TFav], [attent]).
/// </summary>
public sealed class PosRepository
{
    private static (string HeaderTable, string LineTable) TablesForStation(int station) => station switch
    {
        2 => ("bon2", "comptoir2"),
        3 => ("bon3", "comptoir3"),
        _ => ("bon", "comptoir")
    };

    public async Task<IReadOnlyList<PosDocument>> GetRecentSalesAsync(DateTime? date = null, int station = 1)
    {
        station = Math.Clamp(station, 1, 99);
        var (bonTbl, _) = TablesForStation(station);
        var stationFilter = station switch
        {
            2 or 3 => string.Empty,
            1 => "AND b.nmr_f LIKE 'BC-%'",
            _ => $"AND b.nmr_f LIKE 'BC{station}-%'"
        };
        var sql = $"""
            SELECT TOP 100
                b.nmr_f AS NmrF,
                ISNULL(b.idf, 0) AS Idf,
                ISNULL(b.ref, '') AS Ref,
                ISNULL(b.date_f, GETDATE()) AS DateF,
                ISNULL(b.tim, '') AS Tim,
                ISNULL(b.nclient, '0001') AS Nclient,
                ISNULL(c.raison, 'CLIENTCOMPTOIR') AS Raison,
                ISNULL(b.mont, 0) AS Mont,
                ISNULL(b.profi, 0) AS Profi,
                ISNULL(b.rms, 0) AS Rms,
                ISNULL(b.rems, 0) AS Rems,
                ISNULL(b.vers, 0) AS Vers,
                ISNULL(b.rest, 0) AS Rest,
                ISNULL(b.Etat, 'Payé') AS Etat,
                ISNULL(b.nom, '') AS Nom,
                ISNULL(b.tablnbr, '') AS Tablnbr,
                ISNULL(b.nbr, 0) AS Nbr
            FROM {bonTbl} b
            LEFT JOIN client c ON c.nclient = b.nclient
            WHERE (@dat IS NULL OR (b.date_f >= @dat AND b.date_f < DATEADD(day, 1, @dat)))
              {stationFilter}
            ORDER BY b.date_f DESC, b.coun_f DESC;
            """;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PosDocument>(sql, new { dat = date?.Date });
        return rows.AsList();
    }

    public async Task<IReadOnlyList<PosLine>> GetLinesAsync(string nmrF, int station = 1)
    {
        var (_, lineTbl) = TablesForStation(station);
        var sql = $"""
            SELECT
                idc AS Idc,
                ISNULL(nmr_f, '') AS NmrF,
                ISNULL(nbr, 0) AS Nbr,
                ISNULL(idref, '') AS Idref,
                ISNULL(nomp, '') AS Nomp,
                ISNULL(cb, '') AS Cb,
                ISNULL(pv, 0) AS Pv,
                ISNULL(qv, 0) AS Qv,
                ISNULL(uv, 0) AS Uv,
                ISNULL(mt, 0) AS Mt,
                ISNULL(mont, 0) AS Mont,
                ISNULL(profi, 0) AS Profi,
                ISNULL(rms, 0) AS Rms,
                ISNULL(dat, GETDATE()) AS Dat
            FROM {lineTbl}
            WHERE nmr_f = @nmrF
            ORDER BY nbr ASC, idc ASC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PosLine>(sql, new { nmrF });
        return rows.AsList();
    }

    public async Task<PosDocument> CompleteSaleAsync(
        PosDocument doc,
        IReadOnlyList<PosLine> lines,
        string operatorName,
        int station = 1)
    {
        station = Math.Clamp(station, 1, 99);
        var (bonTbl, lineTbl) = TablesForStation(station);
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var (seq, @ref, nmr) = await DocumentNumberService.NextPosNumberAsync(conn, tx, station);
            doc.Idf = seq;
            doc.Ref = string.IsNullOrWhiteSpace(doc.Ref) ? @ref : doc.Ref;
            doc.NmrF = nmr;
            doc.DateF = doc.DateF == default ? DateTime.Today : doc.DateF;
            doc.Tim = string.IsNullOrWhiteSpace(doc.Tim) ? DateTime.Now.ToString("HH:mm:ss") : doc.Tim;
            doc.Nom = operatorName;
            doc.Nbr = lines.Count;

            decimal grossTotal = 0m;
            decimal totalProfit = 0m;
            var indexedLines = lines.Select((line, idx) => (Line: line, LineNo: idx + 1)).ToList();

            // Lock and update product rows in deterministic Idref order to prevent AB/BA deadlocks under multi-POS load
            foreach (var item in indexedLines.OrderBy(x => x.Line.Idref ?? string.Empty, StringComparer.OrdinalIgnoreCase))
            {
                var line = item.Line;
                line.NmrF = doc.NmrF;
                line.Nbr = item.LineNo;
                line.Dat = doc.DateF;

                var snap = await StockHelper.GetStockSnapshotAsync(conn, tx, line.Idref);
                var qu = snap?.Qu ?? (short)1;
                var pa = line.Pa > 0 ? line.Pa : (snap?.Pa ?? 0m);
                var effQty = StockHelper.EffectiveQty(line.Qv, line.Uv, qu);
                var amount = StockHelper.ComputeLineAmount(line.Pv, line.Qv, line.Uv, qu, line.Rms);
                var profit = Math.Round((line.Pv - pa) * effQty, 2);

                line.Mont = amount;
                line.Mt = (double)amount;
                line.Profi = profit;
                grossTotal += amount;
                totalProfit += profit;

                await StockHelper.AdjustStockAsync(conn, tx, line.Idref, -line.Qv, -line.Uv);
            }

            foreach (var item in indexedLines)
            {
                var line = item.Line;
                var insertLineSql = $"""
                    INSERT INTO {lineTbl} (
                        nomp, pv, qv, uv, mt, mont, profi, nmr_f, nbr, idref, cb, typ, dat, rms, nom, tim
                    )
                    VALUES (
                        @Nomp, @Pv, @Qv, @Uv, @Mt, @Mont, @Profi, @NmrF, @Nbr, @Idref, @Cb, 'Comptoir', @Dat, @Rms, @Nom, @Tim
                    );
                    """;
                await conn.ExecuteAsync(insertLineSql, new
                {
                    line.Nomp,
                    line.Pv,
                    line.Qv,
                    line.Uv,
                    line.Mt,
                    line.Mont,
                    line.Profi,
                    line.NmrF,
                    line.Nbr,
                    line.Idref,
                    line.Cb,
                    line.Dat,
                    line.Rms,
                    Nom = operatorName,
                    doc.Tim
                }, tx);
            }

            doc.Mont = Math.Round(Math.Max(0m, grossTotal - doc.Rms), 2);
            doc.Profi = Math.Round(Math.Max(0m, totalProfit - doc.Rms), 2);
            if (doc.Vers < 0m) doc.Vers = 0m;
            doc.Rest = Math.Round(Math.Max(0m, doc.Mont - doc.Vers), 2);
            doc.Etat = doc.Rest <= 0m ? "Payé" : doc.Vers > 0m ? "Avance" : "Crédit";

            var insertHeaderSql = $"""
                INSERT INTO {bonTbl} (
                    nmr_f, idf, date_f, date_t, mont, profi, vers, rest, Etat,
                    nclient, typ, ref, bde, stat, rems, rms, nom, tim, tablnbr, ye, nbr
                )
                VALUES (
                    @NmrF, @Idf, @DateF, @DateF, @Mont, @Profi, @Vers, @Rest, @Etat,
                    @Nclient, 'Comptoir', @Ref, 0, @Etat, @Rems, @Rms, @Nom, @Tim, @Tablnbr, 0, @Nbr
                );
                """;
            await conn.ExecuteAsync(insertHeaderSql, doc, tx);

            if (doc.Rest > 0m || !string.Equals(doc.Nclient, "0001", StringComparison.OrdinalIgnoreCase))
            {
                await conn.ExecuteAsync("""
                    INSERT INTO credit (mon, res, ver, dat, nclient, ref, ref_c, ref_c2, ref_c3, typ, tex, tim, paie)
                    VALUES (@Mon, 0, @Ver, @Dat, @Nclient, @Ref, @RefDoc, '', '', 'Comptoir', @Tex, @Tim, 'Espèce');
                    """, new
                {
                    Mon = doc.Mont,
                    Ver = doc.Vers,
                    Dat = doc.DateF,
                    doc.Nclient,
                    Ref = doc.NmrF,
                    RefDoc = doc.Ref,
                    Tex = $"Comptoir N° {doc.Ref} ({operatorName})",
                    doc.Tim
                }, tx);
            }

            if (doc.Vers > 0m)
            {
                await conn.ExecuteAsync("""
                    INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, nmr_f, nmr_r, nmr_fc, nmr_c, ncaisse)
                    VALUES (@Nm, 'Comptoir', @Mon, @Dat, @Tex, @Client, @Tim, '', '', '', @NmrC, @Ncaisse);
                    """, new
                {
                    Nm = doc.Raison,
                    Mon = doc.Vers,
                    Dat = doc.DateF,
                    Tex = $"Vente Comptoir P{station:D2} N° {doc.Ref}",
                    Client = doc.Nclient,
                    doc.Tim,
                    NmrC = doc.NmrF,
                    Ncaisse = (short)station
                }, tx);
            }

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'COMPTOIR', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Vente Comptoir P{station:D2} N° {doc.Ref} ({doc.Mont:0.00} DA)", Ref = doc.NmrF, Client = doc.Nclient, doc.Tim }, tx);

            await tx.CommitAsync();
            return doc;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteSaleAsync(string nmrF, string operatorName, int station = 1)
    {
        var (bonTbl, lineTbl) = TablesForStation(station);
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var lines = (await conn.QueryAsync<PosLine>(
                $"SELECT idc AS Idc, idref AS Idref, ISNULL(qv,0) AS Qv, ISNULL(uv,0) AS Uv FROM {lineTbl} WHERE nmr_f = @nmrF;",
                new { nmrF }, tx)).AsList();

            foreach (var line in lines)
            {
                await StockHelper.AdjustStockAsync(conn, tx, line.Idref, line.Qv, line.Uv);
            }

            await conn.ExecuteAsync($"DELETE FROM {lineTbl} WHERE nmr_f = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM credit WHERE ref = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync("DELETE FROM caisse WHERE nmr_c = @nmrF;", new { nmrF }, tx);
            await conn.ExecuteAsync($"DELETE FROM {bonTbl} WHERE nmr_f = @nmrF;", new { nmrF }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'COMPTOIR', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression Comptoir {nmrF}", Ref = nmrF, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IReadOnlyList<PosFavorite>> GetFavoritesAsync()
    {
        const string sql = "SELECT id AS Id, ISNULL(nom, '') AS Nom, ISNULL(btn, '') AS Btn FROM TFav ORDER BY id ASC;";
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PosFavorite>(sql);
        return rows.AsList();
    }

    public async Task SaveFavoriteAsync(string btn, string productRef)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var updated = await conn.ExecuteAsync("UPDATE TFav SET nom = @Nom WHERE btn = @Btn;", new { Nom = productRef, Btn = btn });
        if (updated == 0)
        {
            await conn.ExecuteAsync("INSERT INTO TFav (nom, btn) VALUES (@Nom, @Btn);", new { Nom = productRef, Btn = btn });
        }
    }

    public async Task<IReadOnlyList<PendingSlip>> GetPendingSlipsAsync()
    {
        const string sql = """
            SELECT
                id AS Id,
                ISNULL(nmr_f, '') AS NmrF,
                ISNULL(nmr_b, '') AS NmrB,
                ISNULL(nmr_b2, '') AS NmrB2,
                ISNULL(nmr_b3, '') AS NmrB3,
                ISNULL(poste, '') AS Poste,
                ISNULL(occup, '') AS Occup,
                ISNULL(nclient, '') AS Nclient,
                ISNULL(typ, '') AS Typ
            FROM attent
            ORDER BY id DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<PendingSlip>(sql);
        return rows.AsList();
    }

    public async Task<int> HoldSlipAsync(PendingSlip slip)
    {
        const string sql = """
            INSERT INTO attent (nmr_f, nmr_b, nmr_b2, nmr_b3, poste, occup, nclient, typ)
            VALUES (@NmrF, @NmrB, @NmrB2, @NmrB3, @Poste, @Occup, @Nclient, @Typ);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, slip);
    }

    public async Task DeletePendingSlipAsync(int id)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM attent WHERE id = @id;", new { id });
    }
}
