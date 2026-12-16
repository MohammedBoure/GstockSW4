using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Data;

/// <summary>
/// Thread-safe transactional sequential document numbering backed by [idnum].
/// </summary>
public static class DocumentNumberService
{
    public static async Task EnsureRowExistsAsync(SqlConnection conn, DbTransaction? tx = null)
    {
        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM idnum)
            INSERT INTO idnum (idf, idb, idc, ida, idr, idb2, idb3, nbf, nbb, nbp, nba, nbc, nbrf, nbrb, dat, dat2, dat3)
            VALUES (0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, GETDATE(), GETDATE(), GETDATE());
            """;
        await conn.ExecuteAsync(sql, transaction: tx);
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextSaleNumberAsync(
        SqlConnection conn, DbTransaction tx, string typ)
    {
        await EnsureRowExistsAsync(conn, tx);

        var (col, prefix) = (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "facture" => ("nbf", "FA"),
            "proforma" => ("nbp", "PF"),
            "avoire" => ("nba", "AV"),
            _ => ("nbb", "BL")
        };

        var sql = $"""
            UPDATE idnum
            SET idf = ISNULL(idf, 0) + 1,
                {col} = ISNULL({col}, 0) + 1;
            SELECT TOP 1 ISNULL({col}, 1) AS Seq FROM idnum;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"{prefix}-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   "SELECT COUNT(1) FROM facture WHERE nmr_f = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"{prefix}-{@ref}";
        }

        return (seq, @ref, nmr);
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextPurchaseNumberAsync(
        SqlConnection conn, DbTransaction tx, string typ)
    {
        await EnsureRowExistsAsync(conn, tx);

        var (col, prefix) = (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "facture" => ("nbrf", "FR"),
            "cmd" => ("nbc", "CM"),
            _ => ("nbrb", "BR")
        };

        var sql = $"""
            UPDATE idnum
            SET idr = ISNULL(idr, 0) + 1,
                {col} = ISNULL({col}, 0) + 1;
            SELECT TOP 1 ISNULL({col}, 1) AS Seq FROM idnum;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"{prefix}-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   "SELECT COUNT(1) FROM recu WHERE nmr_r = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"{prefix}-{@ref}";
        }

        return (seq, @ref, nmr);
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextPosNumberAsync(
        SqlConnection conn, DbTransaction tx, int station = 1)
    {
        await EnsureRowExistsAsync(conn, tx);

        var (col, tbl, prefix) = station switch
        {
            2 => ("idb2", "bon2", "BC2"),
            3 => ("idb3", "bon3", "BC3"),
            _ => ("idb", "bon", "BC")
        };

        var sql = $"""
            UPDATE idnum SET {col} = ISNULL({col}, 0) + 1;
            SELECT TOP 1 ISNULL({col}, 1) FROM idnum;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"{prefix}-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   $"SELECT COUNT(1) FROM {tbl} WHERE nmr_f = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"{prefix}-{@ref}";
        }

        return (seq, @ref, nmr);
    }

    public static async Task<string> PreviewNextSaleRefAsync(string typ = "bon")
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await EnsureRowExistsAsync(conn);
        var col = (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "facture" => "nbf",
            "proforma" => "nbp",
            "avoire" => "nba",
            _ => "nbb"
        };
        var seq = (await conn.ExecuteScalarAsync<int?>($"SELECT TOP 1 ISNULL({col}, 0) + 1 FROM idnum;")) ?? 1;
        return $"{seq:D4}/{DateTime.Now:yy}";
    }

    public static async Task<string> PreviewNextPurchaseRefAsync(string typ = "bon")
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await EnsureRowExistsAsync(conn);
        var col = (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "facture" => "nbrf",
            "cmd" => "nbc",
            _ => "nbrb"
        };
        var seq = (await conn.ExecuteScalarAsync<int?>($"SELECT TOP 1 ISNULL({col}, 0) + 1 FROM idnum;")) ?? 1;
        return $"{seq:D4}/{DateTime.Now:yy}";
    }

    public static async Task<string> PreviewNextPosRefAsync(int station = 1)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await EnsureRowExistsAsync(conn);
        var col = station switch { 2 => "idb2", 3 => "idb3", _ => "idb" };
        var seq = (await conn.ExecuteScalarAsync<int?>($"SELECT TOP 1 ISNULL({col}, 0) + 1 FROM idnum;")) ?? 1;
        return $"{seq:D4}/{DateTime.Now:yy}";
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextTruckLoadingNumberAsync(
        SqlConnection conn, DbTransaction tx)
    {
        await EnsureRowExistsAsync(conn, tx);

        const string sql = """
            UPDATE idnum SET idc = ISNULL(idc, 0) + 1;
            SELECT TOP 1 ISNULL(idc, 1) FROM idnum;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"FC-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   "SELECT COUNT(1) FROM facturec WHERE nmr_fc = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"FC-{@ref}";
        }

        return (seq, @ref, nmr);
    }

    public static async Task<string> PreviewNextTruckLoadingRefAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await EnsureRowExistsAsync(conn);
        var seq = (await conn.ExecuteScalarAsync<int?>("SELECT TOP 1 ISNULL(idc, 0) + 1 FROM idnum;")) ?? 1;
        return $"{seq:D4}/{DateTime.Now:yy}";
    }
}
