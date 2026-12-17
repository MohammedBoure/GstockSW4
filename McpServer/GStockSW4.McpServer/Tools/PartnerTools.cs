using GStockSW4.Data;
using GStockSW4.McpServer.Protocol;
using GStockSW4.Models;

namespace GStockSW4.McpServer.Tools;

public static class PartnerTools
{
    public static IReadOnlyList<McpToolDefinition> Build() =>
    [
        new McpToolDefinition
        {
            Name = "gstock_search_clients",
            Description = "Search clients by name/code and return balances (Mon, Ver, Res, Credit).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    search = new { type = "string", description = "Optional client name or code filter." },
                    limit = new { type = "integer", description = "Max rows (default 50)." }
                }
            },
            Handler = async (args, _) =>
            {
                var repo = new ClientRepository();
                var clients = await repo.GetAllAsync(McpJson.OptStr(args, "search"));
                int limit = Math.Clamp(McpJson.OptInt(args, "limit", 50), 1, 200);
                var sliced = clients.Take(limit).Select(c => new
                {
                    c.Nclient,
                    c.Raison,
                    c.Tel,
                    c.Adr,
                    c.Mon,
                    c.Ver,
                    c.Res,
                    Credit = c.Mon + c.Res - c.Ver
                }).ToList();
                return McpToolCallResult.Json(new { totalMatched = clients.Count, clients = sliced });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_create_client",
            Description = "Create a new client in [client] (auto-generates client code if omitted).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    raison = new { type = "string", description = "Client full name / company name." },
                    nclient = new { type = "string", description = "Optional client code." },
                    tel = new { type = "string" },
                    adr = new { type = "string" },
                    rc = new { type = "string" },
                    mf = new { type = "string" }
                },
                required = new[] { "raison" }
            },
            Handler = async (args, _) =>
            {
                var repo = new ClientRepository();
                var code = McpJson.OptStr(args, "nclient") ?? await repo.GetNextCodeAsync();
                var c = new Client
                {
                    Nclient = code,
                    Raison = McpJson.ReqStr(args, "raison"),
                    Tel = McpJson.OptStr(args, "tel") ?? string.Empty,
                    Adr = McpJson.OptStr(args, "adr") ?? string.Empty,
                    Rc = McpJson.OptStr(args, "rc") ?? string.Empty,
                    Mf = McpJson.OptStr(args, "mf") ?? string.Empty
                };
                await repo.AddAsync(c, "AGENT");
                return McpToolCallResult.Json(new { created = true, c.Nclient, c.Raison });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_add_client_payment",
            Description = "Record a client payment (Versement) or manual credit adjustment and update cash register.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    nclient = new { type = "string", description = "Client code (e.g. 0001)." },
                    amount = new { type = "number", description = "Positive payment or credit amount." },
                    kind = new { type = "string", description = "'payment' (Versement) or 'credit' (Manuel)." },
                    mode = new { type = "string", description = "Payment mode (default Espèce)." },
                    remark = new { type = "string", description = "Optional note." }
                },
                required = new[] { "nclient", "amount" }
            },
            Handler = async (args, _) =>
            {
                var repo = new ClientRepository();
                var code = McpJson.ReqStr(args, "nclient");
                var amount = McpJson.OptDecimal(args, "amount", 0m);
                if (amount <= 0) throw new InvalidOperationException("Le montant doit être supérieur à 0.");
                var kind = McpJson.OptStr(args, "kind") ?? "payment";
                var mode = McpJson.OptStr(args, "mode") ?? "Espèce";
                var remark = McpJson.OptStr(args, "remark") ?? "Saisie via Agent MCP";

                int idcr = string.Equals(kind, "credit", StringComparison.OrdinalIgnoreCase)
                    ? await repo.AddManualCreditAsync(code, amount, mode, remark, "AGENT")
                    : await repo.AddPaymentAsync(code, amount, mode, remark, "AGENT");

                var bal = await repo.GetBalanceSummaryAsync(code);
                return McpToolCallResult.Json(new { recorded = true, idcr, nclient = code, newCredit = bal.Credit });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_search_suppliers",
            Description = "Search suppliers by name/code and show current balances.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    search = new { type = "string" },
                    limit = new { type = "integer" }
                }
            },
            Handler = async (args, _) =>
            {
                var repo = new SupplierRepository();
                var list = await repo.GetAllAsync(McpJson.OptStr(args, "search"));
                int limit = Math.Clamp(McpJson.OptInt(args, "limit", 50), 1, 200);
                var sliced = list.Take(limit).Select(s => new
                {
                    s.Nfour,
                    s.Raison,
                    s.Tel,
                    s.Adr,
                    s.Mon,
                    s.Ver,
                    s.Res,
                    Credit = s.Mon + s.Res - s.Ver
                }).ToList();
                return McpToolCallResult.Json(new { totalMatched = list.Count, suppliers = sliced });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_create_supplier",
            Description = "Create a new supplier in [fournisseur] (auto-generates code if omitted).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    raison = new { type = "string" },
                    nfour = new { type = "string" },
                    tel = new { type = "string" },
                    adr = new { type = "string" }
                },
                required = new[] { "raison" }
            },
            Handler = async (args, _) =>
            {
                var repo = new SupplierRepository();
                var code = McpJson.OptStr(args, "nfour") ?? await repo.GetNextCodeAsync();
                var s = new Supplier
                {
                    Nfour = code,
                    Raison = McpJson.ReqStr(args, "raison"),
                    Tel = McpJson.OptStr(args, "tel") ?? string.Empty,
                    Adr = McpJson.OptStr(args, "adr") ?? string.Empty
                };
                await repo.AddAsync(s, "AGENT");
                return McpToolCallResult.Json(new { created = true, s.Nfour, s.Raison });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_add_supplier_payment",
            Description = "Record a payment (Versement) to a supplier and update [fcredit] & [caisse].",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    nfour = new { type = "string" },
                    amount = new { type = "number" },
                    mode = new { type = "string" },
                    remark = new { type = "string" }
                },
                required = new[] { "nfour", "amount" }
            },
            Handler = async (args, _) =>
            {
                var repo = new SupplierRepository();
                var code = McpJson.ReqStr(args, "nfour");
                var amount = McpJson.OptDecimal(args, "amount", 0m);
                if (amount <= 0) throw new InvalidOperationException("Le montant doit être supérieur à 0.");

                int idcr = await repo.AddPaymentAsync(
                    code,
                    amount,
                    McpJson.OptStr(args, "mode") ?? "Espèce",
                    McpJson.OptStr(args, "remark") ?? "Paiement fournisseur MCP",
                    "AGENT");

                var bal = await repo.GetBalanceSummaryAsync(code);
                return McpToolCallResult.Json(new { recorded = true, idcr, nfour = code, newCredit = bal.Credit });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_list_trucks",
            Description = "List registered delivery trucks (Camions) along with driver, plate number, and credit balance.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    search = new { type = "string" }
                }
            },
            Handler = async (args, _) =>
            {
                var repo = new TruckRepository();
                var trucks = await repo.GetAllAsync(McpJson.OptStr(args, "search"));
                var items = new List<object>();
                foreach (var t in trucks)
                {
                    var bal = await repo.GetBalanceSummaryAsync(t.Idca);
                    items.Add(new
                    {
                        t.Idca,
                        t.Driver,
                        t.Seller,
                        t.Matricule,
                        t.Teld,
                        bal.Credit
                    });
                }
                return McpToolCallResult.Json(new { count = items.Count, trucks = items });
            }
        }
    ];
}
