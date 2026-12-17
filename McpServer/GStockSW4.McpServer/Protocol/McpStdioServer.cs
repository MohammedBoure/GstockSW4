using System.Text;
using System.Text.Json;
using GStockSW4.McpServer.Tools;

namespace GStockSW4.McpServer.Protocol;

/// <summary>
/// Standard Model Context Protocol (JSON-RPC 2.0 over stdio) transport loop.
/// Only JSON-RPC messages are written to stdout; diagnostics go strictly to stderr.
/// </summary>
public sealed class McpStdioServer
{
    private readonly McpToolRegistry _registry;
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    public McpStdioServer(McpToolRegistry registry)
    {
        _registry = registry;
    }

    public async Task RunAsync(CancellationToken ct = default)
    {
        using var reader = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false), detectEncodingFromByteOrderMarks: false);
        await using var writer = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false))
        {
            AutoFlush = true,
            NewLine = "\n"
        };

        while (!ct.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(ct);
            if (line == null)
                break;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            await ProcessLineAsync(line, writer, ct);
        }
    }

    private async Task ProcessLineAsync(string line, StreamWriter writer, CancellationToken ct)
    {
        JsonDocument? doc = null;
        try
        {
            doc = JsonDocument.Parse(line);
            var root = doc.RootElement;
            bool hasId = root.TryGetProperty("id", out var idEl) && idEl.ValueKind != JsonValueKind.Null && idEl.ValueKind != JsonValueKind.Undefined;
            var method = root.TryGetProperty("method", out var mEl) ? mEl.GetString() ?? string.Empty : string.Empty;
            root.TryGetProperty("params", out var paramsEl);

            if (!hasId)
            {
                // JSON-RPC Notification: never reply
                return;
            }

            object? idValue = idEl.ValueKind == JsonValueKind.Number
                ? (idEl.TryGetInt64(out long l) ? l : idEl.GetDouble())
                : idEl.GetString();

            try
            {
                var result = await DispatchMethodAsync(method, paramsEl, ct);
                await SendResponseAsync(writer, new { jsonrpc = "2.0", id = idValue, result }, ct);
            }
            catch (McpMethodNotFoundException ex)
            {
                await SendResponseAsync(writer, new
                {
                    jsonrpc = "2.0",
                    id = idValue,
                    error = new { code = -32601, message = ex.Message }
                }, ct);
            }
            catch (Exception ex)
            {
                await SendResponseAsync(writer, new
                {
                    jsonrpc = "2.0",
                    id = idValue,
                    error = new { code = -32603, message = ex.Message }
                }, ct);
            }
        }
        catch (JsonException ex)
        {
            await SendResponseAsync(writer, new
            {
                jsonrpc = "2.0",
                id = (object?)null,
                error = new { code = -32700, message = $"Parse error: {ex.Message}" }
            }, ct);
        }
        finally
        {
            doc?.Dispose();
        }
    }

    private async Task<object> DispatchMethodAsync(string method, JsonElement p, CancellationToken ct)
    {
        switch (method)
        {
            case "initialize":
            {
                var clientProto = McpJson.OptStr(p, "protocolVersion") ?? "2024-11-05";
                return new
                {
                    protocolVersion = clientProto,
                    capabilities = new
                    {
                        tools = new { listChanged = false },
                        resources = new { subscribe = false, listChanged = false }
                    },
                    serverInfo = new
                    {
                        name = "gstock-sw4",
                        version = "4.0.0"
                    },
                    instructions = "MCP server for GStockSW4 (desktop ERP/POS/stock application + SQL Server gstock database). " +
                                   "Use gstock_get_status or gstock_launch_app before UI navigation, gstock_navigate / gstock_open_form / gstock_screenshot to move in the app, " +
                                   "and gstock_* commercial/inventory/partner tools for fast accurate data operations."
                };
            }

            case "ping":
                return new { };

            case "tools/list":
                return new
                {
                    tools = _registry.Tools.Select(t => new
                    {
                        name = t.Name,
                        description = t.Description,
                        inputSchema = t.InputSchema
                    }).ToArray()
                };

            case "tools/call":
            {
                var toolName = McpJson.ReqStr(p, "name");
                var args = p.TryGetProperty("arguments", out var argsEl) ? argsEl : default;
                try
                {
                    var callResult = await _registry.InvokeToolAsync(toolName, args, ct);
                    return callResult;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[gstock-sw4 MCP] Tool '{toolName}' error: {ex.Message}");
                    return McpToolCallResult.Text($"Erreur '{toolName}': {ex.Message}", isError: true);
                }
            }

            case "resources/list":
                return new
                {
                    resources = _registry.Resources.Select(r => new
                    {
                        uri = r.Uri,
                        name = r.Name,
                        description = r.Description,
                        mimeType = r.MimeType
                    }).ToArray()
                };

            case "resources/read":
            {
                var uri = McpJson.ReqStr(p, "uri");
                var (mime, content) = await _registry.ReadResourceAsync(uri, ct);
                return new
                {
                    contents = new[]
                    {
                        new
                        {
                            uri,
                            mimeType = mime,
                            text = content
                        }
                    }
                };
            }

            default:
                throw new McpMethodNotFoundException($"Unknown MCP method: '{method}'");
        }
    }

    private async Task SendResponseAsync(StreamWriter writer, object payload, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(payload, McpJson.WireOptions);
        await _writeLock.WaitAsync(ct);
        try
        {
            await writer.WriteLineAsync(json);
            await writer.FlushAsync(ct);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    private sealed class McpMethodNotFoundException(string msg) : Exception(msg);
}
