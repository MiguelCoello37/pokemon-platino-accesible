<#
.SYNOPSIS
Builds a copy of the tool that writes what it says instead of saying it, into a copy of the player's
BizHawk, for run.ps1 -Tool (docs/implementation/trace-kit.md). Run it again after changing the code.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\build-tool.ps1
#>
param(
    # The code to build: this script's checkout, or a story's worktree.
    [string] $Checkout = (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent),
    # Another folder keeps a second build next to the first, as compare.ps1 needs.
    [string] $Target = "$env:TEMP\ap-trace-tool",
    # Without the action "why", which needs the core's screens as they are today: compare.ps1 also builds old versions.
    [switch] $WithoutWhy
)
$ErrorActionPreference = 'Stop'
$player = "$env:USERPROFILE\AccessiblePlatinum\BizHawk"
$bizhawk = "$Target\BizHawk"
$source = "$Target\source"

function Copy-Folder([string] $From, [string] $To, [string[]] $Without) {
    robocopy $From $To /MIR /NJH /NJS /NFL /NDL /NP /XD $Without | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Could not copy $From." }
}

# Without the player's saved games, states and tools.
if (-not (Test-Path "$bizhawk\EmuHawk.exe")) { Copy-Folder $player $bizhawk "$player\NDS", "$player\ExternalTools" }
foreach ($folder in 'src\AccessiblePlatinum.Core', 'src\AccessiblePlatinum.Tool', 'third_party\tolk') {
    Copy-Folder "$Checkout\$folder" "$source\$folder" 'bin', 'obj'
}
foreach ($file in 'Directory.Build.props', 'Directory.Packages.props', 'global.json', '.editorconfig') {
    Copy-Item "$Checkout\$file" $source -Force
}

# If the code moves on, this stops instead of building a tool that speaks, or one that answers "why" with nothing.
function Edit-Code([string] $File, [object[]] $Changes) {
    $code = [IO.File]::ReadAllText($File)
    foreach ($change in $Changes) {
        if ($code.Split([string[]] @($change[0]), 'None').Count -ne 2) { throw "$(Split-Path $File -Leaf) no longer has once: $($change[0])" }
        $code = $code.Replace($change[0], $change[1])
    }
    [IO.File]::WriteAllText($File, $code)
}
$form = "$source\src\AccessiblePlatinum.Tool\AccessiblePlatinumTool.cs"
Edit-Code $form @(
    @('private readonly TolkSpeech _speech = new();', 'private readonly TraceSpeech _speech = new();'),
    @('        _session.AfterFrame();', "        _speech.AfterFrame(Press);`n        _session.AfterFrame();")
)
Copy-Item "$PSScriptRoot\TraceSpeech.cs" "$source\src\AccessiblePlatinum.Tool" -Force
if (-not $WithoutWhy) {
    Edit-Code $form @(
        @('new BizHawkMemory(MemoryApi!)', 'new WatchedMemory(new BizHawkMemory(MemoryApi!))'),
        @('        _session.AfterFrame();', '        Why.AfterFrame(_session, TraceSpeech.Work, _speech.Log);')
    )
    Edit-Code "$source\src\AccessiblePlatinum.Core\Speech\ScreensInOrder.cs" @(
        , @('key(screen) is { } answer', 'Why.Answered(screen, key(screen)) is { } answer')
    )
    Copy-Item "$PSScriptRoot\why\*.cs" "$source\src\AccessiblePlatinum.Core" -Force
}

# The build installs the tool into BIZHAWK_HOME: the copy, never the player's.
$env:BIZHAWK_HOME = "$bizhawk\"
Push-Location $source
# All of it each time: another version's files can be older than the last build, which would then be kept.
try { dotnet build src\AccessiblePlatinum.Tool -v q -nologo --no-incremental } finally { Pop-Location }
if ($LASTEXITCODE -ne 0) { throw 'The tool did not build.' }
# The lines of the code, which "why" names, come from it; the build installs only the DLLs.
if (-not $WithoutWhy) {
    Get-ChildItem "$source\build\windows\AccessiblePlatinum.Core\bin" -Recurse -Filter AccessiblePlatinum.Core.pdb | Copy-Item -Destination "$bizhawk\ExternalTools" -Force
}
"Built from $Checkout into $bizhawk."
