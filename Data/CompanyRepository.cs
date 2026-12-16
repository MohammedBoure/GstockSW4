using Dapper;
using GStockSW4.Models;

namespace GStockSW4.Data;

/// <summary>
/// Data access repository for company metadata ([company]).
/// </summary>
public sealed class CompanyRepository
{
    public async Task<CompanyInfo?> GetCompanyAsync()
    {
        const string sql = """
            SELECT TOP 1
                id AS Id,
                ISNULL(title, '') AS Title,
                ISNULL(nom, '') AS Nom,
                ISNULL(adr, '') AS Adr,
                ISNULL(rc, '') AS Rc,
                ISNULL(mf, '') AS Mf,
                ISNULL(nart, '') AS Nart,
                ISNULL(tel, '') AS Tel,
                photo AS Photo,
                photo2 AS Photo2,
                ISNULL(fax, '') AS Fax,
                ISNULL(email, '') AS Email,
                ISNULL(website, '') AS Website,
                ISNULL(capital, '') AS Capital,
                ISNULL(mob1, '') AS Mob1,
                ISNULL(mob2, '') AS Mob2,
                ISNULL(nis, '') AS Nis,
                ISNULL(stt, '') AS Stt,
                ISNULL(bnq, '') AS Bnq,
                ISNULL(typbnq, '') AS Typbnq,
                startdat AS Startdat
            FROM company
            ORDER BY id;
            """;
        await using var conn = SqlConnectionFactory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<CompanyInfo>(sql);
    }

    public async Task SaveCompanyAsync(CompanyInfo info)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        var existingId = await conn.ExecuteScalarAsync<int?>("SELECT TOP 1 id FROM company ORDER BY id;");
        if (existingId.HasValue)
        {
            info.Id = existingId.Value;
            const string updateSql = """
                UPDATE company
                SET title = @Title,
                    nom = @Nom,
                    adr = @Adr,
                    rc = @Rc,
                    mf = @Mf,
                    nart = @Nart,
                    tel = @Tel,
                    photo = @Photo,
                    fax = @Fax,
                    email = @Email,
                    website = @Website,
                    capital = @Capital,
                    mob1 = @Mob1,
                    mob2 = @Mob2,
                    nis = @Nis,
                    stt = @Stt,
                    bnq = @Bnq,
                    typbnq = @Typbnq
                WHERE id = @Id;
                """;
            await conn.ExecuteAsync(updateSql, info);
        }
        else
        {
            const string insertSql = """
                INSERT INTO company (title, nom, adr, rc, mf, nart, tel, photo, fax, email, website, capital, mob1, mob2, nis, stt, bnq, typbnq, startdat)
                VALUES (@Title, @Nom, @Adr, @Rc, @Mf, @Nart, @Tel, @Photo, @Fax, @Email, @Website, @Capital, @Mob1, @Mob2, @Nis, @Stt, @Bnq, @Typbnq, GETDATE());
                """;
            await conn.ExecuteAsync(insertSql, info);
        }
    }
}
