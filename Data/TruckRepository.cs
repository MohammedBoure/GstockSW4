using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for trucks ([camion]) and truck ledger ([ccredit]).
/// </summary>
public sealed class TruckRepository
{
    public async Task<IReadOnlyList<Truck>> GetAllAsync(string? search = null)
    {
        const string sql = """
            SELECT
                idca AS Idca, ISNULL(matricule,'') AS Matricule, ISNULL(driver,'') AS Driver,
                ISNULL(seller,'') AS Seller, ISNULL(teld,'') AS Teld, ISNULL(tels,'') AS Tels,
                ISNULL(tel,'') AS Tel, ISNULL(rc,'') AS Rc, ISNULL(mf,'') AS Mf,
                ISNULL(ai,'') AS Ai, ISNULL(nb,0) AS Nb, ISNULL(mob1,'') AS Mob1,
                ISNULL(mob2,'') AS Mob2, ISNULL(adr2,'') AS Adr2, ISNULL(emailp,'') AS Emailp,
                ISNULL(emailw,'') AS Emailw, ISNULL(websit,'') AS Websit, ISNULL(compt,'') AS Compt,
                ISNULL(pic1,'') AS Pic1
            FROM camion
            WHERE (@search IS NULL OR @search = ''
                   OR driver LIKE '%' + @search + '%'
                   OR matricule LIKE '%' + @search + '%'
                   OR idca LIKE '%' + @search + '%'
                   OR seller LIKE '%' + @search + '%')
            ORDER BY idca;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<Truck>(sql, new { search = search?.Trim() });
        return rows.AsList();
    }

    public async Task<Truck?> GetByCodeAsync(string idca)
    {
        const string sql = """
            SELECT TOP 1
                idca AS Idca, ISNULL(matricule,'') AS Matricule, ISNULL(driver,'') AS Driver,
                ISNULL(seller,'') AS Seller, ISNULL(teld,'') AS Teld, ISNULL(tels,'') AS Tels,
                ISNULL(tel,'') AS Tel, ISNULL(rc,'') AS Rc, ISNULL(mf,'') AS Mf,
                ISNULL(ai,'') AS Ai, ISNULL(nb,0) AS Nb, ISNULL(mob1,'') AS Mob1,
                ISNULL(mob2,'') AS Mob2, ISNULL(adr2,'') AS Adr2, ISNULL(emailp,'') AS Emailp,
                ISNULL(emailw,'') AS Emailw, ISNULL(websit,'') AS Websit, ISNULL(compt,'') AS Compt,
                ISNULL(pic1,'') AS Pic1
            FROM camion
            WHERE idca = @idca;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Truck>(sql, new { idca = idca.Trim() });
    }

    public async Task<string> GetNextCodeAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var maxNum = await conn.ExecuteScalarAsync<int?>(
            "SELECT MAX(TRY_CAST(idca AS INT)) FROM camion;") ?? 0;
        return (maxNum + 1).ToString("D4");
    }

    public async Task AddAsync(Truck t, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            if (string.IsNullOrWhiteSpace(t.Idca))
            {
                var maxNum = await conn.ExecuteScalarAsync<int?>(
                    "SELECT MAX(TRY_CAST(idca AS INT)) FROM camion WITH (UPDLOCK, HOLDLOCK);", transaction: tx) ?? 0;
                t.Idca = (maxNum + 1).ToString("D4");
            }

            const string insertSql = """
                INSERT INTO camion (
                    idca, matricule, driver, seller, teld, tels, tel, rc, mf, ai,
                    nb, mob1, mob2, adr2, emailp, emailw, websit, compt, pic1
                )
                VALUES (
                    @Idca, @Matricule, @Driver, @Seller, @Teld, @Tels, @Tel, @Rc, @Mf, @Ai,
                    0, @Mob1, @Mob2, @Adr2, @Emailp, @Emailw, @Websit, @Compt, @Pic1
                );
                """;
            await conn.ExecuteAsync(insertSql, t, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Ajout camion : {t.Driver} ({t.Matricule})", Ref = t.Idca, Client = t.Driver, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(Truck t, string operatorName)
    {
        const string sql = """
            UPDATE camion
            SET matricule = @Matricule, driver = @Driver, seller = @Seller,
                teld = @Teld, tels = @Tels, tel = @Tel, rc = @Rc, mf = @Mf, ai = @Ai,
                mob1 = @Mob1, mob2 = @Mob2, adr2 = @Adr2, emailp = @Emailp,
                emailw = @Emailw, websit = @Websit, compt = @Compt, pic1 = @Pic1
            WHERE idca = @Idca;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync(sql, t);
        await conn.ExecuteAsync(
            "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Client, GETDATE(), @Tim);",
            new { User = operatorName, Op = $"Modification camion : {t.Driver} ({t.Matricule})", Ref = t.Idca, Client = t.Driver, Tim = DateTime.Now.ToString("HH:mm:ss") });
    }

    public async Task<bool> DeleteAsync(string idca, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var driver = await conn.ExecuteScalarAsync<string?>("SELECT driver FROM camion WHERE idca = @idca;", new { idca }, tx) ?? idca;
            await conn.ExecuteAsync("DELETE FROM ccredit WHERE idca = @idca;", new { idca }, tx);
            var affected = await conn.ExecuteAsync("DELETE FROM camion WHERE idca = @idca;", new { idca }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Client, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression camion : {driver}", Ref = idca, Client = driver, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
            return affected > 0;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<BalanceSummary> GetBalanceSummaryAsync(string idca)
    {
        const string sql = """
            SELECT
                ISNULL(SUM(ISNULL(mon, 0)), 0) AS Montant,
                ISNULL(SUM(ISNULL(res, 0)), 0) AS ManualCredit,
                ISNULL(SUM(ISNULL(ver, 0)), 0) AS Verse
            FROM ccredit
            WHERE idca = @idca;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstAsync<BalanceSummary>(sql, new { idca });
    }

    public async Task<IReadOnlyList<CreditMovement>> GetCreditsAsync(
        string idca,
        DateTime? from = null,
        DateTime? to = null,
        bool onlyPayments = false,
        bool onlyManualCredits = false)
    {
        const string sql = """
            SELECT
                idcr AS Idcr,
                ISNULL(idca, '') AS EntityCode,
                ISNULL(mon, 0) AS Mon,
                ISNULL(res, 0) AS Res,
                ISNULL(ver, 0) AS Ver,
                dat AS Dat,
                ISNULL(typ, '') AS Typ,
                ISNULL(tex, '') AS Tex,
                ISNULL(ref, '') AS Ref,
                ISNULL(paie, '') AS Paie,
                ISNULL(ecart, 0) AS Ecart
            FROM ccredit
            WHERE idca = @idca
              AND (@from IS NULL OR dat >= @from)
              AND (@to IS NULL OR dat <= @to)
              AND (@onlyPayments = 0 OR ISNULL(ver, 0) > 0)
              AND (@onlyManualCredits = 0 OR ISNULL(res, 0) > 0)
            ORDER BY idcr DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<CreditMovement>(sql, new
        {
            idca,
            from = from?.Date,
            to = to?.Date.AddDays(1).AddTicks(-1),
            onlyPayments = onlyPayments ? 1 : 0,
            onlyManualCredits = onlyManualCredits ? 1 : 0
        });
        return rows.AsList();
    }

    public async Task<int> AddPaymentAsync(string idca, decimal amount, string paie, string remark, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var tim = DateTime.Now.ToString("HH:mm:ss");
            var idcr = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO ccredit (mon, res, ver, dat, idca, ref, typ, tex, ecart, paie)
                VALUES (0, 0, @Ver, GETDATE(), @Idca, '', 'Versement', @Tex, 0, @Paie);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """,
                new { Ver = amount, Idca = idca, Tex = remark ?? string.Empty, Paie = paie ?? "Espèce" }, tx);

            await conn.ExecuteAsync(
                """
                INSERT INTO caisse (nm, typ, mon, dat, tex, ref, tim, ncaisse)
                VALUES (@User, 'Versement Camion', @Mon, GETDATE(), @Tex, @Ref, @Tim, @Ncaisse);
                """,
                new { User = operatorName, Mon = amount, Tex = remark ?? string.Empty, Ref = idca, Tim = tim, Ncaisse = GStockSW4.Services.Hardware.HardwareSettings.CurrentTerminalNumber }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Ref, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Versement camion {idca} : {amount:N2} DA", Ref = idca, Tim = tim }, tx);

            await tx.CommitAsync();
            return idcr;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<int> AddManualCreditAsync(string idca, decimal amount, string paie, string remark, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var tim = DateTime.Now.ToString("HH:mm:ss");
            var idcr = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO ccredit (mon, res, ver, dat, idca, ref, typ, tex, ecart, paie)
                VALUES (0, @Res, 0, GETDATE(), @Idca, '', 'Crédit', @Tex, 0, @Paie);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """,
                new { Res = amount, Idca = idca, Tex = remark ?? string.Empty, Paie = paie ?? string.Empty }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'CAMION', @Ref, @Ref, GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Crédit camion {idca} : {amount:N2} DA", Ref = idca, Tim = tim }, tx);

            await tx.CommitAsync();
            return idcr;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteCreditMovementAsync(int idcr, string idca)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM ccredit WHERE idcr = @idcr AND idca = @idca;", new { idcr, idca });
    }
}
