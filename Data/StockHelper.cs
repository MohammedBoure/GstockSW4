using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Data;

/// <summary>
/// Shared transactional stock quantity adjustment helper for [product].
/// </summary>
public static class StockHelper
{
    public static decimal EffectiveQty(double qt, double u, short qu)
    {
        var effQu = qu > 0 ? qu : (short)1;
        return (decimal)qt + (effQu > 1 ? (decimal)u / effQu : (decimal)u);
    }

    public static decimal ComputeLineAmount(decimal unitPrice, double q, double u, short qu, double remisePercent = 0)
    {
        var gross = unitPrice * EffectiveQty(q, u, qu);
        if (remisePercent > 0)
        {
            gross *= (decimal)(1.0 - remisePercent / 100.0);
        }
        return Math.Round(gross, 2);
    }

    public static async Task<(double Qt, double U, short Qu, decimal Pa, decimal Pu, decimal Pch, string Destocker)?> GetStockSnapshotAsync(
        SqlConnection conn, DbTransaction tx, string idref)
    {
        const string sql = """
            SELECT
                ISNULL(qt, 0) AS Qt,
                ISNULL(u, 0) AS U,
                ISNULL(qu, 1) AS Qu,
                ISNULL(pa, 0) AS Pa,
                ISNULL(pu, 0) AS Pu,
                ISNULL(pch, 0) AS Pch,
                ISNULL(destocker, '1') AS Destocker
            FROM product WITH (UPDLOCK, ROWLOCK)
            WHERE idref = @idref AND idp > 0;
            """;
        var row = await conn.QueryFirstOrDefaultAsync<SnapshotRow>(sql, new { idref }, tx);
        if (row == null) return null;
        return (row.Qt, row.U, row.Qu, row.Pa, row.Pu, row.Pch, row.Destocker);
    }

    public static async Task AdjustStockAsync(
        SqlConnection conn,
        DbTransaction tx,
        string idref,
        double deltaQt,
        double deltaU,
        bool forceEvenIfNonDestock = false)
    {
        if (string.IsNullOrWhiteSpace(idref)) return;

        var snap = await GetStockSnapshotAsync(conn, tx, idref);
        if (snap == null) return;

        var (qt, u, qu, _, _, _, destocker) = snap.Value;
        var isDestock = destocker.Trim() is "1" or "O" or "OUI" or "TRUE";
        if (!forceEvenIfNonDestock && !isDestock)
        {
            return;
        }

        double newQt;
        double newU;
        if (qu <= 1)
        {
            newQt = Math.Round(qt + u + deltaQt + deltaU, 4);
            newU = 0;
        }
        else
        {
            var totalUnits = qt * qu + u + deltaQt * qu + deltaU;
            newQt = Math.Truncate(totalUnits / qu);
            newU = Math.Round(totalUnits - newQt * qu, 4);
        }

        await conn.ExecuteAsync(
            "UPDATE product SET qt = @newQt, u = @newU WHERE idref = @idref AND idp > 0;",
            new { newQt, newU, idref }, tx);
    }

    private sealed class SnapshotRow
    {
        public double Qt { get; set; }
        public double U { get; set; }
        public short Qu { get; set; }
        public decimal Pa { get; set; }
        public decimal Pu { get; set; }
        public decimal Pch { get; set; }
        public string Destocker { get; set; } = "1";
    }
}
