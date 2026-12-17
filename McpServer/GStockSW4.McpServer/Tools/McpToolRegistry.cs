using System.Text.Json;
using GStockSW4.Data;
using GStockSW4.McpServer.Bridge;
using GStockSW4.McpServer.Protocol;
using GStockSW4.Services;

namespace GStockSW4.McpServer.Tools;

/// <summary>
/// Central registry combining UI automation tools, SQL commercial tools, and read-only MCP resources.
/// </summary>
public sealed class McpToolRegistry
{
    private readonly Dictionary<string, McpToolDefinition> _tools;
    private readonly Dictionary<string, McpResourceDefinition> _resources;

    public IReadOnlyCollection<McpToolDefinition> Tools => _tools.Values;
    public IReadOnlyCollection<McpResourceDefinition> Resources => _resources.Values;

    public McpToolRegistry(PipeBridgeClient bridge)
    {
        var allTools = new List<McpToolDefinition>();
        allTools.AddRange(UiTools.Build(bridge));
        allTools.AddRange(InventoryTools.Build());
        allTools.AddRange(PartnerTools.Build());
        allTools.AddRange(CommercialTools.Build(bridge));

        _tools = allTools.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);

        var resourceList = new McpResourceDefinition[]
        {
            new()
            {
                Uri = "gstock://status",
                Name = "GStockSW4 Application Status",
                Description = "Current state of the desktop UI bridge, active user, and active page.",
                Reader = async ct =>
                {
                    if (!await bridge.IsAppReachableAsync(ct))
                        return JsonSerializer.Serialize(new { appRunning = false }, McpJson.IndentedOptions);
                    var st = await bridge.SendAsync("app.status", null, ct: ct);
                    return JsonSerializer.Serialize(st, McpJson.IndentedOptions);
                }
            },
            new()
            {
                Uri = "gstock://dashboard",
                Name = "Live Dashboard KPIs",
                Description = "Counts of sales, products, purchases, clients, suppliers, and cash balance.",
                Reader = async _ =>
                {
                    var metrics = await new DashboardRepository().GetMetricsAsync();
                    return JsonSerializer.Serialize(metrics, McpJson.IndentedOptions);
                }
            },
            new()
            {
                Uri = "gstock://pages",
                Name = "Navigable Pages Catalog",
                Description = "All 27 pages inside GStockSW4 with aliases and descriptions.",
                Reader = _ => Task.FromResult(JsonSerializer.Serialize(AgentUiController.PageCatalog, McpJson.IndentedOptions))
            },
            new()
            {
                Uri = "gstock://forms",
                Name = "Secondary Forms Catalog",
                Description = "Registered WinForms secondary dialogs available in GStockSW4.",
                Reader = async ct =>
                {
                    if (await bridge.IsAppReachableAsync(ct))
                    {
                        var forms = await bridge.SendAsync("ui.list_forms", null, ct: ct);
                        return JsonSerializer.Serialize(forms, McpJson.IndentedOptions);
                    }
                    return JsonSerializer.Serialize(new { note = "Start GStockSW4 to query live form list." }, McpJson.IndentedOptions);
                }
            },
            new()
            {
                Uri = "gstock://company",
                Name = "Company Profile & App Settings",
                Description = "Company header info and active TVA/currency/printing configuration.",
                Reader = async _ =>
                {
                    var company = await new CompanyRepository().GetCompanyAsync();
                    var settings = await new SettingsRepository().GetSettingsAsync();
                    return JsonSerializer.Serialize(new { company, settings }, McpJson.IndentedOptions);
                }
            }
        };

        _resources = resourceList.ToDictionary(r => r.Uri, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<McpToolCallResult> InvokeToolAsync(string name, JsonElement args, CancellationToken ct)
    {
        if (!_tools.TryGetValue(name, out var tool))
            throw new InvalidOperationException($"Outil MCP inconnu : '{name}'.");
        return await tool.Handler(args, ct);
    }

    public async Task<(string MimeType, string Content)> ReadResourceAsync(string uri, CancellationToken ct)
    {
        if (!_resources.TryGetValue(uri, out var res))
            throw new InvalidOperationException($"Ressource MCP inconnue : '{uri}'.");
        return (res.MimeType, await res.Reader(ct));
    }
}
