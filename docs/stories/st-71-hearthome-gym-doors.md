---
id: ST-71
state: implemented
date: 2026-12-19
scenarios: tests/features/hearthome-gym.feature
plan: docs/plans/core/st-71-hearthome-gym-doors.md
---
# ST-71 — Find the blue tile of the Hearthome Gym and go through the door with its mark

[Docs](../index.md) · [Stories](index.md)

As a player, I want to find the blue tile of each dark room of the Hearthome Gym,
hear the mark on it, and tell the red doors apart by their marks, so that I can
go through the right door and reach the Gym Leader.

Depends on ST-19, ST-43, ST-46 and ST-63.

The Hearthome Gym has two trainer rooms, pitch-black but for the player's
flashlight. Each room has one blue tile on the floor with a mark on it, and a row
of red doors, each with a mark of its own: the circle, the square and the
triangle in the first room; the sun, the ring, the moon, the star and the heart
in the second. The door with the tile's mark leads on; any other sends the player
back to the entrance. The game puts the tile, and chooses its mark, again each
time the player comes into the room.

**Plans:** [core](../plans/core/st-71-hearthome-gym-doors.md)

## Gherkin

- [tests/features/hearthome-gym.feature](../../tests/features/hearthome-gym.feature)

## Acceptance criteria

1. In each trainer room, the blue tile is a place of the room, heard with J, K and
   L as any other (ST-19), from anywhere in the room: "Baldosa azul, 2 a la
   izquierda, 3 arriba" ("Blue tile"). It is wherever the game has put it this
   time, and nothing says its mark from afar.
2. Stepping on the blue tile says its mark: "Baldosa azul: triángulo" ("Blue tile:
   triangle"). The marks are "círculo", "cuadrado", "triángulo", "sol", "aro",
   "luna", "estrella" and "corazón" ("circle", "square", "triangle", "sun",
   "ring", "moon", "star", "heart").
3. While the player stands on the blue tile, J, K and L say it with its mark:
   "Baldosa azul, triángulo, aquí" ("Blue tile, triangle, here").
4. Each red door is a place named by its mark: "Puerta círculo, 3 arriba"
   ("Circle door"). Every red door is heard the same way, whichever one leads on.
5. With the blue tile or a red door selected, G says the way to it and Shift+G
   walks the player there, as to any other place (ST-43, ST-63).
6. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the first trainer room, L finds the blue tile,
   the player walks to it and hears its mark, then finds the door with that mark
   and goes through it into the second room.

**Supersedes:** criterion 3 of [ST-46](st-46-places-of-sinnoh.md), on the red
doors of the Hearthome Gym

## Scenario delta

- + tests/features/hearthome-gym.feature: The blue tile is a place of the room
- + tests/features/hearthome-gym.feature: The blue tile is where the game has put it this time
- + tests/features/hearthome-gym.feature: Stepping on the blue tile says its mark
- + tests/features/hearthome-gym.feature: On the blue tile, the keys say its mark
- + tests/features/hearthome-gym.feature: Each red door is named by its mark
- + tests/features/hearthome-gym.feature: The door that leads on sounds like the others
- + tests/features/hearthome-gym.feature: G says the way to the blue tile
- + tests/features/hearthome-gym.feature: Shift+G walks to a red door

## Out of scope

- The Gym trainers, hidden in the dark: J and L keep finding them as today.
- Saying that a door was the wrong one: the player hears the entrance as on any
  change of map.
- The other gyms' puzzles.

## Retro

- Corrections: none; the player chose finding the tile from afar, with its mark
  only on stepping on it, over waiting for the flashlight to light it.
- Repeated questions: none.
- Escaped: a scenario in English was written and dropped, as the tool still
  doesn't support an English ROM (ST-26, criterion 10).
- Gates: `scripts/sanchin check`.
- Friction: none; the decompilation's `gym_features.c` held the whole puzzle
  (doors, marks, where the tile can be).
