---
id: ISSUE-08
state: in progress
date: 2026-12-26
---
# ISSUE-08 — `Looks` changes for more than one reason (god-module)

[Docs](../index.md) · [Issues](index.md)

## Symptom

Found by the reviews of [ST-82](../stories/st-82-things-to-examine.md). `Looks` says who a person or a Pokémon is by
its looks, and also the wording of the obstacles and of the things to interact with, and which looks are a leaf of a
door. No player hears a difference.

## Root cause

`Looks` was the only module that knew the game's ids of looks, so each story that needed to tell an object by its looks
added it there: whether it is the Poké Ball ([ST-36](../stories/st-36-map-items.md)), the wording of the obstacles
([ST-37](../stories/st-37-obstacles.md)), and the wording of the things to interact with and the leaf of a door
([ST-82](../stories/st-82-things-to-examine.md)).

Seen from the code, the two halves share nothing: `Looks.Of`, with its tables of Pokémon and of things that aren't a
person, is used only by `PeopleOfMap`; `ObstacleName`, `ExaminedName`, `IsInnerDoor` and `IsPokeBall` only by
`ObstaclesOfMap`, `ExaminedObjects` and `MapItemsOfMap`.

There is no red scenario: the player hears nothing wrong, so none could fail because of this. The existing tests hold
what is said of each looks that moves, except two that no test put on a map: the cave painting (203) and the second
painting remains (251).

## Workaround

None needed.

## Goal

One module says who a person is and another what an object is.

## Retro

- Corrections:
- Escaped:
