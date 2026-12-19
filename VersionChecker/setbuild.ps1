# Fetch the version from EscapeFromTarkov.exe if present
$tarkovPath = if ($env:SPT_DIR) { Join-Path $env:SPT_DIR 'EscapeFromTarkov.exe' } else { 'D:\SPT\EscapeFromTarkov.exe' }
if (-not (Test-Path $tarkovPath)) {
    Write-Host "Skipping TarkovVersion auto-update: $tarkovPath not found."
    exit 0
}

$tarkovVersion = (Get-Item -Path $tarkovPath).VersionInfo.FileVersionRaw.Revision

# Update TarkovVersion attribute in Properties/AssemblyInfo.cs
$assemblyPath = '{0}\..\Properties\AssemblyInfo.cs' -f $PSScriptRoot
$versionPattern = '^\[assembly: TarkovVersion\(.*\)\]'
(Get-Content $assemblyPath) | ForEach-Object {
    if ($_ -match $versionPattern) {
        '[assembly: TarkovVersion({0})]' -f $tarkovVersion
    } else {
        $_
    }
} | Set-Content $assemblyPath

Write-Host "AssemblyInfo.cs updated successfully to TarkovVersion($tarkovVersion)!"
