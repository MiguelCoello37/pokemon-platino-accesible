# ATDD — behaviour is specified by a scenario first

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that adds or changes something the player can
hear or do.

## The rule

- Every behaviour the player perceives is specified first by a Gherkin
  scenario, written in the project's domain language
  ([glossary](../../glossary/index.md)), run against the core's **public**
  surface with synthetic memory. The scenario is red for the right reason
  before the code exists, then green.
- A unit test is allowed for pure logic with many cases (for example
  `TagPolicy`, a text decoder's table). It never replaces a scenario and
  never tests a private detail or the order of internal calls.
- A criterion no scenario can decide says why (`(no scenario: …)`).

## Why

What the player hears is the product. A scenario in domain language is the
one test a blind player's behaviour can be read from, and it survives a
refactor of everything behind the public surface.

## In a plan

`atdd: ok` when each new behaviour has its scenario and each unit test is
pure logic; `n/a` for a story with no player-visible behaviour.
