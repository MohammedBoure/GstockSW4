using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using GStockSW4.Views.Shell;

namespace GStockSW4.Services;

/// <summary>
/// Local Windows Named Pipe server allowing GStockSW4.McpServer to inspect and automate
/// the running GStockSW4 desktop UI safely on the current Windows user's session.
/// </summary>
public sealed class AgentBridgeService : IDisposable
{
    public const string DefaultPipeName = "GStockSW4.AgentBridge.v1";

    public static AgentBridgeService Instance { get; } = new();

    private readonly object _sync = new();
    private CancellationTokenSource? _cts;
    private Task? _listenTask;
    private AgentUiController? _controller;

    public bool IsRunning { get; private set; }
    public string ActivePipeName { get; private set; } = DefaultPipeName;

    public void Start(MainForm mainForm, string? customPipeName = null)
    {
        Stop();

        ActivePipeName = string.IsNullOrWhiteSpace(customPipeName) ? DefaultPipeName : customPipeName.Trim();
        _controller = new AgentUiController(mainForm);
        var cts = new CancellationTokenSource();

        lock (_sync)
        {
            _cts = cts;
            IsRunning = true;
            _listenTask = Task.Run(() => AcceptLoopAsync(ActivePipeName, cts.Token), cts.Token);
        }
    }

    public void Stop()
    {
        lock (_sync)
        {
            IsRunning = false;
            try { _cts?.Cancel(); } catch { }
            try { _cts?.Dispose(); } catch { }
            _cts = null;
            _listenTask = null;
        }
    }

    private async Task AcceptLoopAsync(string pipeName, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await using var server = new NamedPipeServerStream(
                    pipeName,
                    PipeDirection.InOut,
                    NamedPipeServerStream.MaxAllowedServerInstances,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);

                await server.WaitForConnectionAsync(ct);

                using var reader = new StreamReader(server, new UTF8Encoding(false), leaveOpen: true);
                await using var writer = new StreamWriter(server, new UTF8Encoding(false), leaveOpen: true)
                {
                    AutoFlush = true
                };

                while (server.IsConnected && !ct.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync(ct);
                    if (line == null) break;
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var responseJson = await HandleRequestJsonAsync(line);
                    await writer.WriteLineAsync(responseJson);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // Transient pipe disconnects should not terminate the bridge
                try { await Task.Delay(100, ct); } catch { break; }
            }
        }
    }

    private async Task<string> HandleRequestJsonAsync(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var action = root.GetProperty("action").GetString() ?? string.Empty;
            root.TryGetProperty("params", out var p);

            var data = await DispatchActionAsync(action, p);
            return JsonSerializer.Serialize(new { ok = true, data });
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new { ok = false, error = ex.Message });
        }
    }

    private async Task<object?> DispatchActionAsync(string action, JsonElement p)
    {
        var ctrl = _controller ?? throw new InvalidOperationException("Contrôleur UI non initialisé.");

        switch (action)
        {
            case "app.status":
                return ctrl.GetStatus();

            case "app.login":
                return await ctrl.LoginAsync(GetStr(p, "username"), GetOptStr(p, "password") ?? string.Empty);

            case "app.shutdown_test":
                if (MainForm.IsHeadlessTestMode)
                    ctrl.ShutdownForTest();
                return new { shuttingDown = true };

            case "ui.list_pages":
                return ctrl.ListPages();

            case "ui.list_forms":
                return ctrl.ListForms();

            case "ui.navigate":
                return ctrl.NavigateToPage(GetStr(p, "page"));

            case "ui.open_form":
                return ctrl.OpenForm(GetStr(p, "form"));

            case "ui.close_form":
                return ctrl.CloseForm(GetOptStr(p, "form"));

            case "ui.inspect":
                return ctrl.InspectActiveUi(GetOptStr(p, "form"), GetInt(p, "maxControls", 120));

            case "ui.set_value":
                return ctrl.SetControlValue(GetStr(p, "control"), GetStr(p, "value"), GetOptStr(p, "form"));

            case "ui.click":
                return await ctrl.ClickControlAsync(GetStr(p, "control"), GetOptStr(p, "form"));

            case "ui.read_grid":
                return ctrl.ReadGrid(GetOptStr(p, "grid"), GetInt(p, "limit", 50), GetOptStr(p, "form"));

            case "ui.screenshot":
            {
                var shot = ctrl.CaptureScreenshot(GetOptStr(p, "form"));
                return new
                {
                    path = shot.Path,
                    width = shot.Width,
                    height = shot.Height,
                    base64Png = shot.Base64Png
                };
            }

            case "ui.refresh":
                return ctrl.RefreshActiveView();

            default:
                throw new InvalidOperationException($"Action bridge inconnue : '{action}'.");
        }
    }

    private static string GetStr(JsonElement p, string prop)
    {
        if (p.ValueKind != JsonValueKind.Object || !p.TryGetProperty(prop, out var el))
            throw new InvalidOperationException($"Paramètre requis manquant : '{prop}'.");
        return el.ValueKind == JsonValueKind.String ? (el.GetString() ?? string.Empty) : el.ToString();
    }

    private static string? GetOptStr(JsonElement p, string prop)
    {
        if (p.ValueKind != JsonValueKind.Object || !p.TryGetProperty(prop, out var el))
            return null;
        return el.ValueKind == JsonValueKind.Null ? null : (el.ValueKind == JsonValueKind.String ? el.GetString() : el.ToString());
    }

    private static int GetInt(JsonElement p, string prop, int fallback)
    {
        if (p.ValueKind != JsonValueKind.Object || !p.TryGetProperty(prop, out var el))
            return fallback;
        return el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out int v) ? v : fallback;
    }

    public void Dispose() => Stop();
}
