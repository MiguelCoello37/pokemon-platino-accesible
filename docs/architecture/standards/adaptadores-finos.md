# Adapters are thin

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that touches the BizHawk tool or the
launcher.

## The rule

The tool and the launcher only translate: BizHawk's memory and input to the
core's interfaces, the core's speech events to Tolk, a choice made by the
player to a launch argument. They don't decide **what** is said or **when**.
A condition on the game's state, a message choice or a text rule belongs to
the core.

## Why

Whatever lives in an adapter can only be proven with BizHawk, a ROM and
Windows: the local end-to-end suite. Whatever lives in the core is proven by
the acceptance suite on every push.

## In a plan

`adaptadores-finos: ok` when the adapter code added is translation only;
`n/a` when the plan touches no adapter.
