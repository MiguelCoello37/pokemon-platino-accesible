# The decompilation: pret/pokeplatinum

[Docs](../index.md) · [Implementation notes](index.md)

A local copy of [pret/pokeplatinum](https://github.com/pret/pokeplatinum), the
game's decompilation, at commit `79f40c4`, the one the code and the plans cite.
It lives in `ref/pokeplatinum/` of the **main checkout**
(`~/projects/pokemon-platino-accesible`), ignored by git; story worktrees read it
from there. Look here before downloading anything from the repository.

To get it again:

```bash
git clone --filter=blob:none --no-checkout https://github.com/pret/pokeplatinum.git ref/pokeplatinum
git -C ref/pokeplatinum checkout 79f40c4
```

Where to look (added at ST-47, 2026-12-10):

| What | Where |
|---|---|
| Map numbers | `generated/map_headers.txt`: the line, from 0. |
| Looks (`graphicsID`) | `generated/object_events_gfx.txt`: the line, from 0. |
| A map's people and things | `res/field/maps/<map>/events.json`; a record's `localID` is the position in `object_events`, from 0 (`tools/dataproc/src/maps/mapproc.c`). |
| Scripts of a map | `res/field/maps/<map>/scripts.s`. |
| English texts | `res/text/*.json`. Their order in the ROM's `msgdata/pl_msg.narc` is `generated/text_banks.txt`. |
| The ROM's character codes | `tools/msgenc/charmap.txt`. |
| Trainers by number | `generated/trainers.txt`. |

The Spanish names are read from the user's ROM, message by message at the same
position as the English one. No game text is copied into the repository.
