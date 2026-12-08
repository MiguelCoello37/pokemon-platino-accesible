# Magic address

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that reads the game's memory or the ROM.

## The smell

An address, offset, size or bit of the game's structures as a loose number
in code: no name, no place in a ROM version's table, no pointer to where it
comes from (for example the `pret/pokeplatinum` source).

## The general test

Could someone adding another ROM version, or checking a wrong read, find
where this number comes from and what it means? If not, it is the smell,
whatever form the number takes (hex, a sum, a shifted mask).

## What to do

Give it a name, put it in the ROM version's address table, and cite its
source beside it. `RomHeader.Address` is the shape: named,
documented.

## In a plan

`magic-address: ok` when every game number the plan adds is named, in a
table and cited; `n/a` when it reads neither.
