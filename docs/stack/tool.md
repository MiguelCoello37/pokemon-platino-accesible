# The tool on Windows

[Docs](../index.md) · [Stack](index.md)

The tool is a BizHawk external tool targeting `net48`, the framework
EmuHawk 2.11.1 runs on. It references BizHawk's own assemblies, so it
builds only where BizHawk is installed: it is not in
`AccessiblePlatinum.sln`, and `dotnet test` in WSL and in CI never sees it.

Needs Windows with the .NET SDK (8 or newer) and, to hear it, NVDA or
another screen reader (SAPI is the fallback).

## Install BizHawk 2.11.1 (once)

1. Download `BizHawk-2.11.1-win-x64.zip` from the
   [2.11.1 release](https://github.com/TASEmulators/BizHawk/releases/tag/2.11.1).
   Its SHA-256 is
   `dd7cbd5e205b09c5bce6afabc4f8aa525acc0bbeb9753b198a8db3fe6a5e5717`
   (`Get-FileHash <zip>`).
2. Extract it outside the repository, for example to
   `%USERPROFILE%\BizHawk-2.11.1`.
3. Point the user variable `BIZHAWK_HOME` at that folder, and open a new
   terminal:

   ```powershell
   [Environment]::SetEnvironmentVariable('BIZHAWK_HOME', "$env:USERPROFILE\BizHawk-2.11.1\", 'User')
   ```

## Build and install the tool

Close EmuHawk first: it locks the tool's DLLs. From PowerShell, with the
repository's WSL path:

```powershell
dotnet build \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Tool
dotnet format \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Tool\AccessiblePlatinum.Tool.csproj --verify-no-changes
```

The build copies `AccessiblePlatinum.Tool.dll`, `AccessiblePlatinum.Core.dll`
and the DLLs of `third_party/tolk/` into `%BIZHAWK_HOME%\ExternalTools\`;
BizHawk ignores the ones that aren't tools. Windows builds write to
`build/windows/`, so they don't clash with WSL's `bin/` and `obj/` in the same
checkout. The second command is the format gate for the tool, which the
WSL gate can't see.

## Install a build in the player's own BizHawk (for a by-ear check)

`scripts\install-tool.ps1 [-Checkout <worktree>]`, with EmuHawk closed: it builds the launcher, keeps the DLLs of
`AccessiblePlatinum\BizHawk\ExternalTools` in a `previous-<date>` folder, copies the new ones and writes `installed.json`
there: checkout, commit, whether it had uncommitted changes, date and hashes. It exits with 0 when it installed. If the DLLs are not the ones the last install recorded, another session or the
launcher replaced them: it says from where and stops, unless `-Force`. *Why:* several sessions install builds for their
own checks, and one overwrote another's (ST-56, ST-68).

`-Install <folder>` installs into another folder, such as a copy to try the script on. The build also writes to
`BIZHAWK_HOME`, as any build of the tool.

## Open the tool

1. Start `EmuHawk.exe` and open the ROM (*File > Open ROM*); the DS runs on
   the melonDS core.
2. Open *Tools > External Tool > Accessible Platinum*. After each rebuild
   BizHawk asks once whether to trust the tool: answer *Yes*.
3. The tool says "Listo. Platino, español" (in the ROM's language, whatever
   Windows shows) and its window shows it, in a read-only text box with the
   focus. It says it again whenever a ROM is loaded or closed.

## Check it by hand

The end-to-end suite checks that the tool says "Listo. Platino, español" with the real game, not that it is heard. A change to the tool is also checked by ear:

1. With NVDA running, open the tool with the ROM running: NVDA says
   "Listo. Platino, español"; the window shows it.
2. Close NVDA and reopen the tool: the same message is heard through SAPI.
3. Close the ROM (*File > Close ROM*) with the tool open: "No puedo leer la
   memoria del juego"; open the ROM again: "Listo. Platino, español".
4. With the Windows display language in English: still "Listo. Platino, español"
   (the ROM's language wins); with the ROM closed, "Can't read the game's memory".

## Rebuild Tolk (only to check or update it)

`third_party/tolk/` holds the DLLs already built, so building the tool
doesn't need this. To rebuild `Tolk.dll` from its pinned commit, install
the Visual Studio Build Tools' C++ x64 tools (needs administrator rights)
and run the script:

```powershell
winget install --id Microsoft.VisualStudio.BuildTools --override "--quiet --wait --norestart --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended"
\\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\scripts\build-tolk.cmd
```

It writes `build\tolk\`; [third_party/tolk/README.md](../../third_party/tolk/README.md)
says what was built and its hashes.
