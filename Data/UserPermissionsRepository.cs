using Dapper;
using GStockSW4.Services;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Data;

/// <summary>
/// Centralized SQL Server repository for per-user permissions ([dbo].[user_permissions]),
/// ensuring permission changes made on the Server PC apply across all LAN POS terminals.
/// </summary>
public sealed class UserPermissionsRepository
{
    private static readonly SemaphoreSlim SchemaGate = new(1, 1);
    private static string? _schemaInitializedForServer;

    public async Task EnsureSchemaAsync(SqlConnection conn)
    {
        var serverKey = conn.DataSource ?? string.Empty;
        if (string.Equals(_schemaInitializedForServer, serverKey, StringComparison.OrdinalIgnoreCase))
            return;

        await SchemaGate.WaitAsync();
        try
        {
            if (string.Equals(_schemaInitializedForServer, serverKey, StringComparison.OrdinalIgnoreCase))
                return;

            const string sql = """
                IF OBJECT_ID(N'dbo.user_permissions', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.user_permissions (
                        username NVARCHAR(50) NOT NULL PRIMARY KEY,
                        clients BIT NOT NULL DEFAULT 1,
                        fournisseurs BIT NOT NULL DEFAULT 0,
                        factures BIT NOT NULL DEFAULT 0,
                        bons BIT NOT NULL DEFAULT 1,
                        proforma BIT NOT NULL DEFAULT 0,
                        produits BIT NOT NULL DEFAULT 1,
                        avoire BIT NOT NULL DEFAULT 0,
                        comptoir BIT NOT NULL DEFAULT 1,
                        gestion_camion BIT NOT NULL DEFAULT 0,
                        casse BIT NOT NULL DEFAULT 0,
                        allow_delete_documents BIT NOT NULL DEFAULT 0,
                        allow_view_profit_and_cost BIT NOT NULL DEFAULT 0,
                        updated_at DATETIME NOT NULL DEFAULT GETDATE(),
                        updated_by NVARCHAR(50) NULL
                    );
                END
                """;
            await conn.ExecuteAsync(sql);
            _schemaInitializedForServer = serverKey;
        }
        finally
        {
            SchemaGate.Release();
        }
    }

    public static void ResetSchemaCache() => _schemaInitializedForServer = null;

    public async Task<Dictionary<string, UserPermissionSet>> GetAllAsync()
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await EnsureSchemaAsync(conn);

        const string sql = """
            SELECT
                username AS Username,
                clients AS Clients,
                fournisseurs AS Fournisseurs,
                factures AS Factures,
                bons AS Bons,
                proforma AS Proforma,
                produits AS Produits,
                avoire AS Avoire,
                comptoir AS Comptoir,
                gestion_camion AS GestionCamion,
                casse AS Casse,
                allow_delete_documents AS AllowDeleteDocuments,
                allow_view_profit_and_cost AS AllowViewProfitAndPurchaseCost
            FROM dbo.user_permissions;
            """;

        var rows = await conn.QueryAsync<PermissionRow>(sql);
        var result = new Dictionary<string, UserPermissionSet>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in rows)
        {
            if (string.IsNullOrWhiteSpace(r.Username)) continue;
            result[r.Username.Trim()] = new UserPermissionSet
            {
                Clients = r.Clients,
                Fournisseurs = r.Fournisseurs,
                Factures = r.Factures,
                Bons = r.Bons,
                Proforma = r.Proforma,
                Produits = r.Produits,
                Avoire = r.Avoire,
                Comptoir = r.Comptoir,
                GestionCamion = r.GestionCamion,
                Casse = r.Casse,
                AllowDeleteDocuments = r.AllowDeleteDocuments,
                AllowViewProfitAndPurchaseCost = r.AllowViewProfitAndPurchaseCost
            };
        }
        return result;
    }

    public async Task SaveAsync(string username, UserPermissionSet perms, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(username)) return;
        var userKey = username.Trim();

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await EnsureSchemaAsync(conn);
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            const string sql = """
                IF EXISTS (SELECT 1 FROM dbo.user_permissions WITH (UPDLOCK, HOLDLOCK) WHERE username = @Username)
                BEGIN
                    UPDATE dbo.user_permissions
                    SET clients = @Clients,
                        fournisseurs = @Fournisseurs,
                        factures = @Factures,
                        bons = @Bons,
                        proforma = @Proforma,
                        produits = @Produits,
                        avoire = @Avoire,
                        comptoir = @Comptoir,
                        gestion_camion = @GestionCamion,
                        casse = @Casse,
                        allow_delete_documents = @AllowDeleteDocuments,
                        allow_view_profit_and_cost = @AllowViewProfitAndPurchaseCost,
                        updated_at = GETDATE(),
                        updated_by = @UpdatedBy
                    WHERE username = @Username;
                END
                ELSE
                BEGIN
                    INSERT INTO dbo.user_permissions (
                        username, clients, fournisseurs, factures, bons, proforma, produits,
                        avoire, comptoir, gestion_camion, casse, allow_delete_documents,
                        allow_view_profit_and_cost, updated_at, updated_by
                    )
                    VALUES (
                        @Username, @Clients, @Fournisseurs, @Factures, @Bons, @Proforma, @Produits,
                        @Avoire, @Comptoir, @GestionCamion, @Casse, @AllowDeleteDocuments,
                        @AllowViewProfitAndPurchaseCost, GETDATE(), @UpdatedBy
                    );
                END
                """;

            await conn.ExecuteAsync(sql, new
            {
                Username = userKey,
                perms.Clients,
                perms.Fournisseurs,
                perms.Factures,
                perms.Bons,
                perms.Proforma,
                perms.Produits,
                perms.Avoire,
                perms.Comptoir,
                perms.GestionCamion,
                perms.Casse,
                perms.AllowDeleteDocuments,
                perms.AllowViewProfitAndPurchaseCost,
                UpdatedBy = updatedBy ?? "ADMIN"
            }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) return;
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await EnsureSchemaAsync(conn);
        await conn.ExecuteAsync("DELETE FROM dbo.user_permissions WHERE username = @u;", new { u = username.Trim() });
    }

    private sealed class PermissionRow
    {
        public string Username { get; set; } = string.Empty;
        public bool Clients { get; set; }
        public bool Fournisseurs { get; set; }
        public bool Factures { get; set; }
        public bool Bons { get; set; }
        public bool Proforma { get; set; }
        public bool Produits { get; set; }
        public bool Avoire { get; set; }
        public bool Comptoir { get; set; }
        public bool GestionCamion { get; set; }
        public bool Casse { get; set; }
        public bool AllowDeleteDocuments { get; set; }
        public bool AllowViewProfitAndPurchaseCost { get; set; }
    }
}
