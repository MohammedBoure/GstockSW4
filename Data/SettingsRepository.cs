using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for global settings ([sett]).
/// </summary>
public sealed class SettingsRepository
{
    public async Task<AppSettings?> GetSettingsAsync()
    {
        const string sql = """
            SELECT TOP 1
                id AS Id,
                ISNULL(tva, 19) AS Tva,
                ISNULL(remise, 0) AS Remise,
                ISNULL(remisecheck, 0) AS Remisecheck,
                ISNULL(vimg, 0) AS Vimg,
                ISNULL(aimg, 0) AS Aimg,
                ISNULL(cimg, 0) AS Cimg,
                ISNULL(rimg, 0) AS Rimg,
                ISNULL(vbar, 0) AS Vbar,
                ISNULL(abar, 0) AS Abar,
                ISNULL(cbar, 0) AS Cbar,
                ISNULL(rbar, 0) AS Rbar,
                ISNULL(refcode, '') AS Refcode,
                ISNULL(cbcode, '') AS Cbcode,
                ISNULL(refachat, '') AS Refachat,
                ISNULL(ver, '1') AS Ver,
                ISNULL(pf10, 0) AS Pf10,
                ISNULL(pf102, 0) AS Pf102,
                ISNULL(pf103, 0) AS Pf103,
                ISNULL(dest, '1') AS Dest,
                ISNULL(minus, '0') AS Minus,
                ISNULL(lock, 0) AS Lock,
                ISNULL(sav, '0') AS Sav,
                ISNULL(paper, 'A4') AS Paper,
                ISNULL(uni, 'No Unité') AS Uni,
                ISNULL(logo, 'Oui') AS Logo,
                ISNULL(tmb, 0) AS Tmb,
                ISNULL(arfr, 0) AS Arfr
            FROM sett
            ORDER BY id;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<AppSettings>(sql);
    }

    public async Task SaveSettingsAsync(AppSettings s)
    {
        const string sql = """
            UPDATE sett
            SET tva = @Tva,
                remise = @Remise,
                remisecheck = @Remisecheck,
                vimg = @Vimg,
                aimg = @Aimg,
                cimg = @Cimg,
                rimg = @Rimg,
                vbar = @Vbar,
                abar = @Abar,
                cbar = @Cbar,
                rbar = @Rbar,
                refcode = @Refcode,
                cbcode = @Cbcode,
                refachat = @Refachat,
                ver = @Ver,
                pf10 = @Pf10,
                pf102 = @Pf102,
                pf103 = @Pf103,
                dest = @Dest,
                minus = @Minus,
                lock = @Lock,
                sav = @Sav,
                paper = @Paper,
                uni = @Uni,
                logo = @Logo,
                tmb = @Tmb,
                arfr = @Arfr
            WHERE id = @Id;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.ExecuteAsync(sql, s);
    }
}
