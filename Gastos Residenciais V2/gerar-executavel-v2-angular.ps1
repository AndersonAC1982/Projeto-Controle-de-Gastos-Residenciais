param(
  [string]$Runtime = 'win-x64',
  [switch]$SkipInstall
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$frontendDir = Join-Path $root 'frontend\web-angular'
$backendApiDir = Join-Path $root 'backend\src\GastosResidenciais.Api'
$distBrowserDir = Join-Path $frontendDir 'dist\web-angular\browser'
$wwwrootDir = Join-Path $backendApiDir 'wwwroot'
$publishDir = Join-Path $root "release\GastosResidenciaisV2-Angular-$Runtime"

Write-Host '==> Build Angular V2'
Set-Location $frontendDir
if (-not $SkipInstall) {
  npm install
}
npm run build

if (-not (Test-Path $distBrowserDir)) {
  throw "Build Angular nao gerou: $distBrowserDir"
}

Write-Host '==> Copiar Angular para wwwroot da API'
if (-not (Test-Path $wwwrootDir)) {
  New-Item -ItemType Directory -Path $wwwrootDir | Out-Null
} else {
  Remove-Item (Join-Path $wwwrootDir '*') -Recurse -Force
}
Copy-Item (Join-Path $distBrowserDir '*') -Destination $wwwrootDir -Recurse -Force

Write-Host '==> Publicar executavel .NET (single-file)'
Set-Location $backendApiDir

dotnet publish .\GastosResidenciais.Api.csproj `
  -c Release `
  -r $Runtime `
  --self-contained true `
  /p:PublishSingleFile=true `
  /p:IncludeNativeLibrariesForSelfExtract=true `
  /p:DebugType=None `
  /p:DebugSymbols=false `
  -o $publishDir

$dbPath = Join-Path $backendApiDir 'gastos_v2.db'
if (Test-Path $dbPath) {
  Copy-Item $dbPath (Join-Path $publishDir 'gastos_v2.db') -Force
}

@('gastos_v2.db-shm', 'gastos_v2.db-wal') | ForEach-Object {
  $tempDbFile = Join-Path $publishDir $_
  if (Test-Path $tempDbFile) {
    Remove-Item $tempDbFile -Force
  }
}

$startBat = Join-Path $publishDir 'iniciar-v2-angular.bat'
@"
@echo off
cd /d "%~dp0"
set ASPNETCORE_URLS=http://localhost:5191
start "" "http://localhost:5191"
"%~dp0GastosResidenciais.Api.exe"
"@ | Set-Content $startBat -Encoding ASCII

$manualPath = Join-Path $publishDir 'LEIA-ME-USUARIO-FINAL.txt'
@"
GASTOS RESIDENCIAIS V2 - GUIA RAPIDO
====================================

1) Como iniciar
---------------
- Abra a pasta do sistema.
- Execute o arquivo: iniciar-v2-angular.bat
- O navegador sera aberto em: http://localhost:5191

2) Como usar
------------
- Use o menu superior para acessar:
  Pessoas, Categorias, Transacoes e Relatorios.
- Todas as alteracoes ficam salvas localmente no arquivo do banco.

3) Como encerrar
----------------
- Feche a janela do terminal que abriu com o sistema
  (ou pressione Ctrl + C nessa janela).

4) Backup dos dados
-------------------
- O banco local e o arquivo: gastos_v2.db
- Para backup, feche o sistema e copie esse arquivo para outro local.

5) Observacoes importantes
--------------------------
- Este pacote ja contem o backend e o frontend integrados.
- Nao precisa instalar Node.js para executar esta versao final.
- Se a porta 5191 estiver em uso por outro programa, feche o programa
  que estiver usando essa porta e execute novamente.
"@ | Set-Content $manualPath -Encoding ASCII

Write-Host ''
Write-Host 'Pacote gerado com sucesso:'
Write-Host "  $publishDir"
Write-Host 'Para executar:'
Write-Host "  $startBat"
