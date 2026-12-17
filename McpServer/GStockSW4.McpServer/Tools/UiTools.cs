using GStockSW4.McpServer.Bridge;
using GStockSW4.McpServer.Protocol;

namespace GStockSW4.McpServer.Tools;

public static class UiTools
{
    public static IReadOnlyList<McpToolDefinition> Build(PipeBridgeClient bridge) =>
    [
        new McpToolDefinition
        {
            Name = "gstock_get_status",
            Description = "Get live status of the GStockSW4 desktop app (running state, user login, license, SQL/network mode, active page, open forms).",
            InputSchema = new { type = "object", properties = new { } },
            Handler = async (_, ct) =>
            {
                if (!await bridge.IsAppReachableAsync(ct))
                {
                    return McpToolCallResult.Json(new
                    {
                        appRunning = false,
                        message = "GStockSW4.exe n'est pas encore ouvert. Appelez gstock_launch_app pour le démarrer."
                    });
                }
                return McpToolCallResult.Json(await bridge.SendAsync("app.status", null, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_launch_app",
            Description = "Launch GStockSW4.exe if it is not running and wait until its UI automation bridge is ready.",
            InputSchema = new { type = "object", properties = new { } },
            Handler = async (_, ct) =>
            {
                var (launched, path, status) = await bridge.LaunchAppAsync(ct);
                return McpToolCallResult.Json(new { launched, exePath = path, status });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_login",
            Description = "Sign into GStockSW4 desktop session using an account from [account] table (e.g. ADMIN) and open the Home dashboard.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    username = new { type = "string", description = "Username (e.g. ADMIN)." },
                    password = new { type = "string", description = "Account password (empty string if none)." }
                },
                required = new[] { "username" }
            },
            Handler = async (args, ct) =>
            {
                var username = McpJson.ReqStr(args, "username");
                var password = McpJson.OptStr(args, "password") ?? string.Empty;
                return McpToolCallResult.Json(await bridge.SendAsync("app.login", new { username, password }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_list_screens",
            Description = "List all 27 navigable GStockSW4 pages (with aliases) and all registered secondary forms/dialogs.",
            InputSchema = new { type = "object", properties = new { } },
            Handler = async (_, ct) =>
            {
                var pages = await bridge.SendAsync("ui.list_pages", null, ct: ct);
                var forms = await bridge.SendAsync("ui.list_forms", null, ct: ct);
                return McpToolCallResult.Json(new { pages, forms });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_navigate",
            Description = "Navigate the live GStockSW4 window to a page by exact key or friendly alias (e.g. Home, AjouteruneCommande, Achat, inventaire, vente, produits, stock, camion, stats, logs, admin).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    page = new { type = "string", description = "Exact PageKey or alias from gstock_list_screens." }
                },
                required = new[] { "page" }
            },
            Handler = async (args, ct) =>
            {
                var page = McpJson.ReqStr(args, "page");
                return McpToolCallResult.Json(await bridge.SendAsync("ui.navigate", new { page }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_open_form",
            Description = "Open any secondary GStockSW4 form/dialog non-blockingly on screen (e.g. PosCounterForm, ProductListForm, ClientManagementForm, CashRegisterForm, SettingsForm, NetworkConfigForm).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    form = new { type = "string", description = "Registered Form key from gstock_list_screens." }
                },
                required = new[] { "form" }
            },
            Handler = async (args, ct) =>
            {
                var form = McpJson.ReqStr(args, "form");
                return McpToolCallResult.Json(await bridge.SendAsync("ui.open_form", new { form }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_close_form",
            Description = "Close an open secondary form/dialog (or the topmost open dialog if form is omitted).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    form = new { type = "string", description = "Optional Form key to close." }
                }
            },
            Handler = async (args, ct) =>
            {
                var form = McpJson.OptStr(args, "form");
                return McpToolCallResult.Json(await bridge.SendAsync("ui.close_form", new { form }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_inspect_ui",
            Description = "Inspect all visible interactive controls (buttons, textboxes, combos, grids, checkboxes, labels) on the active form or page.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    form = new { type = "string", description = "Optional open Form key; defaults to topmost open dialog or active MainForm page." },
                    max_controls = new { type = "integer", description = "Maximum controls to return (default 120)." }
                }
            },
            Handler = async (args, ct) =>
            {
                var form = McpJson.OptStr(args, "form");
                int maxControls = McpJson.OptInt(args, "max_controls", 120);
                return McpToolCallResult.Json(await bridge.SendAsync("ui.inspect", new { form, maxControls }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_set_control_value",
            Description = "Set the text, selection, boolean toggle, numeric value, or date on any named control in the active form/page.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    control = new { type = "string", description = "Exact control Name from gstock_inspect_ui." },
                    value = new { type = "string", description = "New value as string." },
                    form = new { type = "string", description = "Optional target Form key." }
                },
                required = new[] { "control", "value" }
            },
            Handler = async (args, ct) =>
            {
                var control = McpJson.ReqStr(args, "control");
                var value = McpJson.OptStr(args, "value") ?? string.Empty;
                var form = McpJson.OptStr(args, "form");
                return McpToolCallResult.Json(await bridge.SendAsync("ui.set_value", new { control, value, form }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_click_control",
            Description = "Click a visible button or interactive control by control Name or caption Text.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    control = new { type = "string", description = "Control Name or exact visible caption text." },
                    form = new { type = "string", description = "Optional target Form key." }
                },
                required = new[] { "control" }
            },
            Handler = async (args, ct) =>
            {
                var control = McpJson.ReqStr(args, "control");
                var form = McpJson.OptStr(args, "form");
                return McpToolCallResult.Json(await bridge.SendAsync("ui.click", new { control, form }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_read_grid",
            Description = "Read columns and rows from a DataGridView on the active page or form.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    grid = new { type = "string", description = "Optional grid Name (uses first visible DataGridView if omitted)." },
                    limit = new { type = "integer", description = "Max rows to return (default 50)." },
                    form = new { type = "string", description = "Optional target Form key." }
                }
            },
            Handler = async (args, ct) =>
            {
                var grid = McpJson.OptStr(args, "grid");
                int limit = McpJson.OptInt(args, "limit", 50);
                var form = McpJson.OptStr(args, "form");
                return McpToolCallResult.Json(await bridge.SendAsync("ui.read_grid", new { grid, limit, form }, ct: ct));
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_screenshot",
            Description = "Capture a live PNG screenshot of GStockSW4's MainForm or open dialog, returning both file path and inline MCP image.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    form = new { type = "string", description = "Optional open Form key; defaults to topmost form/MainForm." }
                }
            },
            Handler = async (args, ct) =>
            {
                var form = McpJson.OptStr(args, "form");
                var data = await bridge.SendAsync("ui.screenshot", new { form }, ct: ct);
                var path = data.GetProperty("path").GetString() ?? string.Empty;
                int w = data.GetProperty("width").GetInt32();
                int h = data.GetProperty("height").GetInt32();
                var b64 = data.GetProperty("base64Png").GetString() ?? string.Empty;
                return McpToolCallResult.ImageAndJson(new { path, width = w, height = h }, b64);
            }
        }
    ];
}
