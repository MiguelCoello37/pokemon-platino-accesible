# Releasing a version for players

[Docs](../index.md) · [Stack](index.md)

Players don't build anything: they download a zip from the repository's
GitHub releases and follow the [user guide](../user-guide.md). Only the
maintainer publishes a release, from `main`, on Windows, because the tool
builds only where BizHawk is installed ([tool.md](tool.md)).

## Build the zip

Close EmuHawk, then, from PowerShell:

```powershell
\\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\scripts\release.ps1 -Version 0.1.0
```

It leaves `build\AccessiblePlatinum-<version>.zip` and prints its SHA-256.
Inside, the `AccessiblePlatinum` folder the [launcher](launcher.md) expects:
the launcher and its DLLs, `Tool\`, an empty `BizHawk\` with a note on what
to extract there, a `README.txt` pointing at both copies of the guide and at
the source, and `Licenses\` with the license of the project and of each library it ships
(Tolk, NVDA's client, Newtonsoft.Json). The version
goes into every assembly, so the launcher reinstalls the tool when a player
upgrades.

Before publishing, extract it into a new folder, put BizHawk 2.11.1 in it,
and start a game from the launcher: "Listo. Platino, español" is heard.

## Publish it

Tag the commit it was built from and upload the zip, with the SHA-256 and
what players can now hear in the notes, in English and then in Spanish:

```powershell
gh release create v0.1.0 build\AccessiblePlatinum-0.1.0.zip --target main --title "Pokémon Platino accesible 0.1.0" --notes-file <notes>
```

Then update [the guide](../user-guide.md) and
[its Spanish copy](../user-guide.es.md) if what is heard, or what is still
missing, changed.
