# God module

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that creates or grows a module (class, file).

## The smell

A module that changes for more than one reason: a text decoder that also
reads menus and decides what to say, a tool class that also holds the
launch logic. It usually appears one story at a time, so no single diff
shows it.

## The general test

Name the reasons the module has to change. More than one, or a reason that
needs the module to know two layers (memory layout and speech wording), is
the smell. The size is a symptom, not the test.

## What to do

Split by reason to change before adding the next behaviour; if the plan
keeps it, `exception → D-n` says why.

## In a plan

`god-module: ok` when each module created or grown keeps one reason to
change.
