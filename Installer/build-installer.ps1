param(
    [string]$Configuration = "Release",
    [switch]$SkipVerify
)

$ErrorActionPreference = "Stop"

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RepoRoot = Split-Path -Parent $ScriptDir
$AppCsproj = Join-Path $RepoRoot "GStockSW4.csproj"
$SetupDir = Join-Path $ScriptDir "GStockSW4.Setup"
$SetupCsproj = Join-Path $SetupDir "GStockSW4.Setup.csproj"
$StagingDir = Join-Path $ScriptDir ".staging\app"
$EmbeddedDir = Join-Path $SetupDir "Embedded"
$PayloadZip = Join-Path $EmbeddedDir "payload.zip"
$DistDir = Join-Path $RepoRoot "dist"
$FinalExe = Join-Path $DistDir "GStockSW4_Setup.exe"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " GStockSW4 - Construction de l'installeur autonome (Setup) " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

# 1. Pre-flight asset checks
$iconPath = Join-Path $RepoRoot "Assets\gstock.ico"
$sqlDir = Join-Path $RepoRoot "SQL"
if (!(Test-Path $iconPath)) { throw "Icone manquante : $iconPath" }
if (!(Test-Path (Join-Path $sqlDir "gstock.sql"))) { throw "Scripts SQL manquants dans : $sqlDir" }

# 2. Clean staging, embedded payload, and dist directories
if (Test-Path (Join-Path $ScriptDir ".staging")) {
    Remove-Item (Join-Path $ScriptDir ".staging") -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $StagingDir | Out-Null
New-Item -ItemType Directory -Force -Path $EmbeddedDir | Out-Null
New-Item -ItemType Directory -Force -Path $DistDir | Out-Null
if (Test-Path $PayloadZip) { Remove-Item $PayloadZip -Force }
if (Test-Path $FinalExe) { Remove-Item $FinalExe -Force }

# 3. Publish GStockSW4 self-contained win-x64 into staging
Write-Host "[1/4] Publication de GStockSW4 ($Configuration, win-x64)..." -ForegroundColor Yellow
dotnet publish $AppCsproj -c $Configuration -r win-x64 --self-contained true -p:PublishReadyToRun=false -p:IncludeNativeLibrariesForSelfExtract=true -o $StagingDir
if ($LASTEXITCODE -ne 0) { throw "Echec de publication de GStockSW4." }

# Publish GStockSW4.McpServer (Single-File self-contained) into staging\McpServer if present
$McpCsproj = Join-Path $RepoRoot "McpServer\GStockSW4.McpServer\GStockSW4.McpServer.csproj"
$StagedMcpDir = Join-Path $StagingDir "McpServer"
if (Test-Path $McpCsproj) {
    Write-Host "      Publication de GStockSW4.McpServer ($Configuration, win-x64)..." -ForegroundColor Yellow
    dotnet publish $McpCsproj -c $Configuration -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishReadyToRun=false -o $StagedMcpDir
    if ($LASTEXITCODE -ne 0) { throw "Echec de publication de GStockSW4.McpServer." }
}

# Remove PDB files from payload to keep installer compact
Get-ChildItem $StagingDir -Filter "*.pdb" -Recurse | Remove-Item -Force -ErrorAction SilentlyContinue

# Ensure SQL scripts and key branding assets are present in staging
$stagedSql = Join-Path $StagingDir "SQL"
if (!(Test-Path (Join-Path $stagedSql "gstock.sql"))) {
    New-Item -ItemType Directory -Force -Path $stagedSql | Out-Null
    Copy-Item (Join-Path $sqlDir "*.sql") -Destination $stagedSql -Force
}

foreach ($req in @("GStockSW4.exe", "Assets\gstock.ico", "Assets\license_public.pem", "SQL\gstock.sql")) {
    if (!(Test-Path (Join-Path $StagingDir $req))) {
        throw "Fichier requis absent du package : $req"
    }
}

# 4. Compress staging folder into Embedded\payload.zip
Write-Host "[2/4] Compression de l'archive d'installation (payload.zip)..." -ForegroundColor Yellow
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory(
    $StagingDir,
    $PayloadZip,
    [System.IO.Compression.CompressionLevel]::Optimal,
    $false
)
$zipMb = [Math]::Round((Get-Item $PayloadZip).Length / 1MB, 2)
Write-Host "      payload.zip genere : $zipMb MB" -ForegroundColor Gray

# 5. Publish GStockSW4.Setup as a self-contained Single-File executable
Write-Host "[3/4] Compilation de GStockSW4_Setup.exe (Single-File autonome)..." -ForegroundColor Yellow
dotnet publish $SetupCsproj -c $Configuration -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishReadyToRun=false -o $DistDir
if ($LASTEXITCODE -ne 0) { throw "Echec de compilation de GStockSW4_Setup.exe." }

# Clean leftover staging and debug symbols in dist\
Remove-Item (Join-Path $ScriptDir ".staging") -Recurse -Force -ErrorAction SilentlyContinue
Get-ChildItem $DistDir -Filter "*.pdb" | Remove-Item -Force -ErrorAction SilentlyContinue

if (!(Test-Path $FinalExe)) {
    throw "Installateur final introuvable : $FinalExe"
}

# 6. Automated verification
if (-not $SkipVerify) {
    Write-Host "[4/4] Verification automatique de GStockSW4_Setup.exe..." -ForegroundColor Yellow
    & $FinalExe --verify-installer
    if ($LASTEXITCODE -ne 0) { throw "La verification de l'installeur a echoue (code $LASTEXITCODE)." }
}

$exeMb = [Math]::Round((Get-Item $FinalExe).Length / 1MB, 2)
Write-Host ""
Write-Host "SUCCES ! Installateur pret :" -ForegroundColor Green
Write-Host "  Chemin : $FinalExe" -ForegroundColor Green
Write-Host "  Taille : $exeMb MB" -ForegroundColor Green
