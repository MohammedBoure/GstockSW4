using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using Microsoft.Win32;

namespace GStockSW4.McpServer.Bridge;

/// <summary>
/// Named Pipe RPC client connecting GStockSW4.McpServer to the live GStockSW4.exe UI bridge.
/// </summary>
public sealed class PipeBridgeClient
{
    public string PipeName { get; }

    public PipeBridgeClient(string? pipeNameOverride = null)
    {
        PipeName = !string.IsNullOrWhiteSpace(pipeNameOverride)
            ? pipeNameOverride.Trim()
            : (Environment.GetEnvironmentVariable("GSTOCK_MCP_PIPE") ?? "GStockSW4.AgentBridge.v1");
    }

    public async Task<JsonElement> SendAsync(string action, object? parameters = null, int timeoutMs = 4000, CancellationToken ct = default)
    {
        await using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
        try
        {
            await client.ConnectAsync(timeoutMs, ct);
        }
        catch (TimeoutException)
        {
            throw new InvalidOperationException(
                "GStockSW4 n'est pas en cours d'exécution (bridge UI non détecté). Appelez d'abord l'outil gstock_launch_app.");
        }

        using var reader = new StreamReader(client, new UTF8Encoding(false), leaveOpen: true);
        await using var writer = new StreamWriter(client, new UTF8Encoding(false), leaveOpen: true)
        {
            AutoFlush = true
        };

        var reqJson = JsonSerializer.Serialize(new { action, @params = parameters });
        await writer.WriteLineAsync(reqJson);

        var respLine = await reader.ReadLineAsync(ct)
            ?? throw new InvalidOperationException("Réponse vide du bridge UI GStockSW4.");

        using var doc = JsonDocument.Parse(respLine);
        var root = doc.RootElement.Clone();
        if (!root.TryGetProperty("ok", out var okEl) || !okEl.GetBoolean())
        {
            var err = root.TryGetProperty("error", out var errEl) ? errEl.GetString() : "Erreur bridge inconnue.";
            throw new InvalidOperationException(err);
        }

        return root.TryGetProperty("data", out var dataEl) ? dataEl : default;
    }

    public async Task<bool> IsAppReachableAsync(CancellationToken ct = default)
    {
        try
        {
            _ = await SendAsync("app.status", null, timeoutMs: 600, ct);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<(bool Launched, string ExePath, JsonElement Status)> LaunchAppAsync(CancellationToken ct = default)
    {
        if (await IsAppReachableAsync(ct))
        {
            var existingStatus = await SendAsync("app.status", null, ct: ct);
            return (false, "already-running", existingStatus);
        }

        var exePath = FindGStockExecutable()
            ?? throw new InvalidOperationException("Impossible de localiser GStockSW4.exe sur cet ordinateur.");

        Process.Start(new ProcessStartInfo(exePath)
        {
            WorkingDirectory = Path.GetDirectoryName(exePath)!,
            UseShellExecute = true
        });

        for (int i = 0; i < 30; i++)
        {
            await Task.Delay(500, ct);
            if (await IsAppReachableAsync(ct))
            {
                var status = await SendAsync("app.status", null, ct: ct);
                return (true, exePath, status);
            }
        }

        throw new InvalidOperationException($"GStockSW4.exe a été lancé ({exePath}) mais le bridge UI n'a pas répondu dans le délai imparti.");
    }

    public static string? FindGStockExecutable()
    {
        var baseDir = AppContext.BaseDirectory;
        var candidates = new List<string>
        {
            Path.GetFullPath(Path.Combine(baseDir, "..", "GStockSW4.exe")),
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "bin", "Release", "net10.0-windows", "GStockSW4.exe")),
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "bin", "Debug", "net10.0-windows", "GStockSW4.exe")),
            Path.Combine(baseDir, "GStockSW4.exe")
        };

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\GStockSW4");
            var regPath = key?.GetValue("InstallPath") as string;
            if (!string.IsNullOrWhiteSpace(regPath))
                candidates.Add(Path.Combine(regPath, "GStockSW4.exe"));
        }
        catch { }

        candidates.Add(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs", "GStockSW4", "GStockSW4.exe"));

        return candidates.FirstOrDefault(File.Exists);
    }
}
