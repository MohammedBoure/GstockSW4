# Protocol Directory

- `McpTypes.cs`: JSON-RPC/MCP tool & resource descriptors, content models (`text` and inline `image/png`), and safe JSON argument extractors.
- `McpStdioServer.cs`: UTF-8 line-delimited JSON-RPC 2.0 `stdio` loop handling `initialize`, `ping`, `tools/list`, `tools/call`, `resources/list`, and `resources/read`.
