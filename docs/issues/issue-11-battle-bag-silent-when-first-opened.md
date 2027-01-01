---
id: ISSUE-11
state: resolved
date: 2026-12-31
---
# ISSUE-11 — In a battle, the Bag says nothing until the player goes back and opens it again

[Docs](../index.md) · [Issues](index.md)

## Symptom

In a battle, the player chooses "BOLSA" and the Bag opens, but nothing is said. T says the battle's question again,
"¿Qué debería hacer TORTERRA?", as if the Bag weren't there. Going back to the actions menu and choosing "BOLSA" again,
the Bag is read (the user, 2026-12-31).

Traced on 2026-12-31 with [the trace kit](../implementation/trace-kit.md), in a battle against a trainer, from the saved
state `battle-ninja-boy-torterra`:

- The picture shows the Bag's first screen with the cursor on "Restaurar PS/PP", 150 frames after A.
- It is still silent while the player moves and presses A in it. The second opening wasn't traced.
- `scripts/trace/tours/screens-battle.txt` goes through it.
- It happens with the version before [ST-96](../stories/st-96-screens-by-registering.md) too.

In `battle-double-bag-pockets`, saved with the Bag already open in a double battle, the same screen is read.

## Root cause

`BattleBagScreen.Find` looks for the Bag through the battle's subscreen pointer (`BattleSystem` +0x19C), and the game never
writes the Bag there. When the Bag opens, the game frees the `BattleSubscreen` and leaves that pointer as it was; the
`BattleBag` goes wherever the heap has room. The Bag is found only when that happens to be the address the subscreen had.
Otherwise the pointer leads to freed memory, `Find` returns null and T goes on to the battle's question.

Traced on 2027-01-01, hidden, with a dump in each opening and a watch of every frame:

| Battle, from its saved state | Opening | Pointer +0x19C | The Bag | Heard |
|---|---|---|---|---|
| Trainer, `battle-ninja-boy-torterra` | first | `0x022D40D8` | `0x022D3B28` | nothing |
| The same | second and third | `0x022D3B28` | `0x022D3B28` | yes |
| The same, the team screen opened twice before | first | `0x022D40D8` | `0x022D3B28` | nothing |
| Trainer, `battle-ninja-boy-golbat` | first | `0x022D40D8` | `0x022D3B28` | nothing |
| The same | the following ones | `0x022D3B28` | `0x022D3B28` | yes |
| Wild, `battle-wild-onix-2` | first and second | `0x022D3AB4` | `0x022D3AB4` | yes |
| Double, `battle-double-bag-pockets` | already open, and two more | `0x022D3EEC` | `0x022D3EEC` | yes |

- **Where it came from:** decision D1 of [ST-72's plan](../plans/core/st-72-battle-bag.md) took the pointer as the Bag's own,
  from traces in which the two places were the same.
- **Why the second one is read:** going back allocates the subscreen again, in the hole the Bag leaves, and from then on
  both take the same place.
- It depends on where the subscreen is in the heap, not on the kind of battle nor on the state's being a saved one. What put
  it higher in those two trainer battles wasn't traced.
- **The team screen doesn't have the fault.** It is found through the main task manager, and was read the first time and
  the second. The screen to forget a move is found the same way. Nothing else reads +0x19C but `BattleSubscreen`, which
  is what the pointer is for.

## Workaround

Go back with B and choose "BOLSA" again.

## Goal

The Bag of [ST-72](../stories/st-72-battle-bag.md) is read the first time it is opened in a battle, as in the following ones.

## Resolution

`BattleBagScreen` finds the Bag through the main task manager, as the battle's team screen is found. Its context pointing
back to the battle isn't enough to tell it: with a wild Pokémon, another task passes that check for ten frames as the
actions menu appears. So its background settings must be the battle's too, which held in every opening traced.

The fake Bag of the tests is now a task, and leaves the battle's pointer over freed memory, as the game does. With it and
without the fix, 48 tests failed, the new scenario among them, with the battle's question as the last thing heard.

Checked in the real game on 2027-01-01, hidden, with the same lists before and after the fix:

| Battle | Before | After |
|---|---|---|
| Trainer, `battle-ninja-boy-torterra`: first opening, moving in it and T | silent | read |
| The same: second and third openings | read | read |
| The same: first opening, after the team screen | silent | read |
| Trainer, `battle-ninja-boy-golbat`: first opening | silent | read |
| The same: items chosen and used, and the Bag again after each | read | read |
| Wild, `battle-wild-onix-2`: both openings, and a ball thrown | read | read |
| Double, `battle-double-bag-pockets`: open, and two more openings | read | read |

Checked by ear by the user on 2027-01-01, in their own game: it is read the first time.

Review findings:

| Source | Kind | Where | Finding | Action |
|---|---|---|---|---|
| generic-standards | judgement | `BattleBagGame.cs` | The summary of `BecomeTheSubscreen` said the address mattered; now it is the task. | fixed |
| generic-standards, standards | judgement | `BattleBagScreen.cs`, `BattleBagGame.cs` | A comment line too long, and a sentence with no verb. | fixed |
| standards | judgement | `battle-bag-screen.md` | Unclear wording of why the pointer seems to work. | fixed |
| spec | judgement | this issue | It didn't name the plan's decision that was wrong. | added to the root cause |
| generic-standards, standards | judgement | `BattleBagScreen.cs` | Its search resembles `BattlePartyTask.Find`. | left: the offsets and the second check differ |

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: ST-72 took two equal addresses as a pointer to the Bag. Its traces started with the Bag open or from a battle
  where the places are the same, its fake repeated the assumption, and no trace opened the Bag for the first time.
- Gates: `scripts/check --no-pending`.
- Friction: none.
