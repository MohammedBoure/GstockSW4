using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace GStockSW4.Services;

/// <summary>
/// Client-side public-key-only ECDSA P-256 verification for "GS4-" hardware-bound license keys.
/// The private signing key NEVER exists in GStockSW4.
/// </summary>
public static class LicenseCrypto
{
    private const byte FormatVersion = 0x01;
    private const int PayloadLength = 7;
    private const int SignatureLength = 64;
    private const int TotalPacketLength = PayloadLength + SignatureLength;
    private const string KeyPrefix = "GS4-";

    public static string NormalizeMachineId(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        return new string(raw.Trim().ToUpperInvariant().Where(c => !char.IsWhiteSpace(c)).ToArray());
    }

    public static string LoadPublicKeyPem()
    {
        var candidate = Path.Combine(AppContext.BaseDirectory, "Assets", "license_public.pem");
        if (File.Exists(candidate))
            return File.ReadAllText(candidate, Encoding.UTF8);

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var probe = Path.Combine(dir.FullName, "Assets", "license_public.pem");
            if (File.Exists(probe))
                return File.ReadAllText(probe, Encoding.UTF8);
            dir = dir.Parent;
        }

        throw new FileNotFoundException("Clé publique de licence introuvable (Assets\\license_public.pem).");
    }

    public static (bool Valid, ushort Stations, DateTime? ExpiryDate, string Error) VerifyKey(
        string machineId,
        string licenseKey,
        string? publicKeyPemOverride = null)
    {
        var normMachine = NormalizeMachineId(machineId);
        if (string.IsNullOrEmpty(normMachine))
            return (false, 0, null, "Code Machine invalide.");

        var cleanKey = (licenseKey ?? string.Empty).Trim();
        if (!cleanKey.StartsWith(KeyPrefix, StringComparison.OrdinalIgnoreCase))
            return (false, 0, null, "Clé invalide (doit commencer par GS4-).");

        byte[] packet;
        try
        {
            packet = Base64UrlDecode(cleanKey[KeyPrefix.Length..]);
        }
        catch
        {
            return (false, 0, null, "Format de clé corrompu.");
        }

        if (packet.Length != TotalPacketLength)
            return (false, 0, null, "Longueur de clé invalide.");

        var payload = packet.AsSpan(0, PayloadLength);
        var signature = packet.AsSpan(PayloadLength, SignatureLength);

        if (payload[0] != FormatVersion)
            return (false, 0, null, $"Version de licence non supportée ({payload[0]}).");

        string pem;
        try
        {
            pem = string.IsNullOrWhiteSpace(publicKeyPemOverride) ? LoadPublicKeyPem() : publicKeyPemOverride;
        }
        catch (Exception ex)
        {
            return (false, 0, null, ex.Message);
        }

        var machineBytes = Encoding.UTF8.GetBytes(normMachine);
        var signed = new byte[machineBytes.Length + PayloadLength];
        Buffer.BlockCopy(machineBytes, 0, signed, 0, machineBytes.Length);
        payload.CopyTo(signed.AsSpan(machineBytes.Length));

        using var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(pem);

        if (!ecdsa.VerifyData(signed, signature, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation))
            return (false, 0, null, "Clé d'activation refusée pour ce poste.");

        var stations = BinaryPrimitives.ReadUInt16LittleEndian(payload.Slice(1, 2));
        var expInt = BinaryPrimitives.ReadUInt32LittleEndian(payload.Slice(3, 4));
        DateTime? expiry = null;

        if (expInt != 0)
        {
            var year = (int)(expInt / 10000);
            var month = (int)((expInt / 100) % 100);
            var day = (int)(expInt % 100);
            try
            {
                expiry = new DateTime(year, month, day);
            }
            catch
            {
                return (false, 0, null, "Date d'expiration corrompue.");
            }

            if (DateTime.Today > expiry.Value.Date)
                return (false, stations, expiry, $"Licence expirée depuis le {expiry.Value:dd/MM/yyyy}.");
        }

        return (true, stations, expiry, string.Empty);
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }
}
