<#
Builds the zip a player downloads: the launcher, the tool it installs, an
empty BizHawk folder with what to put in it, and the licenses. Players have
no .NET SDK nor BizHawk's assemblies to build it themselves, so it is built
here, on Windows, where the tool can be built. docs/stack/release.md says how
to publish it.

  scripts\release.ps1 -Version 0.1.0
#>
param([Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version)

$ErrorActionPreference = 'Stop'

if (Get-Process EmuHawk -ErrorAction SilentlyContinue) { 'Close EmuHawk first: it locks the tool''s DLLs.'; exit 1 }
if (-not $env:BIZHAWK_HOME) { 'BIZHAWK_HOME is unset: docs/stack/tool.md says how to set it.'; exit 1 }

$repository = Split-Path $PSScriptRoot -Parent
$stage = Join-Path $env:TEMP "AccessiblePlatinum-release-$Version"
$folder = Join-Path $stage 'AccessiblePlatinum'
$zip = Join-Path $repository "build\AccessiblePlatinum-$Version.zip"

# A stale stage would carry files the new build no longer makes.
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force (Split-Path $zip) | Out-Null

dotnet build (Join-Path $repository 'src\AccessiblePlatinum.Launcher') -c Release "-p:Version=$Version" "-p:LauncherDir=$folder\" -nologo -v quiet
if ($LASTEXITCODE -ne 0) { 'The launcher did not build.'; exit 1 }

$bizHawk = New-Item -ItemType Directory (Join-Path $folder 'BizHawk')
$utf8 = New-Object Text.UTF8Encoding $true
[IO.File]::WriteAllText((Join-Path $bizHawk 'README.txt'), @"
Extract here the contents of BizHawk-2.11.1-win-x64.zip, from
https://github.com/TASEmulators/BizHawk/releases/tag/2.11.1
so that EmuHawk.exe is right in this folder.
"@, $utf8)
[IO.File]::WriteAllText((Join-Path $folder 'README.txt'), @"
Pokemon Platino accesible $Version

How to install it and play: https://github.com/MiguelCoello37/pokemon-platino-accesible/blob/main/docs/user-guide.md
In Spanish: https://github.com/MiguelCoello37/pokemon-platino-accesible/blob/main/docs/user-guide.es.md
Source code: https://github.com/MiguelCoello37/pokemon-platino-accesible
License: GNU GPL version 3, in the Licenses folder.
"@, $utf8)

# Every DLL that ships carries its license: the GPL beside the program, Tolk's
# and NVDA's client's from third_party, Newtonsoft.Json's from its package.
$licenses = New-Item -ItemType Directory (Join-Path $folder 'Licenses')
Copy-Item (Join-Path $repository 'LICENSE') (Join-Path $licenses 'LICENSE-AccessiblePlatinum.txt')
Copy-Item (Join-Path $repository 'third_party\tolk\LICENSE.txt') (Join-Path $licenses 'LICENSE-Tolk.txt')
Copy-Item (Join-Path $repository 'third_party\tolk\LICENSE-NVDA.txt') (Join-Path $licenses 'LICENSE-NVDA.txt')
$json = ([xml](Get-Content (Join-Path $repository 'Directory.Packages.props'))).Project.ItemGroup.PackageVersion |
    Where-Object Include -eq 'Newtonsoft.Json'
Copy-Item (Join-Path $env:USERPROFILE ".nuget\packages\newtonsoft.json\$($json.Version)\LICENSE.md") (Join-Path $licenses 'LICENSE-Newtonsoft.Json.txt')

# Compress-Archive and ZipFile on .NET Framework write "\" in the entries' paths,
# which unzip tools outside Windows read as part of a file name.
Add-Type -AssemblyName System.IO.Compression.FileSystem
if (Test-Path $zip) { Remove-Item $zip }
$archive = [IO.Compression.ZipFile]::Open($zip, 'Create')
try {
    Get-ChildItem $stage -Recurse -File | ForEach-Object {
        $entry = $_.FullName.Substring($stage.Length + 1).Replace('\', '/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $_.FullName, $entry) | Out-Null
    }
} finally {
    $archive.Dispose()
}
Remove-Item $stage -Recurse -Force

$zip
"SHA-256: $((Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant())"
