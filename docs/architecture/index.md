# Architecture

[Docs](../index.md)

The constitution: the rules code must follow. Each plan answers them in its
constitution checklist. Standards go in `standards/`, design smells in
`smells/`, one rule per file; this page lists each one with what it says and
when it applies.

| Document | What it contains | When to read it |
|---|---|---|
| [standards/index.md](standards/index.md) | The code and development standards, one rule per file. | When planning, implementing or reviewing a story. |
| [smells/index.md](smells/index.md) | The design smells to avoid, one per file. | When creating or growing a module, and when reviewing it. |
| [decisions/index.md](decisions/index.md) | Decision records (ADRs) in force and superseded. | When planning a story, or when a change might contradict a past decision. |

## Rules in force

One file per rule; each is a line every plan's constitution checklist
answers. Chosen in [decision 0002](decisions/0002-design-standards.md), and
[decision 0004](decisions/0004-solid.md) for solid.

### Standards

| Rule | What it says | When it applies |
|---|---|---|
| [atdd](standards/atdd.md) | Player-visible behaviour is specified first by a Gherkin scenario in domain language; unit tests only support, for pure logic. | A plan that adds or changes something the player hears or does. |
| [core-puro](standards/core-puro.md) | The core knows no emulator, speech engine, Windows API or I/O. | A plan that touches the core. |
| [adaptadores-finos](standards/adaptadores-finos.md) | The tool and the launcher only translate; decisions live in the core. | A plan that touches the tool or the launcher. |
| [lenguaje-del-dominio](standards/lenguaje-del-dominio.md) | Scenarios and names use the glossary, not code vocabulary. | A plan that writes scenarios, steps or names. |
| [fallos-esperados-sin-excepciones](standards/fallos-esperados-sin-excepciones.md) | Expected failures are results that end in a message, not exceptions. | A plan that reads memory, decodes text or detects a ROM. |
| [solid](standards/solid.md) | Open/closed, substitution and interface segregation; S and D are god-module and core-puro. | A plan that creates or changes a module, in src/ or the acceptance suite. |

### Design smells

| Smell | What it says | When it applies |
|---|---|---|
| [god-module](smells/god-module.md) | A module with more than one reason to change. | A plan that creates or grows a module. |
| [magic-address](smells/magic-address.md) | A game address or size as a loose number, without name, table or source. | A plan that reads the game's memory or the ROM. |
| [literal-speech-text](smells/literal-speech-text.md) | Text the player hears written in code instead of a message id. | A plan that makes the project say something. |
