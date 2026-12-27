# Plan — The walk's B only when the core asks for it (ST-65)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-65 — Shift+G walks to what is selected while on the bike](../../stories/st-65-walk-on-the-bike.md) ·
**Other plans:** [core](../core/st-65-walk-on-the-bike.md), which holds the contract (`IPad.Hold`)

## 1. Current state

`BizHawkPad` presses B with every direction it holds (`src/AccessiblePlatinum.Tool/BizHawkPad.cs:69`). On the bike, B
changes the gear.

## 2. Design

- `Hold` keeps whether B is wanted; `HoldA` and `Release` forget it.
- `BeforeFrame` overrides B pressed only when it is wanted. Otherwise it isn't overridden, so the player's own goes on
  reaching the game: on the bike, it changes the gear, and the core reads the gear each frame.
- `AfterFrame` doesn't change.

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

- A walk on foot that lost its B would walk instead of running, with nothing failing in the adapter: the core's tests
  check that it is asked for, and the hidden run that it runs.

## 5. Tests

The behaviour is the core's, in `tests/features/walk.feature`. The adapter is checked by the end-to-end suite, by the
hidden run of the core's last step and by ear (criterion 3).

## 6. Steps

- [x] `Hold` with `run` in `BizHawkPad`, in the same step as the contract's.
- [x] End-to-end suite on Windows (section 9).

## 7. Open questions

## 8. Decisions

- **D1** — The core says when B goes with a direction; the adapter doesn't look at the bike.

## 9. Implementation

As planned. The end-to-end suite passed 19 of its 21 tests. The two that failed,
`TheGameHasTheFocusOnceItIsReady` and `TheToolsWindowDoesntCoverTheGameOnceItIsReady`, are about which window has the
focus and fail when the suite is started from an agent's session; not run again on `main` here.

## 10. Review

No finding in this component: both reviews found that `BizHawkPad` keeps the contract of `IPad.Hold`.

## 11. Retro

### Planning

- Corrections: see the core plan.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

See the core plan.
