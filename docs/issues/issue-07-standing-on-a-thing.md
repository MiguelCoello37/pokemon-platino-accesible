---
id: ISSUE-07
state: open
date: 2026-12-26
---
# ISSUE-07 — Standing on an open thing tile, G says the player is there, but A does nothing

[Docs](../index.md) · [Issues](index.md)

## Symptom

Found by the reviews of [ST-82](../stories/st-82-things-to-examine.md), not seen in the real game. Some things stand on a tile that
isn't blocked, such as an empty appliance spot of Rotom's room. With the player on it, G and Shift+G take them to be
there already, and A, which looks at the tile ahead, does nothing.

## Root cause

Written after diagnosis, before any fix.

Seen from the code: a way that starts on one of a point's tiles is empty (`WayOfMap`).

## Workaround

Step off the tile and face it.

## Goal

From a thing's own tile, the way goes to a side it is examined from.

## Retro

- Corrections:
- Escaped:
