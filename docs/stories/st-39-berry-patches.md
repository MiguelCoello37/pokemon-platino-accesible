---
id: ST-39
state: pending
holder: product-owner
scenarios: tests/features/berry-patches.feature
---
# ST-39 — Find the berry patches of the map with J and L, hear how they are, and go to them with G and Shift+G

[Docs](../index.md) · [Stories](index.md)

As a player, I want J and L to go through the patches of soft soil where berries
grow, and to hear whether each is empty, growing or ready to pick, so that I
find the berries to pick, and where to plant, without walking the route
pressing A; and I want G to say the way to the one selected and Shift+G to walk
me there, so that I end up next to it, ready to pick or plant.

Depends on ST-19, ST-26, ST-43, ST-63 and ST-82. It is built after
[ST-38](st-38-signs.md).

A [berry patch](../glossary/berry-patch.md) is a patch of soft soil the game
shows on the map, where a berry can be planted, grow and be picked. The vision
allows pointing at the visible objects of the whole map, also out of the screen
(principle 2), and saying what a sighted player sees of them: whether the patch
is empty, a plant is growing, whether its soil is dry, or it has berries
(principle 1).

## Gherkin

- [tests/features/berry-patches.feature](../../tests/features/berry-patches.feature)

## Acceptance criteria

1. "Bayas" ("Berries") is the category right after "Para interactuar", and Shift+J and
   Shift+L go round the categories as ST-26 says. "Todos" has the berry patches
   too, in one list with everything else, ordered by distance. "Para interactuar"
   doesn't have them.
2. "Bayas" has every berry patch the game shows on the map the player is on,
   also out of the screen. The category keys say how many there are: "Bayas, 4".
   With none, "Bayas, 0", and J, K and L say "No hay bayas" ("No berries").
3. A berry patch is heard by how it is, with the steps to its tile, sideways
   first, in a straight line, as for a place: "Tierra blanda" when nothing is
   planted, "Bayas creciendo" while the plant has no berries yet, and "Bayas para
   recoger" when it has: "Bayas para recoger, 2 arriba" ("Soft soil", "Berries
   growing", "Berries to pick"). While the plant grows in dry soil, "seca"
   ("dry") comes after its name: "Bayas creciendo, seca, 2 arriba". Which berry
   it is isn't said.
4. Berry patches of one map are numbered when there is more than one, whatever
   each one's state: "Tierra blanda 1", "Bayas para recoger 2", from left to
   right and, in the same column, from top to bottom. The numbers are set when
   the player enters the map and stay while they are on it.
5. A patch whose state changes is heard with its new state at the next press,
   keeps its number and, if it was selected, stays selected: picking its berries
   makes it "Tierra blanda", planting in it makes it "Bayas creciendo".
6. J, K and L select berry patches as ST-19 says of places, and everything ST-26
   says of the keys holds with them: each press interrupts what is being spoken,
   holding a key counts as one press, T never says a berry patch, the keys work
   during a conversation and with the start menu open, and elsewhere say "Ahora
   no" ("Not now") and keep what is selected.
7. G says the way to the selected berry patch as ST-43 says of places. The way
   ends next to it, on a tile from which the game lets the player examine it
   with A, and its last step is the press towards it, which leaves the player
   facing it. Of the tiles it can be examined from, the way goes to the one with
   the shortest way, chosen as ST-43 chooses among ways. When none of those
   tiles can be reached, G says "No hay camino" ("No way there").
8. Shift+G walks to the selected berry patch as ST-63 says: it says "Caminando
   hasta Bayas para recoger 2" ("Walking to Berries to pick 2") with the name J
   and L say, ends where the way of G ends, facing it, says "Has llegado", and
   never presses A.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, on Route 205 (no save state there yet on
   2026-12-19), the player chooses "Bayas", L finds a patch with berries to
   pick, Shift+G walks the player next to it, and A picks them; then K says it
   as "Tierra blanda".

## Scenario delta

- + tests/features/berry-patches.feature: A berry patch is heard by how it is and the steps to it
- + tests/features/berry-patches.feature: Berries come right after the things to interact with, and everything counts them
- + tests/features/berry-patches.feature: Everything has the berry patches among the rest
- + tests/features/berry-patches.feature: A map with no berry patches
- + tests/features/berry-patches.feature: Berry patches out of the screen are heard
- + tests/features/berry-patches.feature: A plant in dry soil is heard as dry
- + tests/features/berry-patches.feature: Berry patches are numbered whatever their state
- + tests/features/berry-patches.feature: Picking the berries of the selected patch keeps it selected
- + tests/features/berry-patches.feature: Outside the overworld the berry patches aren't heard
- + tests/features/berry-patches.feature: The way to a berry patch ends next to it, facing it
- + tests/features/berry-patches.feature: With no side of a berry patch reachable, G says there is no way
- + tests/features/berry-patches.feature: Shift+G walks next to a berry patch, without pressing A

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Which berry is planted.
- Being told when a plant grows or its berries are ready while the player is
  elsewhere.
- Picking or planting on arrival: the player presses A.

## Retro

- Corrections: the user chose to hear whether a patch can be picked, not only
  where it is nor the berry's name. Asked again by the product owner after the
  summary, the user wants dry soil said too, as a sighted player sees it.
- Repeated questions: none.
- Escaped: the three names of the states, numbering whatever the state and a
  patch staying selected when it changes were the product owner's, accepted by
  the user in the summary.
- Gates: `scripts/sanchin check`.
- Friction: none; written with ST-37, ST-38 and ST-40 in one grill.
- Revisited (2026-12-19): G and Shift+G reach berry patches with the rule the
  user chose for ST-40: next to a side the game lets the player examine from,
  and without pressing A. No save state of the user's is by berry patches; the
  check by ear stays on Route 205, its slot to be looked up when it is run.
- Revisited with ST-82 (2026-12-26): "Carteles" is no longer a category; the user
  keeps the berries in their own, now right after "Para interactuar", and wants
  this story built after ST-82 and ST-38.
