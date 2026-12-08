# Standards

[Docs](../../index.md) · [Architecture](../index.md)

When to consult: when planning a story that touches the area a standard
covers, and when reviewing its code; each plan answers every one of these in
its constitution checklist.

| Standard | What it says |
|---|---|
| [atdd](atdd.md) | Player-visible behaviour is specified first by a Gherkin scenario in domain language; unit tests only support. |
| [core-puro](core-puro.md) | The core knows no emulator, speech engine, Windows API or I/O. |
| [adaptadores-finos](adaptadores-finos.md) | The tool and the launcher only translate; decisions live in the core. |
| [lenguaje-del-dominio](lenguaje-del-dominio.md) | Scenarios and names use the glossary. |
| [fallos-esperados-sin-excepciones](fallos-esperados-sin-excepciones.md) | Expected failures are results that end in a message. |
| [solid](solid.md) | New cases plug in at a composition point, implementations and fakes keep their contracts, members take no wider type than they handle. |
