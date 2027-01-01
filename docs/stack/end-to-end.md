# The end-to-end suite on Windows

[Docs](../index.md) · [Stack](index.md)

It plays no game: it starts BizHawk 2.11.1 with the tool, your ROM and a
save state, with no interaction with any window, and reads what the tool
said. BizHawk opens in sight, takes the focus and speaks through your
screen reader while a scenario runs, so don't type meanwhile. It needs
`BIZHAWK_HOME` ([install BizHawk](tool.md#install-bizhawk-2111-once)), and the
repository's own `BizHawk\` next to the launcher doesn't matter.

## Set it up (once per checkout)

1. Make a [save state](../glossary/save-state.md): in BizHawk, with your ROM
   running, press Shift+F1 (slot 1). It lands in
   `%BIZHAWK_HOME%\NDS\State\`. Copy it anywhere, for example to the
   repository's root as `start.State`.
2. Create `e2e.local.json` at the repository's root, with absolute paths:

   ```json
   { "rom": "C:\\...\\Pokémon Platino.nds", "saveState": "C:\\...\\start.State" }
   ```

Git ignores `*.State`, `*.State.bak`, `*.nds` and `e2e.local.json`. A
worktree is another checkout: copy both files into it.

## Run it

Close EmuHawk first (it locks the tool's DLLs), then, from PowerShell:

```powershell
dotnet test \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\tests\AccessiblePlatinum.EndToEnd
dotnet format \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\tests\AccessiblePlatinum.EndToEnd\AccessiblePlatinum.EndToEnd.csproj --verify-no-changes
```

The test builds the tool, which installs it into `BIZHAWK_HOME`, and runs the
`@e2e` scenarios. `scripts\windows-checks.ps1` runs it on a copy of BizHawk
instead, and leaves that folder as it was unless `-Install`. Each run uses a temporary folder for its `config.ini`
(the tool is trusted there), the game's save and the speech record, so your
BizHawk's own settings and saves are never touched. That `config.ini` starts
BizHawk as the launcher does: the game at half volume, the top screen and the
touch screen side by side. The second command is the format gate for the suite.

Without `e2e.local.json`, a path that doesn't exist, a file that isn't a
save state or `BIZHAWK_HOME` unset, the scenario fails and lists what is
missing; it doesn't skip.

## How it hears the tool

When the variable `ACCESSIBLE_PLATINUM_SPEECH_FILE` holds a path, the tool
appends to that file each text it said, one per line, once Tolk accepted it.
The player's run never sets it. The suite waits up to 60 s for the text it
expects; if it doesn't come, the failure says what was heard and BizHawk's
window title.
