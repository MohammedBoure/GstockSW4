using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for PageHome dashboard counters and balances.
/// </summary>
public sealed class DashboardRepository
{
    public async Task<DashboardMetrics> GetMetricsAsync()
    {
        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM facture) AS FactureCount,
                (SELECT COUNT(*) FROM bon) AS VenteCount,
                (SELECT COUNT(*) FROM product WHERE idp > 0) AS ProductCount,
                (SELECT COUNT(*) FROM recu) AS AchatCount,
                (SELECT COUNT(*) FROM client) AS ClientCount,
                (SELECT COUNT(*) FROM fournisseur) AS FournisseurCount,
                (SELECT ISNULL(SUM(mon), 0) FROM caisse) AS CaisseBalance;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstAsync<DashboardMetrics>(sql);
    }
}
