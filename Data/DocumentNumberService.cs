using System.Data;
using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Data;

/// <summary>
/// Concurrency-safe transactional sequential document numbering backed by [idnum] and [pos_station_seq],
/// protected by SQL application locks (sp_getapplock) and UPDLOCK/HOLDLOCK hints.
/// </summary>
public static class DocumentNumberService
{
    public static async Task AcquireLockAsync(SqlConnection conn, DbTransaction tx, string resourceName)
    {
        var p = new DynamicParameters();
        p.Add("@Resource", resourceName, DbType.String, size: 255);
        p.Add("@LockMode", "Exclusive", DbType.String, size: 32);
        p.Add("@LockOwner", "Transaction", DbType.String, size: 32);
        p.Add("@LockTimeout", 15000, DbType.Int32);
        p.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

        await conn.ExecuteAsync(
            "sp_getapplock",
            p,
            transaction: tx,
            commandType: CommandType.StoredProcedure);

        var result = p.Get<int>("@Result");
        if (result < 0)
            throw new TimeoutException($"Impossible d'obtenir le verrou séquentiel SQL '{resourceName}' (code {result}).");
    }

    public static async Task EnsureRowExistsAsync(SqlConnection conn, DbTransaction? tx = null)
    {
        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM idnum WITH (UPDLOCK, HOLDLOCK))
            INSERT INTO idnum (idf, idb, idc, ida, idr, idb2, idb3, nbf, nbb, nbp, nba, nbc, nbrf, nbrb, dat, dat2, dat3)
            VALUES (0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, GETDATE(), GETDATE(), GETDATE());
            """;
        await conn.ExecuteAsync(sql, transaction: tx);
    }

    public static async Task EnsurePosStationSeqTableAsync(SqlConnection conn, DbTransaction? tx = null)
    {
        const string sql = """
            IF OBJECT_ID(N'dbo.pos_station_seq', N'U') IS NULL
            CREATE TABLE dbo.pos_station_seq (
                station INT NOT NULL PRIMARY KEY,
                last_seq INT NOT NULL DEFAULT 0
            );
            """;
        await conn.ExecuteAsync(sql, transaction: tx);
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextSaleNumberAsync(
        SqlConnection conn, DbTransaction tx, string typ)
    {
        await AcquireLockAsync(conn, tx, $"GStockSW4.Seq.Sale.{typ?.Trim().ToLowerInvariant()}");
        await EnsureRowExistsAsync(conn, tx);

        var (col, prefix) = (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "facture" => ("nbf", "FA"),
            "proforma" => ("nbp", "PF"),
            "avoire" => ("nba", "AV"),
            _ => ("nbb", "BL")
        };

        var sql = $"""
            DECLARE @out TABLE (Seq INT);
            UPDATE idnum WITH (UPDLOCK, HOLDLOCK)
            SET idf = ISNULL(idf, 0) + 1,
                {col} = ISNULL({col}, 0) + 1
            OUTPUT INSERTED.{col} INTO @out;
            SELECT TOP 1 Seq FROM @out;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"{prefix}-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   "SELECT COUNT(1) FROM facture WITH (UPDLOCK, HOLDLOCK) WHERE nmr_f = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"{prefix}-{@ref}";
        }

        await conn.ExecuteAsync(
            $"UPDATE idnum WITH (UPDLOCK, HOLDLOCK) SET {col} = CASE WHEN ISNULL({col}, 0) < @seq THEN @seq ELSE {col} END;",
            new { seq }, tx);

        return (seq, @ref, nmr);
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextPurchaseNumberAsync(
        SqlConnection conn, DbTransaction tx, string typ)
    {
        await AcquireLockAsync(conn, tx, $"GStockSW4.Seq.Purchase.{typ?.Trim().ToLowerInvariant()}");
        await EnsureRowExistsAsync(conn, tx);

        var (col, prefix) = (typ ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "facture" => ("nbrf", "FR"),
            "cmd" => ("nbc", "CM"),
            _ => ("nbrb", "BR")
        };

        var sql = $"""
            DECLARE @out TABLE (Seq INT);
            UPDATE idnum WITH (UPDLOCK, HOLDLOCK)
            SET idr = ISNULL(idr, 0) + 1,
                {col} = ISNULL({col}, 0) + 1
            OUTPUT INSERTED.{col} INTO @out;
            SELECT TOP 1 Seq FROM @out;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"{prefix}-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   "SELECT COUNT(1) FROM recu WITH (UPDLOCK, HOLDLOCK) WHERE nmr_r = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"{prefix}-{@ref}";
        }

        await conn.ExecuteAsync(
            $"UPDATE idnum WITH (UPDLOCK, HOLDLOCK) SET {col} = CASE WHEN ISNULL({col}, 0) < @seq THEN @seq ELSE {col} END;",
            new { seq }, tx);

        return (seq, @ref, nmr);
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextPosNumberAsync(
        SqlConnection conn, DbTransaction tx, int station = 1)
    {
        station = Math.Clamp(station, 1, 99);
        await AcquireLockAsync(conn, tx, $"GStockSW4.Seq.Pos.{station}");

        var yy = DateTime.Now.ToString("yy");
        int seq;
        string tbl;
        string prefix;

        if (station is 1 or 2 or 3)
        {
            await EnsureRowExistsAsync(conn, tx);
            (var col, tbl, prefix) = station switch
            {
                2 => ("idb2", "bon2", "BC2"),
                3 => ("idb3", "bon3", "BC3"),
                _ => ("idb", "bon", "BC")
            };

            var sql = $"""
                DECLARE @out TABLE (Seq INT);
                UPDATE idnum WITH (UPDLOCK, HOLDLOCK)
                SET {col} = ISNULL({col}, 0) + 1
                OUTPUT INSERTED.{col} INTO @out;
                SELECT TOP 1 Seq FROM @out;
                """;
            seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);

            var @ref = $"{seq:D4}/{yy}";
            var nmr = $"{prefix}-{@ref}";
            while (await conn.ExecuteScalarAsync<int>(
                       $"SELECT COUNT(1) FROM {tbl} WITH (UPDLOCK, HOLDLOCK) WHERE nmr_f = @nmr;", new { nmr }, tx) > 0)
            {
                seq++;
                @ref = $"{seq:D4}/{yy}";
                nmr = $"{prefix}-{@ref}";
            }

            await conn.ExecuteAsync(
                $"UPDATE idnum WITH (UPDLOCK, HOLDLOCK) SET {col} = CASE WHEN ISNULL({col}, 0) < @seq THEN @seq ELSE {col} END;",
                new { seq }, tx);

            return (seq, @ref, nmr);
        }
        else
        {
            // Stations 4..99 share [bon]/[comptoir] safely with globally unique prefix BC{station}- and isolated counter row
            await EnsurePosStationSeqTableAsync(conn, tx);
            tbl = "bon";
            prefix = $"BC{station}";

            const string seqSql = """
                IF NOT EXISTS (SELECT 1 FROM dbo.pos_station_seq WITH (UPDLOCK, HOLDLOCK) WHERE station = @station)
                    INSERT INTO dbo.pos_station_seq (station, last_seq) VALUES (@station, 0);
                DECLARE @out TABLE (Seq INT);
                UPDATE dbo.pos_station_seq WITH (UPDLOCK, HOLDLOCK)
                SET last_seq = last_seq + 1
                OUTPUT INSERTED.last_seq INTO @out
                WHERE station = @station;
                SELECT TOP 1 Seq FROM @out;
                """;
            seq = await conn.ExecuteScalarAsync<int>(seqSql, new { station }, tx);

            var @ref = $"{seq:D4}/{yy}";
            var nmr = $"{prefix}-{@ref}";
            while (await conn.ExecuteScalarAsync<int>(
                       $"SELECT COUNT(1) FROM {tbl} WITH (UPDLOCK, HOLDLOCK) WHERE nmr_f = @nmr;", new { nmr }, tx) > 0)
            {
                seq++;
                @ref = $"{seq:D4}/{yy}";
                nmr = $"{prefix}-{@ref}";
            }

            await conn.ExecuteAsync(
                "UPDATE dbo.pos_station_seq WITH (UPDLOCK, HOLDLOCK) SET last_seq = CASE WHEN last_seq < @seq THEN @seq ELSE last_seq END WHERE station = @station;",
                new { seq, station }, tx);

            return (seq, @ref, nmr);
        }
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
        station = Math.Clamp(station, 1, 99);
        await using var conn = SqlConnectionFactory.CreateConnection();
        if (station is 1 or 2 or 3)
        {
            await EnsureRowExistsAsync(conn);
            var col = station switch { 2 => "idb2", 3 => "idb3", _ => "idb" };
            var seq = (await conn.ExecuteScalarAsync<int?>($"SELECT TOP 1 ISNULL({col}, 0) + 1 FROM idnum;")) ?? 1;
            return $"{seq:D4}/{DateTime.Now:yy}";
        }
        await EnsurePosStationSeqTableAsync(conn);
        var stSeq = (await conn.ExecuteScalarAsync<int?>("SELECT ISNULL(last_seq, 0) + 1 FROM dbo.pos_station_seq WHERE station = @station;", new { station })) ?? 1;
        return $"{stSeq:D4}/{DateTime.Now:yy}";
    }

    public static async Task<(int Seq, string Ref, string Nmr)> NextTruckLoadingNumberAsync(
        SqlConnection conn, DbTransaction tx)
    {
        await AcquireLockAsync(conn, tx, "GStockSW4.Seq.TruckLoading");
        await EnsureRowExistsAsync(conn, tx);

        const string sql = """
            DECLARE @out TABLE (Seq INT);
            UPDATE idnum WITH (UPDLOCK, HOLDLOCK)
            SET idc = ISNULL(idc, 0) + 1
            OUTPUT INSERTED.idc INTO @out;
            SELECT TOP 1 Seq FROM @out;
            """;
        var seq = await conn.ExecuteScalarAsync<int>(sql, transaction: tx);
        var yy = DateTime.Now.ToString("yy");
        var @ref = $"{seq:D4}/{yy}";
        var nmr = $"FC-{@ref}";

        while (await conn.ExecuteScalarAsync<int>(
                   "SELECT COUNT(1) FROM facturec WITH (UPDLOCK, HOLDLOCK) WHERE nmr_fc = @nmr;", new { nmr }, tx) > 0)
        {
            seq++;
            @ref = $"{seq:D4}/{yy}";
            nmr = $"FC-{@ref}";
        }

        await conn.ExecuteAsync(
            "UPDATE idnum WITH (UPDLOCK, HOLDLOCK) SET idc = CASE WHEN ISNULL(idc, 0) < @seq THEN @seq ELSE idc END;",
            new { seq }, tx);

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
