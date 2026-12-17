param(
    [switch]$ConfigureClaude,
    [switch]$ConfigureAgy,
    [string]$McpExePath
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RepoRoot = Split-Path -Parent $ScriptDir

if ([string]::IsNullOrWhiteSpace($McpExePath)) {
    $candidates = @(
        (Join-Path $RepoRoot "McpServer\GStockSW4.McpServer\bin\Release\net10.0-windows\GStockSW4.McpServer.exe"),
        (Join-Path $RepoRoot "McpServer\GStockSW4.McpServer\bin\Release\net10.0-windows\win-x64\publish\GStockSW4.McpServer.exe"),
        (Join-Path $env:LOCALAPPDATA "Programs\GStockSW4\McpServer\GStockSW4.McpServer.exe")
    )
    $McpExePath = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $McpExePath) {
        $McpExePath = $candidates[0]
    }
}

Write-Host "Executable MCP detecte : $McpExePath" -ForegroundColor Cyan

$snippetObj = [ordered]@{
    mcpServers = [ordered]@{
        "gstock-sw4" = [ordered]@{
            command = $McpExePath
            args = @()
        }
    }
}
$snippetJson = $snippetObj | ConvertTo-Json -Depth 5

Write-Host ""
Write-Host "Configuration MCP JSON a copier dans Claude / Antigravity / Cursor :" -ForegroundColor Yellow
Write-Output $snippetJson

function Merge-McpJsonFile([string]$ConfigFile, [string]$Exe) {
    $dir = Split-Path -Parent $ConfigFile
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }

    $root = [ordered]@{}
    if (Test-Path $ConfigFile) {
        $raw = Get-Content $ConfigFile -Raw -Encoding UTF8
        if (-not [string]::IsNullOrWhiteSpace($raw)) {
            $parsed = $raw | ConvertFrom-Json -AsHashtable
            if ($parsed -is [System.Collections.IDictionary]) { $root = $parsed }
        }
    }

    if (-not $root.Contains("mcpServers") -or -not ($root["mcpServers"] -is [System.Collections.IDictionary])) {
        $root["mcpServers"] = [ordered]@{}
    }
    $root["mcpServers"]["gstock-sw4"] = [ordered]@{
        command = $Exe
        args = @()
    }

    $jsonOut = $root | ConvertTo-Json -Depth 10
    [System.IO.File]::WriteAllText($ConfigFile, $jsonOut, [System.Text.UTF8Encoding]::new($false))
    Write-Host "Mis a jour : $ConfigFile" -ForegroundColor Green
}

if ($ConfigureClaude) {
    $claudePath = Join-Path $env:APPDATA "Claude\claude_desktop_config.json"
    Merge-McpJsonFile $claudePath $McpExePath
}

if ($ConfigureAgy) {
    $agyCandidates = @(
        (Join-Path $env:USERPROFILE ".gemini\antigravity\mcp_config.json"),
        (Join-Path $env:USERPROFILE ".gemini\antigravity-cli\mcp_config.json")
    )
    $agyTarget = ($agyCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1)
    if (-not $agyTarget) { $agyTarget = $agyCandidates[0] }
    Merge-McpJsonFile $agyTarget $McpExePath
}
