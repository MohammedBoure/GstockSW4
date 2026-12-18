using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for customers ([client]), loyalty cards ([cartf]), and customer ledger ([credit]).
/// </summary>
public sealed class ClientRepository
{
    public async Task<IReadOnlyList<Client>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT
                nclient AS Nclient, ISNULL(raison,'') AS Raison, ISNULL(typ,'') AS Typ,
                ISNULL(adr,'') AS Adr, ISNULL(tel,'') AS Tel, ISNULL(rc,'') AS Rc,
                ISNULL(mf,'') AS Mf, ISNULL(ai,'') AS Ai, ISNULL(nis,'') AS Nis,
                ISNULL(stt,'') AS Stt, ISNULL(mob1,'') AS Mob1, ISNULL(mob2,'') AS Mob2,
                ISNULL(adr2,'') AS Adr2, ISNULL(emailp,'') AS Emailp, ISNULL(emailw,'') AS Emailw,
                ISNULL(websit,'') AS Websit, ISNULL(compt,'') AS Compt, ISNULL(fax,'') AS Fax,
                ISNULL(bnq,'') AS Bnq, ISNULL(typbnq,'') AS Typbnq, ISNULL(act,'') AS Act,
                ISNULL(pic1,'') AS Pic1, ISNULL(ver,0) AS Ver, ISNULL(res,0) AS Res,
                ISNULL(mon,0) AS Mon, ISNULL(nf,0) AS Nf, ISNULL(nb,0) AS Nb,
                ISNULL(nr,0) AS Nr, ISNULL(na,0) AS Na, ISNULL(np,0) AS Np, ISNULL(nc,0) AS Nc
            FROM client
            WHERE (@search IS NULL OR @search = ''
                   OR raison LIKE '%' + @search + '%'
                   OR nclient LIKE '%' + @search + '%'
                   OR tel LIKE '%' + @search + '%'
                   OR mob1 LIKE '%' + @search + '%')
            ORDER BY nclient;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<Client>(sql, new { search = search?.Trim() });
        return rows.AsList();
    }

    public async Task<Client?> GetByCodeAsync(string nclient)
    {
        const string sql = """
            SELECT TOP 1
                nclient AS Nclient, ISNULL(raison,'') AS Raison, ISNULL(typ,'') AS Typ,
                ISNULL(adr,'') AS Adr, ISNULL(tel,'') AS Tel, ISNULL(rc,'') AS Rc,
                ISNULL(mf,'') AS Mf, ISNULL(ai,'') AS Ai, ISNULL(nis,'') AS Nis,
                ISNULL(stt,'') AS Stt, ISNULL(mob1,'') AS Mob1, ISNULL(mob2,'') AS Mob2,
                ISNULL(adr2,'') AS Adr2, ISNULL(emailp,'') AS Emailp, ISNULL(emailw,'') AS Emailw,
                ISNULL(websit,'') AS Websit, ISNULL(compt,'') AS Compt, ISNULL(fax,'') AS Fax,
                ISNULL(bnq,'') AS Bnq, ISNULL(typbnq,'') AS Typbnq, ISNULL(act,'') AS Act,
                ISNULL(pic1,'') AS Pic1, ISNULL(ver,0) AS Ver, ISNULL(res,0) AS Res,
                ISNULL(mon,0) AS Mon, ISNULL(nf,0) AS Nf, ISNULL(nb,0) AS Nb,
                ISNULL(nr,0) AS Nr, ISNULL(na,0) AS Na, ISNULL(np,0) AS Np, ISNULL(nc,0) AS Nc
            FROM client
            WHERE nclient = @nclient;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Client>(sql, new { nclient = nclient.Trim() });
    }

    public async Task<string> GetNextCodeAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var maxNum = await conn.ExecuteScalarAsync<int?>(
            "SELECT MAX(TRY_CAST(nclient AS INT)) FROM client;") ?? 0;
        return (maxNum + 1).ToString("D4");
    }

    public async Task AddAsync(Client c, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            if (string.IsNullOrWhiteSpace(c.Nclient))
            {
                var maxNum = await conn.ExecuteScalarAsync<int?>(
                    "SELECT MAX(TRY_CAST(nclient AS INT)) FROM client WITH (UPDLOCK, HOLDLOCK);", transaction: tx) ?? 0;
                c.Nclient = (maxNum + 1).ToString("D4");
            }

            const string insertSql = """
                INSERT INTO client (
                    nclient, raison, typ, adr, tel, rc, mf, ai, nis, stt,
                    mob1, mob2, adr2, emailp, emailw, websit, compt, fax, bnq, typbnq, act, pic1,
                    ver, res, mon, nf, nb, nr, na, np, nc
                )
                VALUES (
                    @Nclient, @Raison, @Typ, @Adr, @Tel, @Rc, @Mf, @Ai, @Nis, @Stt,
                    @Mob1, @Mob2, @Adr2, @Emailp, @Emailw, @Websit, @Compt, @Fax, @Bnq, @Typbnq, @Act, @Pic1,
                    0, 0, 0, 0, 0, 0, 0, 0, 0
                );
                """;
            await conn.ExecuteAsync(insertSql, c, tx);

            await conn.ExecuteAsync(
                "INSERT INTO cartf (nclient, ncoun, nbr, nmon, mon, act) VALUES (@Nclient, 0, 0, 0, 0, 0);",
                new { c.Nclient }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CLIENT', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Ajout client : {c.Raison}", Ref = c.Nclient, Client = c.Raison, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(Client c, string operatorName)
    {
        const string sql = """
            UPDATE client
            SET raison = @Raison, typ = @Typ, adr = @Adr, tel = @Tel, rc = @Rc,
                mf = @Mf, ai = @Ai, nis = @Nis, stt = @Stt, mob1 = @Mob1, mob2 = @Mob2,
                adr2 = @Adr2, emailp = @Emailp, emailw = @Emailw, websit = @Websit,
                compt = @Compt, fax = @Fax, bnq = @Bnq, typbnq = @Typbnq, act = @Act, pic1 = @Pic1
            WHERE nclient = @Nclient;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync(sql, c);
        await conn.ExecuteAsync(
            "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CLIENT', @Ref, @Client, GETDATE(), @Tim);",
            new { User = operatorName, Op = $"Modification client : {c.Raison}", Ref = c.Nclient, Client = c.Raison, Tim = DateTime.Now.ToString("HH:mm:ss") });
    }

    public async Task<bool> DeleteAsync(string nclient, string operatorName)
    {
        if (nclient is "0001" or "0002") return false;

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var raison = await conn.ExecuteScalarAsync<string?>("SELECT raison FROM client WHERE nclient = @nclient;", new { nclient }, tx) ?? nclient;
            await conn.ExecuteAsync("DELETE FROM cartf WHERE nclient = @nclient;", new { nclient }, tx);
            await conn.ExecuteAsync("DELETE FROM credit WHERE nclient = @nclient;", new { nclient }, tx);
            var affected = await conn.ExecuteAsync("DELETE FROM client WHERE nclient = @nclient;", new { nclient }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CLIENT', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression client : {raison}", Ref = nclient, Client = raison, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
            return affected > 0;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<BalanceSummary> GetBalanceSummaryAsync(string nclient)
    {
        const string sql = """
            SELECT
                ISNULL(SUM(ISNULL(mon, 0)), 0) AS Montant,
                ISNULL(SUM(ISNULL(res, 0)), 0) AS ManualCredit,
                ISNULL(SUM(ISNULL(ver, 0)), 0) AS Verse
            FROM credit
            WHERE nclient = @nclient;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstAsync<BalanceSummary>(sql, new { nclient });
    }

    public async Task<IReadOnlyList<CreditMovement>> GetCreditsAsync(
        string nclient,
        DateTime? from = null,
        DateTime? to = null,
        bool onlyPayments = false,
        bool onlyManualCredits = false)
    {
        const string sql = """
            SELECT
                idcr AS Idcr,
                ISNULL(nclient, '') AS EntityCode,
                ISNULL(mon, 0) AS Mon,
                ISNULL(res, 0) AS Res,
                ISNULL(ver, 0) AS Ver,
                dat AS Dat,
                ISNULL(tim, '') AS Tim,
                ISNULL(typ, '') AS Typ,
                ISNULL(tex, '') AS Tex,
                ISNULL(ref, '') AS Ref,
                ISNULL(paie, '') AS Paie
            FROM credit
            WHERE nclient = @nclient
              AND (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat <= @to)
              AND (@onlyPayments = 0 OR ISNULL(ver, 0) > 0)
              AND (@onlyManualCredits = 0 OR ISNULL(res, 0) > 0)
            ORDER BY idcr DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<CreditMovement>(sql, new
        {
            nclient,
            from = from?.Date,
            to = to?.Date.AddDays(1).AddTicks(-1),
            onlyPayments = onlyPayments ? 1 : 0,
            onlyManualCredits = onlyManualCredits ? 1 : 0
        });
        return rows.AsList();
    }

    public async Task<int> AddPaymentAsync(string nclient, decimal amount, string paie, string remark, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var tim = DateTime.Now.ToString("HH:mm:ss");
            var idcr = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO credit (mon, res, ver, dat, nclient, ref, typ, tex, tim, paie)
                VALUES (0, 0, @Ver, GETDATE(), @Nclient, '', 'Versement', @Tex, @Tim, @Paie);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """,
                new { Ver = amount, Nclient = nclient, Tex = remark ?? string.Empty, Tim = tim, Paie = paie ?? "Espèce" }, tx);

            await conn.ExecuteAsync(
                """
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, ncaisse)
                VALUES (@User, 'Versement Client', @Mon, GETDATE(), @Tex, @Ref, @Tim, @Ncaisse);
                """,
                new { User = operatorName, Mon = amount, Tex = remark ?? string.Empty, Ref = nclient, Tim = tim, Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber }, tx);

            await SyncClientTotalsAsync(conn, tx, nclient);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CLIENT', @Ref, @Ref, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Versement client {nclient} : {amount:N2} DA", Ref = nclient, Tim = tim }, tx);

            await tx.CommitAsync();
            return idcr;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<int> AddManualCreditAsync(string nclient, decimal amount, string paie, string remark, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var tim = DateTime.Now.ToString("HH:mm:ss");
            var idcr = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO credit (mon, res, ver, dat, nclient, ref, typ, tex, tim, paie)
                VALUES (0, @Res, 0, GETDATE(), @Nclient, '', 'Crédit', @Tex, @Tim, @Paie);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """,
                new { Res = amount, Nclient = nclient, Tex = remark ?? string.Empty, Tim = tim, Paie = paie ?? string.Empty }, tx);

            await SyncClientTotalsAsync(conn, tx, nclient);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CLIENT', @Ref, @Ref, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Crédit client {nclient} : {amount:N2} DA", Ref = nclient, Tim = tim }, tx);

            await tx.CommitAsync();
            return idcr;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteCreditMovementAsync(int idcr, string nclient)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            await conn.ExecuteAsync("DELETE FROM credit WHERE idcr = @idcr AND nclient = @nclient;", new { idcr, nclient }, tx);
            await SyncClientTotalsAsync(conn, tx, nclient);
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task SyncClientTotalsAsync(Microsoft.Data.SqlClient.SqlConnection conn, System.Data.Common.DbTransaction tx, string nclient)
    {
        await conn.ExecuteAsync(
            """
            UPDATE client
            SET mon = ISNULL((SELECT SUM(ISNULL(mon,0)) FROM credit WHERE nclient = @nclient), 0),
                ver = ISNULL((SELECT SUM(ISNULL(ver,0)) FROM credit WHERE nclient = @nclient), 0),
                res = ISNULL((SELECT SUM(ISNULL(mon,0) + ISNULL(res,0) - ISNULL(ver,0)) FROM credit WHERE nclient = @nclient), 0)
            WHERE nclient = @nclient;
            """,
            new { nclient }, tx);
    }

    public async Task<IReadOnlyList<LoyaltyCardEntry>> GetLoyaltyCardsAsync(string nclient)
    {
        const string sql = """
            SELECT
                id AS Id,
                ISNULL(nclient, '') AS Nclient,
                ISNULL(ncoun, 0) AS Ncoun,
                ISNULL(nbr, 0) AS Nbr,
                ISNULL(nmon, 0) AS Nmon,
                ISNULL(mon, 0) AS Mon,
                ISNULL(dat, GETDATE()) AS Dat,
                ISNULL(tim, '') AS Tim,
                ISNULL(act, 0) AS Act
            FROM cartf
            WHERE nclient = @nclient
            ORDER BY id DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return (await conn.QueryAsync<LoyaltyCardEntry>(sql, new { nclient })).AsList();
    }

    public async Task SaveLoyaltyCardAsync(string nclient, decimal nmon, decimal mon, bool act)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var updated = await conn.ExecuteAsync(
            "UPDATE cartf SET nmon = @nmon, mon = @mon, act = @act, dat = GETDATE(), tim = @tim WHERE nclient = @nclient;",
            new { nclient, nmon, mon, act, tim = DateTime.Now.ToString("HH:mm:ss") });
        if (updated == 0)
        {
            await conn.ExecuteAsync(
                "INSERT INTO cartf (nclient, ncoun, nbr, nmon, mon, dat, tim, act) VALUES (@nclient, 1, 0, @nmon, @mon, GETDATE(), @tim, @act);",
                new { nclient, nmon, mon, act, tim = DateTime.Now.ToString("HH:mm:ss") });
        }
    }
}
