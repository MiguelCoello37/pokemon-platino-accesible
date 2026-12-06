# Glossary

[Docs](index.md)

| Term | Meaning | Avoid |
|---|---|---|
| player | The person playing, blind, the product's user. | user (ambiguous with the game's characters), trainer |
| ROM | The player's own copy of Pokémon Platinum, never modified or shipped. | game file, image |
| speech | What the project makes the player hear, through a screen reader or text-to-speech. | voice, audio (audio is also the game's own sound) |
| verbosity | How much speech a given event produces, chosen by the player. | detail level |
| text box | A window where the game shows dialogue or a sign's text. | dialog, popup |
| menu | A list of options on screen with one selected; includes battle menus. | panel |
| navigation aid | Speech that helps move around the overworld without sight, pointing only at what is on screen. | cheat, hint |
| overworld | The map the player walks around in, outside menus and battles. | world, map screen |
| tool | The project as the player runs it: the BizHawk external tool, opened from BizHawk's menu or by the launcher. It "starts" when opened and again whenever a ROM is loaded or closed. | plugin, mod, addon |
| tool's window | The tool's own window in BizHawk, holding the last message said, for a screen reader to find. | form, dialog; not "text box", which is the game's |
| message | Something the project itself says (not the game's text): a fixed text with one translation per language, such as "Listo". | string, announcement |
| game's memory | The running game's RAM, which the tool reads; never the ROM file. | RAM (in scenarios), buffer, bytes |
| display language | The language Windows shows its own interface in; the project's messages follow it until the ROM's language is known. | locale, culture |
