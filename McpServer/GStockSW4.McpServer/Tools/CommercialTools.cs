using System.Drawing.Imaging;
using System.IO;
using System.Text.Json;
using GStockSW4.Data;
using GStockSW4.McpServer.Bridge;
using GStockSW4.McpServer.Protocol;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.McpServer.Tools;

public static class CommercialTools
{
    public static IReadOnlyList<McpToolDefinition> Build(PipeBridgeClient bridge) =>
    [
        new McpToolDefinition
        {
            Name = "gstock_list_sales",
            Description = "List sales documents (Factures, Bons, Proforma, Avoir) filtered by optional date range and search string.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    from_date = new { type = "string", description = "Optional ISO date yyyy-MM-dd." },
                    to_date = new { type = "string", description = "Optional ISO date yyyy-MM-dd." },
                    search = new { type = "string" },
                    limit = new { type = "integer" }
                }
            },
            Handler = async (args, _) =>
            {
                var repo = new SalesRepository();
                DateTime? from = DateTime.TryParse(McpJson.OptStr(args, "from_date"), out var fd) ? fd : null;
                DateTime? to = DateTime.TryParse(McpJson.OptStr(args, "to_date"), out var td) ? td : null;
                var docs = await repo.GetDocumentsAsync(from, to, McpJson.OptStr(args, "search"));
                int limit = Math.Clamp(McpJson.OptInt(args, "limit", 50), 1, 200);
                var sliced = docs.Take(limit).Select(d => new
                {
                    d.NmrF,
                    d.Ref,
                    d.DateF,
                    d.Nclient,
                    d.Raison,
                    d.Typ,
                    d.Mont,
                    d.Tva,
                    d.Ttc,
                    d.Vers,
                    d.Rest,
                    d.Etat
                }).ToList();
                return McpToolCallResult.Json(new { totalMatched = docs.Count, sales = sliced });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_create_sale",
            Description = "Create a complete Sales Invoice or Bon de Livraison transactionally (deducts stock, updates client credit & cash register, optionally navigates UI to sales).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    nclient = new { type = "string", description = "Client code (default 0001)." },
                    typ = new { type = "string", description = "'bon', 'Facture', or 'Proforma' (default 'bon')." },
                    paid = new { type = "number", description = "Amount paid now (Vers)." },
                    navigate_ui = new { type = "boolean", description = "If true and GStockSW4 UI is running, open ModifieruneCommande afterwards." },
                    lines = new
                    {
                        type = "array",
                        description = "Sale items: [{ idref, qty, unit_price? }].",
                        items = new
                        {
                            type = "object",
                            properties = new
                            {
                                idref = new { type = "string" },
                                qty = new { type = "number" },
                                unit_price = new { type = "number" }
                            },
                            required = new[] { "idref", "qty" }
                        }
                    }
                },
                required = new[] { "lines" }
            },
            Handler = async (args, ct) =>
            {
                var clientCode = McpJson.OptStr(args, "nclient") ?? "0001";
                var clientRepo = new ClientRepository();
                var client = await clientRepo.GetByCodeAsync(clientCode)
                    ?? throw new InvalidOperationException($"Client '{clientCode}' introuvable.");

                var prodRepo = new ProductRepository();
                var saleLines = new List<SaleLine>();
                if (!args.TryGetProperty("lines", out var linesEl) || linesEl.ValueKind != JsonValueKind.Array || linesEl.GetArrayLength() == 0)
                    throw new InvalidOperationException("Au moins une ligne produit est requise dans 'lines'.");

                foreach (var item in linesEl.EnumerateArray())
                {
                    var idref = McpJson.ReqStr(item, "idref");
                    var prod = await prodRepo.GetByRefAsync(idref)
                        ?? throw new InvalidOperationException($"Produit '{idref}' introuvable.");
                    double qty = McpJson.OptDouble(item, "qty", 1);
                    decimal pv = item.TryGetProperty("unit_price", out _)
                        ? McpJson.OptDecimal(item, "unit_price", prod.Pch)
                        : (prod.Pch > 0 ? prod.Pch : prod.Pu);

                    saleLines.Add(new SaleLine
                    {
                        Idref = prod.Idref,
                        Nomp = prod.Desi,
                        Pv = pv,
                        Pa = prod.Pa,
                        Qv = qty,
                        Uv = 0
                    });
                }

                var doc = await new SalesRepository().CreateAsync(new SaleDocument
                {
                    DateF = DateTime.Today,
                    Nclient = client.Nclient,
                    Raison = client.Raison,
                    Typ = McpJson.OptStr(args, "typ") ?? "bon",
                    Vers = McpJson.OptDecimal(args, "paid", 0m)
                }, saleLines, "AGENT");

                if (McpJson.OptBool(args, "navigate_ui", false) && await bridge.IsAppReachableAsync(ct))
                    await bridge.SendAsync("ui.navigate", new { page = "ModifieruneCommande" }, ct: ct);

                return McpToolCallResult.Json(new { created = true, doc.NmrF, doc.Ref, doc.Ttc, doc.Vers, doc.Rest });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_create_purchase",
            Description = "Create a supplier Purchase Receipt transactionally (increases stock, updates product cost & supplier balance).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    nfour = new { type = "string", description = "Supplier code (default 0001)." },
                    typ = new { type = "string", description = "'bon' or 'Facture' (default 'bon')." },
                    paid = new { type = "number", description = "Amount paid to supplier." },
                    lines = new
                    {
                        type = "array",
                        items = new
                        {
                            type = "object",
                            properties = new
                            {
                                idref = new { type = "string" },
                                qty = new { type = "number" },
                                buy_price = new { type = "number" }
                            },
                            required = new[] { "idref", "qty" }
                        }
                    }
                },
                required = new[] { "lines" }
            },
            Handler = async (args, ct) =>
            {
                var nfour = McpJson.OptStr(args, "nfour") ?? "0001";
                var sup = await new SupplierRepository().GetByCodeAsync(nfour)
                    ?? throw new InvalidOperationException($"Fournisseur '{nfour}' introuvable.");

                var prodRepo = new ProductRepository();
                var buyLines = new List<PurchaseLine>();
                if (!args.TryGetProperty("lines", out var linesEl) || linesEl.ValueKind != JsonValueKind.Array || linesEl.GetArrayLength() == 0)
                    throw new InvalidOperationException("Au moins une ligne est requise dans 'lines'.");

                foreach (var item in linesEl.EnumerateArray())
                {
                    var idref = McpJson.ReqStr(item, "idref");
                    var prod = await prodRepo.GetByRefAsync(idref)
                        ?? throw new InvalidOperationException($"Produit '{idref}' introuvable.");
                    buyLines.Add(new PurchaseLine
                    {
                        Idref = prod.Idref,
                        Nomp = prod.Desi,
                        Pe = item.TryGetProperty("buy_price", out _) ? McpJson.OptDecimal(item, "buy_price", prod.Pa) : prod.Pa,
                        Qe = McpJson.OptDouble(item, "qty", 1),
                        Ue = 0,
                        Pv1 = prod.Pu,
                        Pv2 = prod.Pch
                    });
                }

                var doc = await new PurchaseRepository().CreateAsync(new PurchaseDocument
                {
                    DateR = DateTime.Today,
                    Nfour = sup.Nfour,
                    Raison = sup.Raison,
                    Typ = McpJson.OptStr(args, "typ") ?? "bon",
                    Vers = McpJson.OptDecimal(args, "paid", 0m)
                }, buyLines, "AGENT");

                return McpToolCallResult.Json(new { created = true, doc.NmrR, doc.Ref, doc.Ttc, doc.Vers, doc.Rest });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_create_pos_sale",
            Description = "Complete a POS Counter ticket sale (Vente Comptoir) transactionally.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    nclient = new { type = "string", description = "Client code (default 0001)." },
                    paid = new { type = "number" },
                    lines = new
                    {
                        type = "array",
                        items = new
                        {
                            type = "object",
                            properties = new
                            {
                                idref = new { type = "string" },
                                qty = new { type = "number" },
                                unit_price = new { type = "number" }
                            },
                            required = new[] { "idref", "qty" }
                        }
                    }
                },
                required = new[] { "lines" }
            },
            Handler = async (args, ct) =>
            {
                var nclient = McpJson.OptStr(args, "nclient") ?? "0001";
                var client = await new ClientRepository().GetByCodeAsync(nclient);
                var prodRepo = new ProductRepository();
                var posLines = new List<PosLine>();

                if (!args.TryGetProperty("lines", out var linesEl) || linesEl.ValueKind != JsonValueKind.Array || linesEl.GetArrayLength() == 0)
                    throw new InvalidOperationException("Au moins une ligne est requise.");

                foreach (var item in linesEl.EnumerateArray())
                {
                    var idref = McpJson.ReqStr(item, "idref");
                    var prod = await prodRepo.GetByRefAsync(idref)
                        ?? throw new InvalidOperationException($"Produit '{idref}' introuvable.");
                    decimal pv = item.TryGetProperty("unit_price", out _)
                        ? McpJson.OptDecimal(item, "unit_price", prod.Pch)
                        : (prod.Pch > 0 ? prod.Pch : prod.Pu);

                    posLines.Add(new PosLine
                    {
                        Idref = prod.Idref,
                        Nomp = prod.Desi,
                        Cb = prod.Barcod,
                        Pv = pv,
                        Pa = prod.Pa,
                        Qv = McpJson.OptDouble(item, "qty", 1),
                        Uv = 0
                    });
                }

                var doc = await new PosRepository().CompleteSaleAsync(new PosDocument
                {
                    DateF = DateTime.Today,
                    Nclient = nclient,
                    Raison = client?.Raison ?? "CLIENTCOMPTOIR",
                    Vers = McpJson.OptDecimal(args, "paid", 0m)
                }, posLines, "AGENT", 1);

                return McpToolCallResult.Json(new { created = true, doc.NmrF, doc.Ref, doc.Mont, doc.Vers, doc.Rest });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_add_cash_or_expense",
            Description = "Record either a Cash Register inflow/outflow (caisse) or a daily Expense (frais).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    kind = new { type = "string", description = "'cash_in', 'cash_out', or 'expense'." },
                    amount = new { type = "number", description = "Positive amount in currency." },
                    label = new { type = "string", description = "Description / motif." },
                    category = new { type = "string", description = "Optional type/category." }
                },
                required = new[] { "kind", "amount", "label" }
            },
            Handler = async (args, _) =>
            {
                var kind = McpJson.ReqStr(args, "kind");
                decimal amount = Math.Abs(McpJson.OptDecimal(args, "amount", 0m));
                if (amount <= 0) throw new InvalidOperationException("Le montant doit être positif.");
                var label = McpJson.ReqStr(args, "label");
                var cat = McpJson.OptStr(args, "category");

                if (string.Equals(kind, "expense", StringComparison.OrdinalIgnoreCase))
                {
                    int id = await new ExpenseRepository().AddExpenseAsync(new ExpenseEntry
                    {
                        Desi = label,
                        Typ = cat ?? "Dépense",
                        Qte = 1,
                        Prix = amount,
                        Dat = DateTime.Today
                    }, "AGENT");
                    return McpToolCallResult.Json(new { recorded = true, kind = "expense", id, amount });
                }

                decimal signed = string.Equals(kind, "cash_out", StringComparison.OrdinalIgnoreCase) ? -amount : amount;
                int cashId = await new CashRegisterRepository().AddEntryAsync(new CashEntry
                {
                    Nm = "AGENT",
                    Typ = cat ?? (signed > 0 ? "Apport" : "Retrait"),
                    Mon = signed,
                    Tex = label,
                    Dat = DateTime.Today
                }, "AGENT");
                return McpToolCallResult.Json(new { recorded = true, kind, id = cashId, amount = signed });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_get_dashboard_and_stats",
            Description = "Get live GStockSW4 dashboard KPIs plus detailed financial statistics (sales, purchases, profit, expenses, TVA, credits) for a date range.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    from_date = new { type = "string", description = "Start date yyyy-MM-dd (default first day of current month)." },
                    to_date = new { type = "string", description = "End date yyyy-MM-dd (default today)." }
                }
            },
            Handler = async (args, _) =>
            {
                DateTime today = DateTime.Today;
                DateTime from = DateTime.TryParse(McpJson.OptStr(args, "from_date"), out var fd)
                    ? fd
                    : new DateTime(today.Year, today.Month, 1);
                DateTime to = DateTime.TryParse(McpJson.OptStr(args, "to_date"), out var td)
                    ? td
                    : today;

                var dash = await new DashboardRepository().GetMetricsAsync();
                var statsRepo = new StatisticsRepository();
                var summary = await statsRepo.GetFinancialSummaryAsync(from, to);
                var topClients = await statsRepo.GetTopClientsAsync(5);

                return McpToolCallResult.Json(new { periodFrom = from, periodTo = to, dashboard = dash, financialSummary = summary, topClients });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_get_audit_logs",
            Description = "Read recent system audit log entries from [log] with optional search filter.",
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
                var logs = await new LogRepository().GetLogsAsync(
                    McpJson.OptStr(args, "search"),
                    Math.Clamp(McpJson.OptInt(args, "limit", 50), 1, 500));
                return McpToolCallResult.Json(new { count = logs.Count, logs });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_render_preview_image",
            Description = "Render a PNG preview of either a sale invoice (mode='sale', nmr_f required) or a product barcode label (mode='barcode', title + code + price).",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    mode = new { type = "string", description = "'sale' or 'barcode'." },
                    nmr_f = new { type = "string", description = "Sale document number for mode='sale'." },
                    arabic = new { type = "boolean", description = "Arabic layout for sale preview." },
                    title = new { type = "string", description = "Label title for mode='barcode'." },
                    code = new { type = "string", description = "Barcode text for mode='barcode'." },
                    price = new { type = "number", description = "Price for mode='barcode'." }
                },
                required = new[] { "mode" }
            },
            Handler = async (args, _) =>
            {
                var mode = McpJson.ReqStr(args, "mode");
                var outDir = Path.Combine(Path.GetTempPath(), "GStockSW4_MCP");
                Directory.CreateDirectory(outDir);
                string filePath = Path.Combine(outDir, $"preview_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");

                using System.Drawing.Bitmap bmp = string.Equals(mode, "barcode", StringComparison.OrdinalIgnoreCase)
                    ? BarcodeRenderer.RenderTicketBitmap(
                        McpJson.OptStr(args, "title") ?? "ARTICLE GSTOCK",
                        McpJson.OptStr(args, "code") ?? "613000112233",
                        McpJson.OptDecimal(args, "price", 100m),
                        TicketSize.Medium5x3)
                    : await RenderSaleBmpAsync(
                        McpJson.ReqStr(args, "nmr_f"),
                        McpJson.OptBool(args, "arabic", false));

                bmp.Save(filePath, ImageFormat.Png);
                using var ms = new MemoryStream();
                bmp.Save(ms, ImageFormat.Png);
                var b64 = Convert.ToBase64String(ms.ToArray());
                return McpToolCallResult.ImageAndJson(new { path = filePath, width = bmp.Width, height = bmp.Height, mode }, b64);
            }
        }
    ];

    private static async Task<System.Drawing.Bitmap> RenderSaleBmpAsync(string nmrF, bool arabic)
    {
        try
        {
            if (!SessionService.Instance.IsConnected)
                await SessionService.Instance.InitializeAsync();
            await SessionService.Instance.ReloadCompanyAsync();
            await SessionService.Instance.ReloadSettingsAsync();
        }
        catch { }

        var salesRepo = new SalesRepository();
        var doc = await salesRepo.GetDocumentByNumberAsync(nmrF)
            ?? throw new InvalidOperationException($"Document vente '{nmrF}' introuvable.");
        var lines = await salesRepo.GetLinesAsync(nmrF);
        return PrintService.RenderSalePreviewBitmap(doc, lines, new PrintOptions
        {
            PaperSize = "A4",
            ArabicMode = arabic
        });
    }
}
