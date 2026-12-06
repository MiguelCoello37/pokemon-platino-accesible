# Domain language

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that writes scenarios, steps or names in code.

## The rule

Scenarios, steps and the names of types and members use the terms of the
[glossary](../../glossary/index.md) (player, speech, text box, menu, navigation
aid…), and the terms it says to avoid don't appear. Steps don't say bytes,
offsets or buffers: the memory is set up through a step that names what it
holds ("the text box says …"). A new term goes to the glossary in the same
change.

## Why

The scenarios are the living spec ([ATDD](atdd.md)); a spec in
the code's vocabulary can't be read by whoever decides what the player
should hear.

## In a plan

`lenguaje-del-dominio: ok` when scenarios and names follow the glossary and
new terms were added to it.
