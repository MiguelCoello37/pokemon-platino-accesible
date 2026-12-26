# Plan — The A button the walk holds to start surfing (ST-84)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-84 — From land, G and Shift+G start surfing where that is shortest](../../stories/st-84-surf-from-land.md) ·
**Other plans:** [core](../core/st-84-surf-from-land.md), which holds the contract (`IPad.HoldA`)

## 1. Current state

`BizHawkPad` overrides the four directions and B before a frame while it holds, and takes them out after it
(`src/AccessiblePlatinum.Tool/BizHawkPad.cs:38`). It never touches A: the player's own reaches the game.

## 2. Design

- `HoldA` keeps that A is wanted and no direction; `Hold` and `Release` forget it.
- `BeforeFrame`: with A wanted, A is overridden pressed, and the directions and B not pressed. While a direction, or
  none, is held, A isn't overridden, so the player's own goes on reaching the game as today.
- `AfterFrame` takes A out with the others.

When to press it, and for how long, is the core's.

## 3. Constitution checklist

- atdd: ok
- core-puro: n/a
- adaptadores-finos: ok
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: n/a
- solid: ok
- god-module: ok
- magic-address: n/a
- literal-speech-text: n/a

## 4. Risks

- An A left overridden would press by itself for ever: `AfterFrame` takes it out whatever was wanted meanwhile.

## 5. Tests

The behaviour is the core's, in `tests/features/walk.feature`. The adapter is checked by the end-to-end suite, by the
hidden run of the core's last step and by ear (criterion 7).

## 6. Steps

- [x] `HoldA` in `BizHawkPad`, in the same step as the contract's.
- [x] End-to-end suite green on Windows.

## 7. Open questions

## 8. Decisions

- **D1** — `HoldA` takes the directions and B away from the game too: B answers No to the question, and a direction would
  move its cursor.

## 9. Implementation

- Against section 2 and D1, B isn't overridden while no direction is held: it is the player's, who answers No with it
  (core plan, section 2; the user, 2026-12-26). The walk's own B goes only with a direction, so it is let go before the
  question. A direction is still taken away.
- `scripts\windows-checks.ps1`, 2026-12-26: launcher, format and the 21 end-to-end tests green.

## 10. Review

The findings of both reviews are in the [core plan](../core/st-84-surf-from-land.md); none is the adapter's alone but the
player's B, fixed here.

## 11. Retro

### Planning

- Corrections: see the core plan.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: D1 took B from the player too, against the core plan; see its retro.
- Gates: `scripts\windows-checks.ps1`.
- Friction: none.
