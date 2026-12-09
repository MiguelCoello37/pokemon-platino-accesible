# A conversation's option lists in memory

[Docs](../index.md) · [Implementation notes](index.md)

Where the Spanish Platinum keeps the option list a conversation shows (the
Trainers' School's blackboard, shops' menus, the PC's first menu), traced on
2026-12-09 for ST-42 from a hidden BizHawk on the user's save state of the
blackboard. The decompilation's layout held in every field read.

## The chain

`gSystem` + 0x04 (the FieldSystem) → `+0x10` the running task → `+0x0C` the
task's data, the script's `ScriptManager` (magic `0x3643F`) → `+0x10`
`fieldMenuMan`, a `FieldMenuManager`.

| Structure | Field | Offset | Found |
|---|---|---|---|
| `FieldMenuManager` | `fieldSystem` | `0x00` | the overworld's FieldSystem |
| | `menuWindow` | `0x08` | its first field, the BgConfig, is the overworld's while the list is open and 0 from the frame the player chooses |
| | `optionsCount` | `0x9B` | 6 for the blackboard |
| | `menu` | `0xB8` | the `Menu`, 0 when the manager shows a `ListMenu` |
| | `listMenu` | `0x1BC` | 0 for the blackboard; **not traced** (no save state of a long list yet), the decompilation's offset |
| `Menu` | `window` | `0x04` | the manager's `menuWindow` (manager + 8) |
| | `template.xSize` | `0x09` | the columns: 2 |
| | `ySize` | `0x0A` | the rows: 3; not the number of options |
| | `cursorPos` | `0x15` | the selected option, counted **by column** |

## How it behaves

- The blackboard's 6 options sit by column: positions 0, 1, 2 are the first
  column's three rows and 3, 4, 5 the second's. Down from 0 gives 1; right
  from 1 gives 4; left from 5 gives 2.
- It doesn't wrap: up on position 0, down on 5, left in the first column and
  right in the second leave `cursorPos` where it is.
- Choosing (A) empties the window (its BgConfig goes to 0) in the same frame,
  with the manager and the `Menu` still readable. The task is replaced about
  5 frames later, and the next script's `fieldMenuMan` reads 0.
- `ScriptManager.ctrlUI` (where the Yes/No lives) is 0 while this list is on
  screen.
