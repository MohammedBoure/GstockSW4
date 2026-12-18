using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for products ([product]), secondary barcodes ([pref]),
/// price history ([prodhis]), creation log ([hisprod]), and stock valuation.
/// </summary>
public sealed class ProductRepository
{
    private const string SelectColumns = """
        idp AS Idp,
        ISNULL(idref, '') AS Idref,
        ISNULL(desi, '') AS Desi,
        ISNULL(desiar, '') AS Desiar,
        ISNULL(typ, '') AS Typ,
        ISNULL(mar, '') AS Mar,
        ISNULL(fam2, '') AS Fam2,
        ISNULL(grou, '') AS Grou,
        ISNULL(pa, 0) AS Pa,
        ISNULL(pu, 0) AS Pu,
        ISNULL(pch, 0) AS Pch,
        ISNULL(ps, 0) AS Ps,
        ISNULL(ptv, 0) AS Ptv,
        ISNULL(qt, 0) AS Qt,
        ISNULL(u, 0) AS U,
        ISNULL(qu, 1) AS Qu,
        ISNULL(barcod, '') AS Barcod,
        ISNULL(refa, '') AS Refa,
        ISNULL(alert, 1) AS Alert,
        ISNULL(alertyn, 'N') AS Alertyn,
        ISNULL(mesu, 'Pcs') AS Mesu,
        ISNULL(mc, 0) AS Mc,
        ISNULL(disp, '1') AS Disp,
        ISNULL(minus, '0') AS Minus,
        ISNULL(destocker, '1') AS Destocker,
        ISNULL(exp, '0') AS Exp,
        datexp AS Datexp,
        ISNULL(pat, 'pdct.png') AS Pat,
        ISNULL(rev, '') AS Rev,
        ISNULL(num, 0) AS Num
        """;

    public async Task<IReadOnlyList<Product>> GetAllAsync(string? search = null, string? barcode = null)
    {
        var sql = $"""
            SELECT {SelectColumns}
            FROM product
            WHERE idp > 0
              AND (@search IS NULL OR @search = ''
                   OR desi LIKE '%' + @search + '%'
                   OR idref LIKE '%' + @search + '%'
                   OR barcod LIKE '%' + @search + '%'
                   OR refa LIKE '%' + @search + '%')
              AND (@barcode IS NULL OR @barcode = ''
                   OR barcod LIKE '%' + @barcode + '%'
                   OR EXISTS (SELECT 1 FROM pref WHERE pref.idref = product.idref AND pref.codeb LIKE '%' + @barcode + '%'))
            ORDER BY idp DESC;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<Product>(sql, new
        {
            search = search?.Trim(),
            barcode = barcode?.Trim()
        });
        return rows.AsList();
    }

    public async Task<Product?> GetByRefAsync(string idref)
    {
        var sql = $"SELECT TOP 1 {SelectColumns} FROM product WHERE idref = @idref AND idp > 0;";
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Product>(sql, new { idref = idref.Trim() });
    }

    public async Task<Product?> GetByBarcodeAsync(string barcode)
    {
        var clean = (barcode ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(clean)) return null;

        var sql = $"""
            SELECT TOP 1 {SelectColumns}
            FROM product
            WHERE idp > 0
              AND (barcod = @bc OR idref IN (SELECT idref FROM pref WHERE codeb = @bc));
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Product>(sql, new { bc = clean });
    }

    public async Task<(double NextIdp, string NextRef)> GetNextIdpAndRefAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var maxIdp = await conn.ExecuteScalarAsync<double?>("SELECT MAX(idp) FROM product WHERE idp > 0;") ?? 0;
        var nextIdp = Math.Floor(maxIdp) + 1;
        return (nextIdp, ((int)nextIdp).ToString("D4"));
    }

    public async Task<bool> ReferenceExistsAsync(string idref, double? excludeIdp = null)
    {
        const string sql = """
            SELECT COUNT(1) FROM product
            WHERE idp > 0 AND idref = @idref AND (@excludeIdp IS NULL OR idp <> @excludeIdp);
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new { idref = idref.Trim(), excludeIdp }) > 0;
    }

    public async Task AddAsync(Product p, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            if (p.Idp <= 0)
            {
                var maxIdp = await conn.ExecuteScalarAsync<double?>("SELECT MAX(idp) FROM product WITH (UPDLOCK, HOLDLOCK) WHERE idp > 0;", transaction: tx) ?? 0;
                p.Idp = Math.Floor(maxIdp) + 1;
            }
            if (string.IsNullOrWhiteSpace(p.Idref))
                p.Idref = ((int)p.Idp).ToString("D4");
            if (p.Qu <= 0) p.Qu = 1;
            NormalizeFlags(p);

            const string insertProductSql = """
                INSERT INTO product (
                    idp, idref, desi, desiar, typ, mar, fam2, grou,
                    pa, pu, pch, ps, ptv, qt, u, qu,
                    barcod, refa, alert, alertyn, mesu, mc,
                    disp, minus, destocker, exp, datexp, pat, rev, num, daye, tim
                )
                VALUES (
                    @Idp, @Idref, @Desi, @Desiar, @Typ, @Mar, @Fam2, @Grou,
                    @Pa, @Pu, @Pch, @Ps, @Ptv, @Qt, @U, @Qu,
                    @Barcod, @Refa, @Alert, @Alertyn, @Mesu, @Mc,
                    @Disp, @Minus, @Destocker, @Exp, @Datexp, @Pat, @Rev, @Num, GETDATE(), @Tim
                );
                """;
            await conn.ExecuteAsync(insertProductSql, new
            {
                p.Idp, p.Idref, p.Desi, p.Desiar, p.Typ, p.Mar, p.Fam2, p.Grou,
                p.Pa, p.Pu, p.Pch, p.Ps, p.Ptv, p.Qt, p.U, p.Qu,
                p.Barcod, p.Refa, p.Alert, p.Alertyn, p.Mesu, p.Mc,
                p.Disp, p.Minus, p.Destocker, p.Exp, p.Datexp, p.Pat, p.Rev, p.Num,
                Tim = DateTime.Now.ToString("HH:mm:ss")
            }, tx);

            if (!string.IsNullOrWhiteSpace(p.Barcod))
            {
                await conn.ExecuteAsync(
                    "INSERT INTO pref (idref, codeb, main) VALUES (@Idref, @Codeb, '1');",
                    new { p.Idref, Codeb = p.Barcod.Trim() }, tx);
            }

            await conn.ExecuteAsync(
                "INSERT INTO hisprod (idref, dayin, timin, nomin) VALUES (@Idref, GETDATE(), @Tim, @User);",
                new { p.Idref, Tim = DateTime.Now.ToString("HH:mm:ss"), User = operatorName }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'PRODUIT', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Ajout produit : {p.Desi}", Ref = p.Idref, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(Product p, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var oldPa = await conn.ExecuteScalarAsync<decimal?>(
                "SELECT TOP 1 ISNULL(pa, 0) FROM product WHERE idref = @Idref AND idp > 0;",
                new { p.Idref }, tx);

            if (p.Qu <= 0) p.Qu = 1;
            NormalizeFlags(p);
            const string updateSql = """
                UPDATE product
                SET desi = @Desi,
                    desiar = @Desiar,
                    typ = @Typ,
                    mar = @Mar,
                    fam2 = @Fam2,
                    grou = @Grou,
                    pa = @Pa,
                    pu = @Pu,
                    pch = @Pch,
                    ps = @Ps,
                    ptv = @Ptv,
                    qt = @Qt,
                    u = @U,
                    qu = @Qu,
                    barcod = @Barcod,
                    refa = @Refa,
                    alert = @Alert,
                    alertyn = @Alertyn,
                    mesu = @Mesu,
                    mc = @Mc,
                    disp = @Disp,
                    minus = @Minus,
                    destocker = @Destocker,
                    exp = @Exp,
                    datexp = @Datexp,
                    pat = @Pat,
                    rev = @Rev
                WHERE idref = @Idref AND idp > 0;
                """;
            await conn.ExecuteAsync(updateSql, p, tx);

            if (oldPa.HasValue && oldPa.Value != p.Pa)
            {
                await conn.ExecuteAsync(
                    "INSERT INTO prodhis (idref, nmr_r, qtr, qtt, oldp, newp, dat, tim) VALUES (@Idref, 'MODIF', 0, @Qtt, @Oldp, @Newp, GETDATE(), @Tim);",
                    new { p.Idref, Qtt = p.Qt, Oldp = oldPa.Value, Newp = p.Pa, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);
            }

            if (!string.IsNullOrWhiteSpace(p.Barcod))
            {
                var updatedMain = await conn.ExecuteAsync(
                    "UPDATE pref SET codeb = @Codeb WHERE idref = @Idref AND main = '1';",
                    new { p.Idref, Codeb = p.Barcod.Trim() }, tx);
                if (updatedMain == 0)
                {
                    await conn.ExecuteAsync(
                        "INSERT INTO pref (idref, codeb, main) VALUES (@Idref, @Codeb, '1');",
                        new { p.Idref, Codeb = p.Barcod.Trim() }, tx);
                }
            }

            await conn.ExecuteAsync(
                "UPDATE hisprod SET day_e = GETDATE(), tim_e = @Tim, nom_e = @User WHERE idref = @Idref;",
                new { p.Idref, Tim = DateTime.Now.ToString("HH:mm:ss"), User = operatorName }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'PRODUIT', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Modification produit : {p.Desi}", Ref = p.Idref, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(string idref, string operatorName)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            var desi = await conn.ExecuteScalarAsync<string?>("SELECT TOP 1 desi FROM product WHERE idref = @idref AND idp > 0;", new { idref }, tx) ?? idref;
            await conn.ExecuteAsync("DELETE FROM pref WHERE idref = @idref;", new { idref }, tx);
            await conn.ExecuteAsync("DELETE FROM hisprod WHERE idref = @idref;", new { idref }, tx);
            await conn.ExecuteAsync("DELETE FROM prodhis WHERE idref = @idref;", new { idref }, tx);
            await conn.ExecuteAsync("DELETE FROM product WHERE idref = @idref AND idp > 0;", new { idref }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES (@User, @Op, 'PRODUIT', @Ref, '', GETDATE(), @Tim);",
                new { User = operatorName, Op = $"Suppression produit : {desi}", Ref = idref, Tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IReadOnlyList<ProductBarcode>> GetBarcodesAsync(string idref)
    {
        const string sql = "SELECT id AS Id, ISNULL(idref,'') AS Idref, ISNULL(codeb,'') AS Codeb, ISNULL(main,'0') AS Main FROM pref WHERE idref = @idref ORDER BY main DESC, id ASC;";
        await using var conn = SqlConnectionFactory.CreateConnection();
        var rows = await conn.QueryAsync<ProductBarcode>(sql, new { idref });
        return rows.AsList();
    }

    public async Task AddBarcodeAsync(string idref, string codeb)
    {
        var clean = (codeb ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(clean)) return;

        await using var conn = SqlConnectionFactory.CreateConnection();
        var exists = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM pref WHERE idref = @idref AND codeb = @codeb;", new { idref, codeb = clean });
        if (exists > 0) return;

        await conn.ExecuteAsync("INSERT INTO pref (idref, codeb, main) VALUES (@idref, @codeb, '0');", new { idref, codeb = clean });
    }

    public async Task DeleteBarcodeAsync(int id)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM pref WHERE id = @id;", new { id });
    }

    public async Task<StockValuation> GetStockValuationAsync()
    {
        const string sql = """
            SELECT
                COUNT(*) AS ProductCount,
                ISNULL(SUM(CAST(ISNULL(pa, 0) AS DECIMAL(18, 4)) * (CAST(ISNULL(qt, 0) AS DECIMAL(18, 4)) + CAST(ISNULL(u, 0) AS DECIMAL(18, 4)) / NULLIF(CASE WHEN ISNULL(qu, 1) <= 0 THEN 1 ELSE qu END, 0))), 0) AS TotalAchat,
                ISNULL(SUM(CAST(ISNULL(pu, 0) AS DECIMAL(18, 4)) * (CAST(ISNULL(qt, 0) AS DECIMAL(18, 4)) + CAST(ISNULL(u, 0) AS DECIMAL(18, 4)) / NULLIF(CASE WHEN ISNULL(qu, 1) <= 0 THEN 1 ELSE qu END, 0))), 0) AS TotalGros,
                ISNULL(SUM(CAST(ISNULL(pch, 0) AS DECIMAL(18, 4)) * (CAST(ISNULL(qt, 0) AS DECIMAL(18, 4)) + CAST(ISNULL(u, 0) AS DECIMAL(18, 4)) / NULLIF(CASE WHEN ISNULL(qu, 1) <= 0 THEN 1 ELSE qu END, 0))), 0) AS TotalDetail
            FROM product
            WHERE idp > 0;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstAsync<StockValuation>(sql);
    }

    private static void NormalizeFlags(Product p)
    {
        p.Alertyn = NormalizeFlag(p.Alertyn, "O", "N");
        p.Disp = NormalizeFlag(p.Disp, "1", "0");
        p.Minus = NormalizeFlag(p.Minus, "1", "0");
        p.Destocker = NormalizeFlag(p.Destocker, "1", "0");
        p.Exp = NormalizeFlag(p.Exp, "1", "0");
    }

    private static string NormalizeFlag(string? value, string yesVal, string noVal)
    {
        var v = (value ?? string.Empty).Trim().ToUpperInvariant();
        return v is "1" or "O" or "OUI" or "Y" or "YES" or "TRUE" ? yesVal : noVal;
    }
}
