using System.Text.Json;
using System.Text.Json.Serialization;

namespace GStockSW4.McpServer.Protocol;

public sealed class McpToolDefinition
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("inputSchema")]
    public object InputSchema { get; set; } = new { type = "object", properties = new { } };

    [JsonIgnore]
    public Func<JsonElement, CancellationToken, Task<McpToolCallResult>> Handler { get; set; } = null!;
}

public sealed class McpResourceDefinition
{
    [JsonPropertyName("uri")]
    public string Uri { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("mimeType")]
    public string MimeType { get; set; } = "application/json";

    [JsonIgnore]
    public Func<CancellationToken, Task<string>> Reader { get; set; } = null!;
}

public sealed class McpContentItem
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; set; }

    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Data { get; set; }

    [JsonPropertyName("mimeType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MimeType { get; set; }
}

public sealed class McpToolCallResult
{
    [JsonPropertyName("content")]
    public List<McpContentItem> Content { get; set; } = [];

    [JsonPropertyName("isError")]
    public bool IsError { get; set; }

    public static McpToolCallResult Json(object data) => new()
    {
        Content =
        [
            new McpContentItem
            {
                Type = "text",
                Text = JsonSerializer.Serialize(data, McpJson.IndentedOptions)
            }
        ]
    };

    public static McpToolCallResult Text(string text, bool isError = false) => new()
    {
        IsError = isError,
        Content = [new McpContentItem { Type = "text", Text = text }]
    };

    public static McpToolCallResult ImageAndJson(object metadata, string base64Png) => new()
    {
        Content =
        [
            new McpContentItem { Type = "text", Text = JsonSerializer.Serialize(metadata, McpJson.IndentedOptions) },
            new McpContentItem { Type = "image", Data = base64Png, MimeType = "image/png" }
        ]
    };
}

public static class McpJson
{
    public static readonly JsonSerializerOptions WireOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static readonly JsonSerializerOptions IndentedOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string? OptStr(JsonElement el, string prop)
    {
        if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty(prop, out var v))
            return null;
        return v.ValueKind == JsonValueKind.Null ? null : (v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString());
    }

    public static string ReqStr(JsonElement el, string prop)
    {
        var s = OptStr(el, prop);
        if (string.IsNullOrWhiteSpace(s))
            throw new InvalidOperationException($"Paramètre requis manquant : '{prop}'.");
        return s;
    }

    public static int OptInt(JsonElement el, string prop, int fallback = 0)
    {
        if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty(prop, out var v))
            return fallback;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int i)) return i;
        if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out int si)) return si;
        return fallback;
    }

    public static decimal OptDecimal(JsonElement el, string prop, decimal fallback = 0m)
    {
        if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty(prop, out var v))
            return fallback;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out decimal d)) return d;
        if (v.ValueKind == JsonValueKind.String &&
            decimal.TryParse(v.GetString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal sd))
            return sd;
        return fallback;
    }

    public static double OptDouble(JsonElement el, string prop, double fallback = 0)
    {
        if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty(prop, out var v))
            return fallback;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out double d)) return d;
        if (v.ValueKind == JsonValueKind.String &&
            double.TryParse(v.GetString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double sd))
            return sd;
        return fallback;
    }

    public static bool OptBool(JsonElement el, string prop, bool fallback = false)
    {
        if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty(prop, out var v))
            return fallback;
        if (v.ValueKind == JsonValueKind.True) return true;
        if (v.ValueKind == JsonValueKind.False) return false;
        if (v.ValueKind == JsonValueKind.String && bool.TryParse(v.GetString(), out bool b)) return b;
        return fallback;
    }
}
