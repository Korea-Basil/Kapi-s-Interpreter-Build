$ErrorActionPreference = 'Stop'

$project = Join-Path $PSScriptRoot 'src\KapisInterpreter\KapisInterpreter.csproj'
$output = Join-Path $PSScriptRoot 'dist'

dotnet publish $project `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    --output $output `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugType=None

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$executable = Join-Path $output "Kapi's Interpreter.exe"
if (-not (Test-Path -LiteralPath $executable -PathType Leaf)) {
    throw "Publish succeeded but the expected executable was not created: $executable"
}

Write-Host "Published single-file executable: $executable"
