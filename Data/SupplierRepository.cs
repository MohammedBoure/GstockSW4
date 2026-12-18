using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for suppliers ([fournisseur]) and supplier ledger ([fcredit]).
/// </summary>
public sealed class SupplierRepository
{
    public async Task<IReadOnlyList<Supplier>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT
                nfour AS Nfour, ISNULL(raison,'') AS Raison, ISNULL(adr,'') AS Adr,
                ISNULL(tel,'') AS Tel, ISNULL(rc,'') AS Rc, ISNULL(mf,'') AS Mf,
                ISNULL(ai,'') AS Ai, ISNULL(nis,'') AS Nis, ISNULL(stt,'') AS Stt,
                ISNULL(mob1,'') AS Mob1, ISNULL(mob2,'') AS Mob2, ISNULL(adr2,'') AS Adr2,
                ISNULL(emailp,'') AS Emailp, ISNULL(emailw,'') AS Emailw, ISNULL(websit,'') AS Websit,
                ISNULL(compt,'') AS Compt, ISNULL(fax,'') AS Fax, ISNULL(bnq,'') AS Bnq,
                ISNULL(typbnq,'') AS Typbnq, ISNULL(act,'') AS Act, ISNULL(pic1,'') AS Pic1,
                ISNULL(ver,0) AS Ver, ISNULL(res,0) AS Res, ISNULL(mon,0) AS Mon,
                ISNULL(nf,0) AS Nf, ISNULL(nb,0) AS Nb, ISNULL(nr,0) AS Nr
            FROM fournisseur
            WHERE (@search IS NULL OR @search = ''
                   OR raison LIKE '%' + @search + '%'
                   OR nfour LIKE '%' + @search + '%'
                   OR tel LIKE '%' + @search + '%'
                   OR mob1 LIKE '%' + @search + '%')
            ORDER BY nfour;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<Supplier>(sql, new { search = search?.Trim() });
        return rows.AsList();
    }

    public async Task<Supplier?> GetByCodeAsync(string nfour)
    {
        const string sql = """
            SELECT TOP 1
                nfour AS Nfour, ISNULL(raison,'') AS Raison, ISNULL(adr,'') AS Adr,
                ISNULL(tel,'') AS Tel, ISNULL(rc,'') AS Rc, ISNULL(mf,'') AS Mf,
                ISNULL(ai,'') AS Ai, ISNULL(nis,'') AS Nis, ISNULL(stt,'') AS Stt,
                ISNULL(mob1,'') AS Mob1, ISNULL(mob2,'') AS Mob2, ISNULL(adr2,'') AS Adr2,
                ISNULL(emailp,'') AS Emailp, ISNULL(emailw,'') AS Emailw, ISNULL(websit,'') AS Websit,
                ISNULL(compt,'') AS Compt, ISNULL(fax,'') AS Fax, ISNULL(bnq,'') AS Bnq,
                ISNULL(typbnq,'') AS Typbnq, ISNULL(act,'') AS Act, ISNULL(pic1,'') AS Pic1,
                ISNULL(ver,0) AS Ver, ISNULL(res,0) AS Res, ISNULL(mon,0) AS Mon,
                ISNULL(nf,0) AS Nf, ISNULL(nb,0) AS Nb, ISNULL(nr,0) AS Nr
            FROM fournisseur
            WHERE nfour = @nfour;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Supplier>(sql, new { nfour = nfour.Trim() });
    }

    public async Task<string> GetNextCodeAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var maxNum = await conn.ExecuteScalarAsync<int?>(
            "SELECT MAX(TRY_CAST(nfour AS INT)) FROM fournisseur;") ?? 0;
        return (maxNum + 1).ToString("D4");
    }

    public async Task AddAsync(Supplier s, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            if (string.IsNullOrWhiteSpace(s.Nfour))
            {
                var maxNum = await conn.ExecuteScalarAsync<int?>(
                    "SELECT MAX(TRY_CAST(nfour AS INT)) FROM fournisseur WITH (UPDLOCK, HOLDLOCK);", transaction: tx) ?? 0;
                s.Nfour = (maxNum + 1).ToString("D4");
            }

            const string insertSql = """
                INSERT INTO fournisseur (
                    nfour, raison, adr, tel, rc, mf, ai, nis, stt,
                    mob1, mob2, adr2, emailp, emailw, websit, compt, fax, bnq, typbnq, act, pic1,
                    ver, res, mon, nf, nb, nr
                )
                VALUES (
                    @Nfour, @Raison, @Adr, @Tel, @Rc, @Mf, @Ai, @Nis, @Stt,
                    @Mob1, @Mob2, @Adr2, @Emailp, @Emailw, @Websit, @Compt, @Fax, @Bnq, @Typbnq, @Act, @Pic1,
                    0, 0, 0, 0, 0, 0
                );
                """;
            await conn.ExecuteAsync(insertSql, s, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FOURNISSEUR', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Ajout fournisseur : {s.Raison}", Ref = s.Nfour, Client = s.Raison, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(Supplier s, string operatorName)
    {
        const string sql = """
            UPDATE fournisseur
            SET raison = @Raison, adr = @Adr, tel = @Tel, rc = @Rc, mf = @Mf, ai = @Ai,
                nis = @Nis, stt = @Stt, mob1 = @Mob1, mob2 = @Mob2, adr2 = @Adr2,
                emailp = @Emailp, emailw = @Emailw, websit = @Websit, compt = @Compt,
                fax = @Fax, bnq = @Bnq, typbnq = @Typbnq, act = @Act, pic1 = @Pic1
            WHERE nfour = @Nfour;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync(sql, s);
        await conn.ExecuteAsync(
            "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FOURNISSEUR', @Ref, @Client, GETDATE(), @Tim);",
            new { User = operatorName, Op = $"Modification fournisseur : {s.Raison}", Ref = s.Nfour, Client = s.Raison, Tim = DateTime.Now.ToString("HH:mm:ss") });
    }

    public async Task<bool> DeleteAsync(string nfour, string operatorName)
    {
        if (nfour == "0001") return false;

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var raison = await conn.ExecuteScalarAsync<string?>("SELECT raison FROM fournisseur WHERE nfour = @nfour;", new { nfour }, tx) ?? nfour;
            await conn.ExecuteAsync("DELETE FROM fcredit WHERE nfour = @nfour;", new { nfour }, tx);
            var affected = await conn.ExecuteAsync("DELETE FROM fournisseur WHERE nfour = @nfour;", new { nfour }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FOURNISSEUR', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression fournisseur : {raison}", Ref = nfour, Client = raison, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
            return affected > 0;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<BalanceSummary> GetBalanceSummaryAsync(string nfour)
    {
        const string sql = """
            SELECT
                ISNULL(SUM(ISNULL(mon, 0)), 0) AS Montant,
                ISNULL(SUM(ISNULL(res, 0)), 0) AS ManualCredit,
                ISNULL(SUM(ISNULL(ver, 0)), 0) AS Verse
            FROM fcredit
            WHERE nfour = @nfour;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstAsync<BalanceSummary>(sql, new { nfour });
    }

    public async Task<IReadOnlyList<CreditMovement>> GetCreditsAsync(
        string nfour,
        DateTime? from = null,
        DateTime? to = null,
        bool onlyPayments = false,
        bool onlyManualCredits = false)
    {
        const string sql = """
            SELECT
                idcr AS Idcr,
                ISNULL(nfour, '') AS EntityCode,
                ISNULL(mon, 0) AS Mon,
                ISNULL(res, 0) AS Res,
                ISNULL(ver, 0) AS Ver,
                dat AS Dat,
                ISNULL(tim, '') AS Tim,
                ISNULL(typ, '') AS Typ,
                ISNULL(tex, '') AS Tex,
                ISNULL(ref, '') AS Ref,
                ISNULL(paie, '') AS Paie
            FROM fcredit
            WHERE nfour = @nfour
              AND (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat <= @to)
              AND (@onlyPayments = 0 OR ISNULL(ver, 0) > 0)
              AND (@onlyManualCredits = 0 OR ISNULL(res, 0) > 0)
            ORDER BY idcr DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<CreditMovement>(sql, new
        {
            nfour,
            from = from?.Date,
            to = to?.Date.AddDays(1).AddTicks(-1),
            onlyPayments = onlyPayments ? 1 : 0,
            onlyManualCredits = onlyManualCredits ? 1 : 0
        });
        return rows.AsList();
    }

    public async Task<int> AddPaymentAsync(string nfour, decimal amount, string paie, string remark, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var tim = DateTime.Now.ToString("HH:mm:ss");
            var idcr = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO fcredit (mon, res, ver, dat, nfour, ref, typ, tex, tim, paie)
                VALUES (0, 0, @Ver, GETDATE(), @Nfour, '', 'Versement', @Tex, @Tim, @Paie);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """,
                new { Ver = amount, Nfour = nfour, Tex = remark ?? string.Empty, Tim = tim, Paie = paie ?? "Espèce" }, tx);

            await conn.ExecuteAsync(
                """
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, ncaisse)
                VALUES (@User, 'Versement Fournisseur', @Mon, GETDATE(), @Tex, @Ref, @Tim, @Ncaisse);
                """,
                new { User = operatorName, Mon = -amount, Tex = remark ?? string.Empty, Ref = nfour, Tim = tim, Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber }, tx);

            await SyncSupplierTotalsAsync(conn, tx, nfour);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FOURNISSEUR', @Ref, @Ref, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Versement fournisseur {nfour} : {amount:N2} DA", Ref = nfour, Tim = tim }, tx);

            await tx.CommitAsync();
            return idcr;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<int> AddManualCreditAsync(string nfour, decimal amount, string paie, string remark, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var tim = DateTime.Now.ToString("HH:mm:ss");
            var idcr = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO fcredit (mon, res, ver, dat, nfour, ref, typ, tex, tim, paie)
                VALUES (0, @Res, 0, GETDATE(), @Nfour, '', 'Crédit', @Tex, @Tim, @Paie);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """,
                new { Res = amount, Nfour = nfour, Tex = remark ?? string.Empty, Tim = tim, Paie = paie ?? string.Empty }, tx);

            await SyncSupplierTotalsAsync(conn, tx, nfour);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'FOURNISSEUR', @Ref, @Ref, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Crédit fournisseur {nfour} : {amount:N2} DA", Ref = nfour, Tim = tim }, tx);

            await tx.CommitAsync();
            return idcr;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteCreditMovementAsync(int idcr, string nfour)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await conn.ExecuteAsync("DELETE FROM fcredit WHERE idcr = @idcr AND nfour = @nfour;", new { idcr, nfour }, tx);
            await SyncSupplierTotalsAsync(conn, tx, nfour);
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task SyncSupplierTotalsAsync(Microsoft.Data.SqlClient.SqlConnection conn, System.Data.Common.DbTransaction tx, string nfour)
    {
        await conn.ExecuteAsync(
            """
            UPDATE fournisseur
            SET mon = ISNULL((SELECT SUM(ISNULL(mon,0)) FROM fcredit WHERE nfour = @nfour), 0),
                ver = ISNULL((SELECT SUM(ISNULL(ver,0)) FROM fcredit WHERE nfour = @nfour), 0),
                res = ISNULL((SELECT SUM(ISNULL(mon,0) + ISNULL(res,0) - ISNULL(ver,0)) FROM fcredit WHERE nfour = @nfour), 0)
            WHERE nfour = @nfour;
            """,
            new { nfour }, tx);
    }
}
