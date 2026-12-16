using System.IO;
using System.Text;
using Dapper;

namespace GStockSW4.Data;

/// <summary>
/// Persists ECDSA activation keys ([activation]) and trial period metadata ([trial]).
/// </summary>
public sealed class LicenseRepository
{
    public static string LocalLicenseFilePath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GStockSW4", "license.lic");

    public async Task EnsureSchemaAsync()
    {
        const string sql = """
            IF COL_LENGTH('activation', 'activationcode') < 400
            ALTER TABLE activation ALTER COLUMN activationcode NVARCHAR(512) NULL;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync(sql);
    }

    public async Task<(string ActivationCode, ushort Stations, DateTime? ActivatedAt)?> GetSavedActivationAsync(string machineId)
    {
        try
        {
            await EnsureSchemaAsync();
            await using var conn = SqlConnectionFactory.CreateConnection();
            var row = await conn.QueryFirstOrDefaultAsync<ActivationRow>(
                "SELECT TOP 1 ISNULL(activationcode, '') AS ActivationCode, ISNULL(ncaisse, 1) AS Ncaisse, datact AS Datact FROM activation WHERE pc = @pc ORDER BY ida DESC;",
                new { pc = machineId });
            if (row != null && !string.IsNullOrWhiteSpace(row.ActivationCode))
            {
                return (row.ActivationCode.Trim(), (ushort)Math.Max(1, (int)row.Ncaisse), row.Datact);
            }
        }
        catch { }

        if (File.Exists(LocalLicenseFilePath))
        {
            var code = (await File.ReadAllTextAsync(LocalLicenseFilePath, Encoding.UTF8)).Trim();
            if (!string.IsNullOrWhiteSpace(code))
            {
                return (code, 1, File.GetLastWriteTime(LocalLicenseFilePath));
            }
        }

        return null;
    }

    public async Task SaveActivationAsync(string machineId, string licenseKey, ushort stations)
    {
        await EnsureSchemaAsync();
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            await conn.ExecuteAsync("DELETE FROM activation WHERE pc = @pc;", new { pc = machineId }, tx);
            await conn.ExecuteAsync("""
                INSERT INTO activation (activationcode, pc, ncaisse, datact)
                VALUES (@code, @pc, @ncaisse, GETDATE());
                """, new { code = licenseKey.Trim(), pc = machineId, ncaisse = (short)stations }, tx);

            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES ('LICENCE', @op, 'LICENCE', @pc, '', GETDATE(), @tim);",
                new { op = $"Activation poste {machineId} ({stations} caisse(s))", pc = machineId, tim = DateTime.Now.ToString("HH:mm:ss") }, tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        var dir = Path.GetDirectoryName(LocalLicenseFilePath)!;
        Directory.CreateDirectory(dir);
        await File.WriteAllTextAsync(LocalLicenseFilePath, licenseKey.Trim(), new UTF8Encoding(false));
    }

    public async Task DeleteActivationForMachineAsync(string machineId)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync("DELETE FROM activation WHERE pc = @pc; DELETE FROM log WHERE ref = @pc AND typ = 'LICENCE';", new { pc = machineId });
    }

    public async Task<(int Days, DateTime StartDate)> GetOrInitTrialAsync(int defaultDays = 15)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var row = await conn.QueryFirstOrDefaultAsync<TrialRow>("SELECT TOP 1 ISNULL(days, @d) AS Days, ISNULL(datet, GETDATE()) AS Datet FROM trial ORDER BY id ASC;", new { d = defaultDays });
        if (row != null)
            return (row.Days, row.Datet.Date);

        await conn.ExecuteAsync("INSERT INTO trial (days, datet) VALUES (@d, GETDATE());", new { d = defaultDays });
        return (defaultDays, DateTime.Today);
    }

    private sealed class ActivationRow
    {
        public string ActivationCode { get; set; } = string.Empty;
        public short Ncaisse { get; set; } = 1;
        public DateTime? Datact { get; set; }
    }

    private sealed class TrialRow
    {
        public int Days { get; set; }
        public DateTime Datet { get; set; }
    }
}
