#!/bin/bash
cd "$(dirname "$0")"
rm -rf TestResults/ coverage/

echo "🧪 Ejecutando tests con cobertura..."
echo "========================================"
dotnet test tests/FerreteriaMVC.Tests \
    --collect:"XPlat Code Coverage" \
    --results-directory ./TestResults \
    -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile="**/Migrations/**" \
    DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Exclude="[*]AspNetCoreGeneratedDocument.*,[*]Program,[*]FerreteriaMVC.Web.Data.DbSeeder,[*]FerreteriaMVC.Web.Controllers.*,[*]FerreteriaMVC.Web.Areas.*"

echo ""
echo "📊 Generando reporte HTML..."
REPORTGEN="$HOME/.dotnet/tools/reportgenerator"
[ ! -f "$REPORTGEN" ] && dotnet tool install -g dotnet-reportgenerator-globaltool

$REPORTGEN \
    -reports:"./TestResults/**/coverage.cobertura.xml" \
    -targetdir:"./coverage" \
    -reporttypes:"Html;TextSummary" \
    -assemblyfilters:"+FerreteriaMVC.Web" \
    -classfilters:"-AspNetCoreGeneratedDocument*;-Program;-FerreteriaMVC.Web.Data.DbSeeder;-FerreteriaMVC.Web.Controllers.*;-FerreteriaMVC.Web.Areas.*"

echo ""
echo "========================================"
[ -f "./coverage/Summary.txt" ] && cat ./coverage/Summary.txt
echo "🌐 Abriendo reporte..."
xdg-open ./coverage/index.html 2>/dev/null || echo "📂 Abre: $(pwd)/coverage/index.html"
