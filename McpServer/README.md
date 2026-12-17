# McpServer Directory

Model Context Protocol (`MCP`, JSON-RPC 2.0 over `stdio`) server and client setup assets for controlling `GStockSW4` from external AI agents (**Antigravity `agy`**, **Claude Desktop**, **Cursor**, etc.):

- `GStockSW4.McpServer/`: Standard MCP `stdio` server project exposing UI navigation/automation tools (`gstock_navigate`, `gstock_open_form`, `gstock_screenshot`, `gstock_inspect_ui`, `gstock_click_control`, etc.) and commercial/SQL business tools.
- `mcp-config.example.json`: Ready-to-copy `mcpServers` JSON snippet for external MCP hosts.
- `configure-mcp-clients.ps1`: Helper script to print resolved MCP JSON or merge `"gstock-sw4"` into Claude/Antigravity config when explicitly requested (`-ConfigureClaude` / `-ConfigureAgy`).
