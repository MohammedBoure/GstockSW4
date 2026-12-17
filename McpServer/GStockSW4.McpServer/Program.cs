using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using Dapper;
using GStockSW4.Data;
using GStockSW4.McpServer.Bridge;
using GStockSW4.McpServer.Protocol;
using GStockSW4.McpServer.Tools;

namespace GStockSW4.McpServer;

internal static class Program
{
    static async Task<int> Main(string[] args)
    {
        if (args.Any(a => string.Equals(a, "--verify-mcp", StringComparison.OrdinalIgnoreCase)))
        {
            return await VerifyMcpEndToEndAsync();
        }

        var bridge = new PipeBridgeClient();
        var registry = new McpToolRegistry(bridge);
        var server = new McpStdioServer(registry);
        await server.RunAsync();
        return 0;
    }

    private static async Task<int> VerifyMcpEndToEndAsync()
    {
        var gstockExe = PipeBridgeClient.FindGStockExecutable()
            ?? throw new InvalidOperationException("GStockSW4.exe introuvable pour le test MCP.");
        var selfExe = Environment.ProcessPath
            ?? throw new InvalidOperationException("Impossible de localiser GStockSW4.McpServer.exe.");

        var testPipe = $"GStockSW4.AgentBridge.Verify.{Guid.NewGuid():N}";
        Process? appProc = null;
        Process? mcpProc = null;

        try
        {
            Console.Error.WriteLine($"[verify-mcp] Starting bridge host: {gstockExe}");
            // 1. Start hidden off-screen GStockSW4 UI bridge host
            appProc = new Process
            {
                StartInfo = new ProcessStartInfo(gstockExe, $"--mcp-bridge-test {testPipe}")
                {
                    WorkingDirectory = Path.GetDirectoryName(gstockExe)!,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false
                }
            };
            appProc.Start();

            bool bridgeReady = false;
            using var readyCts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            while (!readyCts.IsCancellationRequested && !appProc.HasExited)
            {
                var line = await appProc.StandardOutput.ReadLineAsync(readyCts.Token);
                if (line != null && line.StartsWith($"BRIDGE_READY:{testPipe}", StringComparison.Ordinal))
                {
                    bridgeReady = true;
                    break;
                }
            }
            if (!bridgeReady)
            {
                var stdErr = await appProc.StandardError.ReadToEndAsync();
                throw new InvalidOperationException($"GStockSW4 bridge test host failed to report BRIDGE_READY. stderr={stdErr}");
            }
            Console.Error.WriteLine("[verify-mcp] Bridge ready.");

            // 2. Spawn real GStockSW4.McpServer child speaking MCP JSON-RPC 2.0 over stdio
            mcpProc = new Process
            {
                StartInfo = new ProcessStartInfo(selfExe)
                {
                    WorkingDirectory = Path.GetDirectoryName(selfExe)!,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardInputEncoding = new UTF8Encoding(false),
                    StandardOutputEncoding = new UTF8Encoding(false),
                    UseShellExecute = false
                }
            };
            mcpProc.StartInfo.Environment["GSTOCK_MCP_PIPE"] = testPipe;
            mcpProc.Start();

            async Task<JsonElement> RpcAsync(int id, string method, object? p)
            {
                Console.Error.WriteLine($"[verify-mcp] -> {method} (id={id})");
                var reqJson = JsonSerializer.Serialize(new { jsonrpc = "2.0", id, method, @params = p });
                await mcpProc.StandardInput.WriteLineAsync(reqJson);
                await mcpProc.StandardInput.FlushAsync();

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
                var respLine = await mcpProc.StandardOutput.ReadLineAsync(cts.Token)
                    ?? throw new InvalidOperationException($"EOF waiting for RPC response to {method}");
                using var doc = JsonDocument.Parse(respLine);
                var root = doc.RootElement.Clone();
                if (root.TryGetProperty("error", out var err))
                    throw new InvalidOperationException($"RPC {method} error: {err}");
                return root.GetProperty("result");
            }

            // 3. Handshake + list tools & resources
            var initRes = await RpcAsync(1, "initialize", new { protocolVersion = "2024-11-05", clientInfo = new { name = "verify-harness", version = "1.0" } });
            if (initRes.GetProperty("serverInfo").GetProperty("name").GetString() != "gstock-sw4")
                throw new InvalidOperationException("Unexpected MCP serverInfo.name.");

            await mcpProc.StandardInput.WriteLineAsync(JsonSerializer.Serialize(new { jsonrpc = "2.0", method = "notifications/initialized" }));
            await mcpProc.StandardInput.FlushAsync();

            var toolsRes = await RpcAsync(2, "tools/list", new { });
            int toolCount = toolsRes.GetProperty("tools").GetArrayLength();
            if (toolCount < 30) throw new InvalidOperationException($"Expected >= 30 MCP tools, got {toolCount}");

            var resList = await RpcAsync(3, "resources/list", new { });
            int resCount = resList.GetProperty("resources").GetArrayLength();
            if (resCount < 5) throw new InvalidOperationException($"Expected >= 5 MCP resources, got {resCount}");

            var pageRes = await RpcAsync(4, "resources/read", new { uri = "gstock://pages" });
            if (!pageRes.GetProperty("contents")[0].GetProperty("text").GetString()!.Contains("inventaire"))
                throw new InvalidOperationException("Resource gstock://pages missing expected content.");

            // 4. Live UI Bridge via MCP tools/call
            async Task<JsonElement> CallToolAsync(int id, string name, object arguments)
            {
                var r = await RpcAsync(id, "tools/call", new { name, arguments });
                if (r.GetProperty("isError").GetBoolean())
                    throw new InvalidOperationException($"Tool {name} failed: {r.GetProperty("content")[0].GetProperty("text").GetString()}");
                return r;
            }

            var stCall = await CallToolAsync(5, "gstock_get_status", new { });
            if (!stCall.GetProperty("content")[0].GetProperty("text").GetString()!.Contains("\"appRunning\": true"))
                throw new InvalidOperationException("gstock_get_status did not report appRunning=true.");

            var navCall = await CallToolAsync(6, "gstock_navigate", new { page = "inventaire" });
            if (!navCall.GetProperty("content")[0].GetProperty("text").GetString()!.Contains("inventaire"))
                throw new InvalidOperationException("gstock_navigate did not switch to inventaire.");

            var inspCall = await CallToolAsync(7, "gstock_inspect_ui", new { max_controls = 30 });
            if (!inspCall.GetProperty("content")[0].GetProperty("text").GetString()!.Contains("controls"))
                throw new InvalidOperationException("gstock_inspect_ui returned invalid structure.");

            await CallToolAsync(8, "gstock_open_form", new { form = "ProductListForm" });
            var shotCall = await CallToolAsync(9, "gstock_screenshot", new { form = "ProductListForm" });
            var shotContent = shotCall.GetProperty("content");
            if (shotContent.GetArrayLength() < 2 || shotContent[1].GetProperty("type").GetString() != "image")
                throw new InvalidOperationException("gstock_screenshot missing inline MCP image content.");
            var shotPath = JsonDocument.Parse(shotContent[0].GetProperty("text").GetString()!).RootElement.GetProperty("path").GetString();
            if (!string.IsNullOrWhiteSpace(shotPath) && File.Exists(shotPath)) File.Delete(shotPath);
            await CallToolAsync(10, "gstock_close_form", new { form = "ProductListForm" });

            // 5. Business SQL CRUD via MCP + preview image + cleanup
            const string tempRef = "__MCP_TEST_PROD__";
            await new ProductRepository().DeleteAsync(tempRef, "AGENT");
            await CallToolAsync(11, "gstock_create_product", new { idref = tempRef, desi = "MCP TEST PRODUCT", pa = 100, pu = 120, pch = 150, qt = 10 });
            var searchRes = await CallToolAsync(12, "gstock_search_products", new { search = tempRef });
            if (!searchRes.GetProperty("content")[0].GetProperty("text").GetString()!.Contains(tempRef))
                throw new InvalidOperationException("gstock_search_products failed to find created test product.");
            await CallToolAsync(13, "gstock_delete_product", new { idref = tempRef, confirm = true });

            await using (var conn = SqlConnectionFactory.CreateConnection())
            {
                await conn.ExecuteAsync("DELETE FROM log WHERE ref = @r;", new { r = tempRef });
            }

            await CallToolAsync(14, "gstock_get_dashboard_and_stats", new { });
            var prevCall = await CallToolAsync(15, "gstock_render_preview_image", new { mode = "barcode", title = "MCP TEST", code = "613000112233", price = 150 });
            var prevContent = prevCall.GetProperty("content");
            if (prevContent.GetArrayLength() < 2 || prevContent[1].GetProperty("type").GetString() != "image")
                throw new InvalidOperationException("gstock_render_preview_image missing MCP image content.");
            var prevPath = JsonDocument.Parse(prevContent[0].GetProperty("text").GetString()!).RootElement.GetProperty("path").GetString();
            if (!string.IsNullOrWhiteSpace(prevPath) && File.Exists(prevPath)) File.Delete(prevPath);

            // Cleanly close stdio and shut down bridge host
            mcpProc.StandardInput.Close();
            using var exitCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await mcpProc.WaitForExitAsync(exitCts.Token);

            var bridgeClient = new PipeBridgeClient(testPipe);
            try { await bridgeClient.SendAsync("app.shutdown_test", null, timeoutMs: 2000); } catch { }

            Console.WriteLine($"MCP_VERIFY_OK: Tools={toolCount}, Resources={resCount}, UiBridge=OK, Screenshot=OK, BusinessCrud=OK");
            return 0;
        }
        finally
        {
            try { if (mcpProc != null && !mcpProc.HasExited) mcpProc.Kill(true); } catch { }
            try { if (appProc != null && !appProc.HasExited) appProc.Kill(true); } catch { }
            mcpProc?.Dispose();
            appProc?.Dispose();
        }
    }
}
