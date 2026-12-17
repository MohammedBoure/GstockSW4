using GStockSW4.Data;
using GStockSW4.McpServer.Protocol;
using GStockSW4.Models;

namespace GStockSW4.McpServer.Tools;

public static class InventoryTools
{
    public static IReadOnlyList<McpToolDefinition> Build() =>
    [
        new McpToolDefinition
        {
            Name = "gstock_search_products",
            Description = "Search products in catalog by name/reference or exact barcode, optionally filtering low-stock items.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    search = new { type = "string", description = "Search text for reference or designation." },
                    barcode = new { type = "string", description = "Exact barcode lookup." },
                    low_stock_only = new { type = "boolean", description = "If true, return only items where Qt <= Alert." },
                    limit = new { type = "integer", description = "Max items to return (default 50)." }
                }
            },
            Handler = async (args, _) =>
            {
                var repo = new ProductRepository();
                var search = McpJson.OptStr(args, "search");
                var barcode = McpJson.OptStr(args, "barcode");
                bool lowOnly = McpJson.OptBool(args, "low_stock_only", false);
                int limit = Math.Clamp(McpJson.OptInt(args, "limit", 50), 1, 500);

                var items = await repo.GetAllAsync(search, barcode);
                if (lowOnly)
                    items = items.Where(p => p.Qt <= p.Alert).ToList();

                var sliced = items.Take(limit).Select(p => new
                {
                    p.Idref,
                    p.Desi,
                    p.Barcod,
                    p.Typ,
                    p.Mar,
                    p.Pa,
                    p.Pu,
                    p.Pch,
                    p.Qt,
                    p.U,
                    p.Qu,
                    p.Alert,
                    p.Mesu
                }).ToList();

                return McpToolCallResult.Json(new { totalMatched = items.Count, returned = sliced.Count, products = sliced });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_create_product",
            Description = "Create a new product in GStockSW4 [product] catalog (auto-generates reference if omitted) and writes an AGENT audit log entry.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    idref = new { type = "string", description = "Optional unique product reference; auto-generated if omitted." },
                    desi = new { type = "string", description = "Product name / designation." },
                    barcod = new { type = "string", description = "Primary barcode." },
                    pa = new { type = "number", description = "Purchase cost price (Prix d'achat)." },
                    pu = new { type = "number", description = "Wholesale selling price (Prix gros)." },
                    pch = new { type = "number", description = "Retail selling price (Prix détail)." },
                    qt = new { type = "number", description = "Initial stock quantity." },
                    qu = new { type = "integer", description = "Units per box/colis (default 1)." },
                    alert = new { type = "number", description = "Minimum stock alert threshold (default 1)." },
                    typ = new { type = "string", description = "Family / category." },
                    mar = new { type = "string", description = "Brand / marque." }
                },
                required = new[] { "desi" }
            },
            Handler = async (args, _) =>
            {
                var repo = new ProductRepository();
                var (nextIdp, nextRef) = await repo.GetNextIdpAndRefAsync();
                var idref = McpJson.OptStr(args, "idref") ?? nextRef;
                if (await repo.ReferenceExistsAsync(idref))
                    throw new InvalidOperationException($"Référence produit '{idref}' existe déjà.");

                var prod = new Product
                {
                    Idp = nextIdp,
                    Idref = idref,
                    Desi = McpJson.ReqStr(args, "desi"),
                    Barcod = McpJson.OptStr(args, "barcod") ?? string.Empty,
                    Pa = McpJson.OptDecimal(args, "pa", 0m),
                    Pu = McpJson.OptDecimal(args, "pu", 0m),
                    Pch = McpJson.OptDecimal(args, "pch", 0m),
                    Qt = McpJson.OptDouble(args, "qt", 0),
                    Qu = (short)Math.Clamp(McpJson.OptInt(args, "qu", 1), 1, short.MaxValue),
                    Alert = McpJson.OptDouble(args, "alert", 1),
                    Typ = McpJson.OptStr(args, "typ") ?? string.Empty,
                    Mar = McpJson.OptStr(args, "mar") ?? string.Empty
                };

                await repo.AddAsync(prod, "AGENT");
                return McpToolCallResult.Json(new { created = true, idref = prod.Idref, desi = prod.Desi, qt = prod.Qt });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_update_product",
            Description = "Update fields of an existing product identified by idref.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    idref = new { type = "string" },
                    desi = new { type = "string" },
                    barcod = new { type = "string" },
                    pa = new { type = "number" },
                    pu = new { type = "number" },
                    pch = new { type = "number" },
                    qt = new { type = "number" },
                    alert = new { type = "number" }
                },
                required = new[] { "idref" }
            },
            Handler = async (args, ct) =>
            {
                var repo = new ProductRepository();
                var idref = McpJson.ReqStr(args, "idref");
                var p = await repo.GetByRefAsync(idref)
                    ?? throw new InvalidOperationException($"Produit '{idref}' introuvable.");

                if (McpJson.OptStr(args, "desi") is { } d) p.Desi = d;
                if (McpJson.OptStr(args, "barcod") is { } b) p.Barcod = b;
                if (args.TryGetProperty("pa", out _)) p.Pa = McpJson.OptDecimal(args, "pa", p.Pa);
                if (args.TryGetProperty("pu", out _)) p.Pu = McpJson.OptDecimal(args, "pu", p.Pu);
                if (args.TryGetProperty("pch", out _)) p.Pch = McpJson.OptDecimal(args, "pch", p.Pch);
                if (args.TryGetProperty("qt", out _)) p.Qt = McpJson.OptDouble(args, "qt", p.Qt);
                if (args.TryGetProperty("alert", out _)) p.Alert = McpJson.OptDouble(args, "alert", p.Alert);

                await repo.UpdateAsync(p, "AGENT");
                return McpToolCallResult.Json(new { updated = true, p.Idref, p.Desi, p.Pa, p.Pu, p.Pch, p.Qt });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_delete_product",
            Description = "Delete a product by idref. Requires confirm=true as safety confirmation.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    idref = new { type = "string" },
                    confirm = new { type = "boolean", description = "Must be true to execute deletion." }
                },
                required = new[] { "idref", "confirm" }
            },
            Handler = async (args, _) =>
            {
                var idref = McpJson.ReqStr(args, "idref");
                if (!McpJson.OptBool(args, "confirm", false))
                    throw new InvalidOperationException("Suppression annulée : confirm=true est requis.");

                var repo = new ProductRepository();
                await repo.DeleteAsync(idref, "AGENT");
                return McpToolCallResult.Json(new { deleted = true, idref });
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_get_stock_valuation",
            Description = "Compute current total inventory valuation (purchase value, wholesale value, retail value, product count).",
            InputSchema = new { type = "object", properties = new { } },
            Handler = async (_, _) =>
            {
                var repo = new ProductRepository();
                var val = await repo.GetStockValuationAsync();
                return McpToolCallResult.Json(val);
            }
        },
        new McpToolDefinition
        {
            Name = "gstock_record_promo_casse",
            Description = "Record a damaged stock (Casse) or promotional adjustment on a product via PromoCasseRepository.",
            InputSchema = new
            {
                type = "object",
                properties = new
                {
                    typ = new { type = "string", description = "'Casse' or 'Promo'." },
                    idref = new { type = "string", description = "Product reference." },
                    qty = new { type = "integer", description = "Quantity." },
                    promo_price = new { type = "number", description = "Unit price for Promo (0 for Casse)." }
                },
                required = new[] { "idref", "qty" }
            },
            Handler = async (args, _) =>
            {
                var prodRepo = new ProductRepository();
                var idref = McpJson.ReqStr(args, "idref");
                var p = await prodRepo.GetByRefAsync(idref)
                    ?? throw new InvalidOperationException($"Produit '{idref}' introuvable.");

                var entry = new PromoCasseEntry
                {
                    Typ = McpJson.OptStr(args, "typ") ?? "Casse",
                    Idref = p.Idref,
                    Nomp = p.Desi,
                    Qpc = McpJson.OptInt(args, "qty", 1),
                    Upc = 0,
                    Ppc = McpJson.OptDecimal(args, "promo_price", 0m)
                };
                var idpc = await new PromoCasseRepository().AddAsync(entry, "AGENT");
                return McpToolCallResult.Json(new { recorded = true, idpc, entry.Typ, entry.Idref, entry.Qpc });
            }
        }
    ];
}
