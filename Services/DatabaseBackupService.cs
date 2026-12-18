using System.IO;
using GStockSW4.Data;
using Microsoft.Data.SqlClient;

namespace GStockSW4.Services;

/// <summary>
/// Full SQL Server backup (.bak) and restore service for database [gstock].
/// Automatically stages files through SQL Server's instance backup directory when the service
/// account lacks direct NTFS access to a user folder.
/// </summary>
public static class DatabaseBackupService
{
    public static string DefaultBackupFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "GStockSW4",
        "Backups");

    private static string BuildMasterConnectionString(out string dbName)
    {
        var cfg = DatabaseSettings.LoadConfig();
        dbName = string.IsNullOrWhiteSpace(cfg.DatabaseName) ? "gstock" : cfg.DatabaseName.Trim();
        var builder = new SqlConnectionStringBuilder(DatabaseSettings.BuildConnectionString(cfg))
        {
            InitialCatalog = "master",
            Pooling = false
        };

        // On the local SQL Server host, Windows Integrated Security carries the local sysadmin/dbcreator
        // rights required for BACKUP/RESTORE while keeping the LAN SQL login least-privileged.
        if (cfg.Role == NetworkRole.Server && DatabaseSettings.IsLocalServerName(cfg.ServerName))
        {
            builder.IntegratedSecurity = true;
            builder.UserID = string.Empty;
            builder.Password = string.Empty;
        }

        return builder.ConnectionString;
    }

    private static string QuoteIdent(string ident) => $"[{ident.Replace("]", "]]")}]";

    private static async Task<string?> GetSqlDefaultBackupDirAsync(SqlConnection masterConn)
    {
        await using var cmd = masterConn.CreateCommand();
        cmd.CommandText = "SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(4000));";
        var res = await cmd.ExecuteScalarAsync() as string;
        return string.IsNullOrWhiteSpace(res) ? null : res.Trim();
    }

    public static async Task<(bool Ok, string Message, string FinalPath)> BackupAsync(
        string targetBakPath,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(targetBakPath))
            throw new ArgumentException("Chemin de sauvegarde requis.", nameof(targetBakPath));

        var fullTarget = Path.GetFullPath(targetBakPath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullTarget)!);

        var masterCs = BuildMasterConnectionString(out var dbName);
        var dbQuoted = QuoteIdent(dbName);

        await using var conn = new SqlConnection(masterCs);
        await conn.OpenAsync(ct);

        string? stagedPath = null;
        try
        {
            await ExecuteBackupSqlAsync(conn, dbQuoted, fullTarget, ct);
            return (true, $"Sauvegarde créée avec succès : {fullTarget}", fullTarget);
        }
        catch (SqlException)
        {
            // Retry via SQL Server's own default backup directory if service account lacks NTFS rights on user folder.
            var sqlDir = await GetSqlDefaultBackupDirAsync(conn);
            if (string.IsNullOrWhiteSpace(sqlDir))
                throw;

            stagedPath = Path.Combine(sqlDir, $"gstock_stage_{Guid.NewGuid():N}.bak");
            await ExecuteBackupSqlAsync(conn, dbQuoted, stagedPath, ct);
            File.Copy(stagedPath, fullTarget, overwrite: true);
            return (true, $"Sauvegarde créée avec succès : {fullTarget}", fullTarget);
        }
        finally
        {
            if (!string.IsNullOrEmpty(stagedPath))
            {
                try { if (File.Exists(stagedPath)) File.Delete(stagedPath); } catch { }
            }
        }
    }

    private static async Task ExecuteBackupSqlAsync(
        SqlConnection masterConn,
        string dbQuoted,
        string diskPath,
        CancellationToken ct)
    {
        await using var cmd = masterConn.CreateCommand();
        cmd.CommandTimeout = 300;
        cmd.CommandText = $"BACKUP DATABASE {dbQuoted} TO DISK = @path WITH INIT, FORMAT, NAME = @name;";
        cmd.Parameters.AddWithValue("@path", diskPath);
        cmd.Parameters.AddWithValue("@name", $"GStockSW4 Full Backup {DateTime.Now:yyyy-MM-dd HH:mm}");
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public static async Task<(bool Ok, string Message)> RestoreAsync(
        string sourceBakPath,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(sourceBakPath) || !File.Exists(sourceBakPath))
            throw new FileNotFoundException("Fichier de sauvegarde introuvable.", sourceBakPath);

        var fullSource = Path.GetFullPath(sourceBakPath);
        var masterCs = BuildMasterConnectionString(out var dbName);
        var dbQuoted = QuoteIdent(dbName);

        SqlConnection.ClearAllPools();

        await using var conn = new SqlConnection(masterCs);
        await conn.OpenAsync(ct);

        string diskPath = fullSource;
        string? stagedPath = null;
        try
        {
            await ExecuteRestoreSqlAsync(conn, dbQuoted, diskPath, ct);
            SqlConnection.ClearAllPools();
            return (true, $"Base de données restaurée avec succès depuis : {fullSource}");
        }
        catch (SqlException)
        {
            // Restore directly from a staging file inside DefaultBackupFolder if SQL Server cannot read a private user folder.
            Directory.CreateDirectory(DefaultBackupFolder);
            stagedPath = Path.Combine(DefaultBackupFolder, $"gstock_restore_{Guid.NewGuid():N}.bak");
            File.Copy(fullSource, stagedPath, overwrite: true);
            await ExecuteRestoreSqlAsync(conn, dbQuoted, stagedPath, ct);
            SqlConnection.ClearAllPools();
            return (true, $"Base de données restaurée avec succès depuis : {fullSource}");
        }
        finally
        {
            if (!string.IsNullOrEmpty(stagedPath))
            {
                try { if (File.Exists(stagedPath)) File.Delete(stagedPath); } catch { }
            }
        }
    }

    private static async Task ExecuteRestoreSqlAsync(
        SqlConnection conn,
        string dbQuoted,
        string diskPath,
        CancellationToken ct)
    {
        await using (var singleCmd = conn.CreateCommand())
        {
            singleCmd.CommandTimeout = 120;
            singleCmd.CommandText = $"ALTER DATABASE {dbQuoted} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;";
            await singleCmd.ExecuteNonQueryAsync(ct);
        }

        try
        {
            await using var restoreCmd = conn.CreateCommand();
            restoreCmd.CommandTimeout = 600;
            restoreCmd.CommandText = $"RESTORE DATABASE {dbQuoted} FROM DISK = @path WITH REPLACE;";
            restoreCmd.Parameters.AddWithValue("@path", diskPath);
            await restoreCmd.ExecuteNonQueryAsync(ct);
        }
        finally
        {
            await using var multiCmd = conn.CreateCommand();
            multiCmd.CommandTimeout = 120;
            multiCmd.CommandText = $"ALTER DATABASE {dbQuoted} SET MULTI_USER;";
            await multiCmd.ExecuteNonQueryAsync(CancellationToken.None);
        }
    }
}
