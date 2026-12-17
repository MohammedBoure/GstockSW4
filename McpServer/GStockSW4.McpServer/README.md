# GStockSW4.McpServer

.NET 10 Console MCP Server implementing JSON-RPC 2.0 over `stdio`:

- `GStockSW4.McpServer.csproj`: Console project referencing `GStockSW4.csproj` to share repositories, models, and printing/barcode engines without duplication.
- `Program.cs`: Entry point running `McpStdioServer` by default, or full end-to-end verification under `--verify-mcp`.
- `Protocol/`: MCP transport (`McpStdioServer.cs`) and wire/content models (`McpTypes.cs`).
- `Bridge/`: Named Pipe RPC client (`PipeBridgeClient.cs`) connecting to the live `GStockSW4.exe` UI bridge.
- `Tools/`: Modular MCP tool definitions (`UiTools.cs`, `InventoryTools.cs`, `PartnerTools.cs`, `CommercialTools.cs`, `McpToolRegistry.cs`).
