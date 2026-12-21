param([Parameter(Mandatory)][string]$SPTRoot)
$ErrorActionPreference = "Stop"
dotnet build "$PSScriptRoot/Server/Hawks.Requiem.csproj" -c Release "-p:SPTRoot=$SPTRoot"
if ($LASTEXITCODE) { throw "Requiem build failed" }
