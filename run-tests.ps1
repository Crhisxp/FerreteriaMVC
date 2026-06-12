# ============================================
# 🧪 FerreteriaMVC — Ejecutar Tests + Cobertura
# ============================================
# Uso: .\run-tests.ps1
# Desde la raíz del proyecto (donde está FerreteriaMVC.sln)

Set-Location $PSScriptRoot

# Limpiar resultados anteriores
if (Test-Path "TestResults") { Remove-Item -Recurse -Force "TestResults" }
if (Test-Path "coverage") { Remove-Item -Recurse -Force "coverage" }

Write-Host ""
Write-Host "========================================"  -ForegroundColor Cyan
Write-Host " Ejecutando tests con cobertura..."      -ForegroundColor Cyan
Write-Host "========================================"  -ForegroundColor Cyan
Write-Host ""

dotnet test tests/FerreteriaMVC.Tests `
    --collect:"XPlat Code Coverage" `
    --results-directory ./TestResults `
    -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile="**/Migrations/**" `
    DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Exclude="[*]AspNetCoreGeneratedDocument.*,[*]Program,[*]FerreteriaMVC.Web.Data.DbSeeder,[*]FerreteriaMVC.Web.Controllers.*,[*]FerreteriaMVC.Web.Areas.*"

Write-Host ""
Write-Host "========================================"  -ForegroundColor Yellow
Write-Host " Generando reporte HTML de cobertura..." -ForegroundColor Yellow
Write-Host "========================================"  -ForegroundColor Yellow
Write-Host ""

# Instalar ReportGenerator si no existe
$toolsDir = "$env:USERPROFILE\.dotnet\tools"
$reportGenPath = "$toolsDir\reportgenerator.exe"
if (-not (Test-Path $reportGenPath)) {
    Write-Host "Instalando reportgenerator..." -ForegroundColor Gray
    dotnet tool install -g dotnet-reportgenerator-globaltool
}

# Asegurar que el directorio de tools está en el PATH de esta sesión
if ($env:PATH -notlike "*$toolsDir*") {
    $env:PATH = "$toolsDir;$env:PATH"
}

# Generar reporte
& "$reportGenPath" `
    -reports:"./TestResults/**/coverage.cobertura.xml" `
    -targetdir:"./coverage" `
    -reporttypes:"Html;TextSummary" `
    -assemblyfilters:"+FerreteriaMVC.Web" `
    -classfilters:"-AspNetCoreGeneratedDocument*;-Program;-FerreteriaMVC.Web.Data.DbSeeder;-FerreteriaMVC.Web.Controllers.*;-FerreteriaMVC.Web.Areas.*"

Write-Host ""
Write-Host "========================================"  -ForegroundColor Green
Write-Host " RESULTADOS"                              -ForegroundColor Green
Write-Host "========================================"  -ForegroundColor Green

# Mostrar resumen
$summaryPath = "./coverage/Summary.txt"
if (Test-Path $summaryPath) {
    Write-Host ""
    Get-Content $summaryPath
}

# Abrir reporte en el navegador
$reportPath = Resolve-Path "./coverage/index.html" -ErrorAction SilentlyContinue
if ($reportPath) {
    Write-Host ""
    Write-Host "Abriendo reporte en el navegador..." -ForegroundColor Green
    Start-Process $reportPath
} else {
    Write-Host ""
    Write-Host "No se encontro el reporte HTML." -ForegroundColor Red
}
