---
id: ST-25
state: implemented
date: 2026-12-08
scenarios: tests/features/connections.feature
plan: docs/plans/core/st-25-connections.md
---
# ST-25 — Hear the connections of the map among its places

[Docs](../index.md) · [Stories](index.md)

As a player, I want J and L to go through the connections of the map too, so
that I know which towns and routes I can walk to and which way they are.

Depends on ST-19.

A [connection](../glossary/connection.md) is where the player walks out of a map
into the next one with no door between them: from Twinleaf Town to Route 201. An
[access](../glossary/access.md) is each gap through which it is crossed.

## Gherkin

- [tests/features/connections.feature](../../tests/features/connections.feature)

## Acceptance criteria

1. J, K and L go through the places and the connections of the map in one list,
   ordered by distance. Everything ST-19 says of the keys holds for a connection:
   how it is selected, kept, said again and interrupted. "No hay lugares" ("No
   places") is heard only on a map with neither.
2. A connection is heard with the name the game gives the map it leads to, and
   the steps to it: "Ruta 201, 7 arriba" ("Route 201, 7 up"). The steps go to the
   nearest tile of the access and count the one that enters the other map: at the
   very edge it is "Ruta 201, 1 arriba", never "aquí".
3. Tiles next to each other along the edge are one access. With any gap between
   them, even of one tile, they are separate accesses, each with its own entry:
   "Ruta 204 sur, acceso 1", "Ruta 204 sur, acceso 2" ("Route 204 south, access
   1"). They are numbered from left to right and, in the same column, from top to
   bottom, and keep their number wherever the player is. A single access has no
   number.
4. A route the game keeps in two parts is always heard with its part, from
   anywhere: the 204, 205, 210 and 212, "norte" or "sur"; the 211, "este" or
   "oeste".
5. A connection crossed by water is heard like any other, whether or not the
   player can surf yet.
6. A connection is heard also when a person, a tree to cut or another obstacle
   of the moment is in the way. An access the player can never reach isn't heard
   and doesn't count for the numbers.
7. The way around Eterna Forest is "Exterior del Bosque Vetusto" ("Outside
   Eterna Forest"), so that it isn't taken for the forest's entrance.
8. (no scenario: the others take samples; the whole list is reviewed by eye)
   Every connection between the outdoor maps of Sinnoh is heard, beyond Jubilife
   City too.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, from the save state in BizHawk's slot 3, the player
   finds "Ruta 201" with the keys, walks there, and then hears "Pueblo Hojaverde"
   behind them.
10. A path the game hides until late, Spring Path from Route 214 and Seabreak Path
    from Route 224, is heard only once the game has opened it: until then the
    screen shows no path.

**Plans:** [core](../plans/core/st-25-connections.md)

**Supersedes:** criterion 2 of [ST-19](st-19-places.md)

## Scenario delta

- + tests/features/connections.feature: Connections and places share one list, by distance
- + tests/features/connections.feature: K says the selected connection from where the player is now
- + tests/features/connections.feature: The steps go to the nearest tile of the access
- + tests/features/connections.feature: After crossing, the way back is the nearest
- + tests/features/connections.feature: A map with connections and no doors
- + tests/features/connections.feature: Separate accesses are numbered
- + tests/features/connections.feature: An access keeps its number wherever the player is
- + tests/features/connections.feature: A route in two parts is heard with its part
- + tests/features/connections.feature: A connection by water is heard
- + tests/features/connections.feature: A person in the way doesn't hide a connection
- + tests/features/connections.feature: An access the player can never reach isn't heard
- + tests/features/connections.feature: The way around Eterna Forest isn't taken for its entrance
- + tests/features/connections.feature: A hidden path is heard once the game has opened it

## Out of scope

- Going through only the places, only the connections, people or objects:
  [proposals](../proposals/index.md).
- The areas of the Great Marsh, which the game gives one same name:
  [proposals](../proposals/index.md).
- Saying that a connection is by water, or that something blocks it.
- Being guided along the path: the steps are in a straight line, as in ST-19.

## Notes for the plan

- [Decision 0003](../architecture/decisions/0003-read-the-rom.md) doesn't allow
  reading the ROM's maps while playing. A table of the project's own, as ST-19
  made for the closed doors, fits it.
- On 2026-12-08 the edges were listed from the user's ROM (map matrix 0 and
  `land_data`, tiles without the collision bit): 158 accesses, counting each
  direction and some that can't be reached. Twinleaf Town to Route 201:
  x 110 to 113, z 864. Jubilife City to Route 204: x 172 to 175 and 182 to 183,
  z 736. Route 201 to Verity Lakefront: x 96, z 846 to 847, 850, and 852 to 855.
  Route 216 to Route 217: x 304 to 305, z 384; those at x 316 to 317 and 319 are
  closed pockets. Which of the sea's accesses can be reached is still to be checked.

## Retro

- Corrections: the product owner recommended "Ruta 201 1" and "Ruta 201 2"; the
  user wants "acceso 1" and "acceso 2". The product owner recommended saying
  which connections are by water; the user doesn't want it. The product owner
  recommended joining gaps up to three tiles apart; the user joins only
  contiguous tiles.
- Repeated questions: the accesses were asked twice, the second time with the
  real gaps of the game.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none; listing the edges from the ROM before the second round gave
  real examples to decide on.
