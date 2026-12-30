param([switch]$Installer)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    dotnet run --project tests -c Release
    if ($LASTEXITCODE) { throw 'Tests failed' }
    dotnet publish src -c Release -r win-x64 --self-contained true -o artifacts/publish `
        -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:EnableCompressionInSingleFile=true
    if ($LASTEXITCODE) { throw 'Publish failed' }
    Copy-Item artifacts/publish/Osnovica.exe artifacts/Osnovica-win-x64.exe -Force
    if ($Installer) {
        makensis.exe /INPUTCHARSET UTF8 installer.nsi
        if ($LASTEXITCODE) { throw 'Installer failed' }
    }
} finally {
    Pop-Location
}
