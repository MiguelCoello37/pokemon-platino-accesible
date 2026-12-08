# BizHawk's memory domains

[Docs](../index.md) · [Implementation notes](index.md)

What BizHawk 2.11.1's melonDS core lists with the user's Spanish Platinum
(`memory.getmemorydomainlist()` in Lua, 2026-12-08, planning of ST-20).

| Domain | Size | Note |
|---|---|---|
| `ARM9 System Bus` | listed as 0 | What the tool reads (`BizHawkMemory`). The cartridge isn't on it. |
| `Main RAM` | `0x400000` | |
| `ROM` | `0x8000000` | The cartridge. From Lua, the game code at `0x0C` and the file table's address at `0x48` read right. Not tried from the tool. |
| `SRAM` | `0x80000` | The game's save. |

Also listed: `Shared WRAM`, `ARM7 WRAM`, `Instruction TCM`, `Data TCM`, `ARM9 BIOS`, `ARM7 BIOS`, `Firmware`,
`ARM7 System Bus`, `Waterbox PageData`.
