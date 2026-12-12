---
id: ISSUE-04
state: resolved
date: 2026-12-09
---
# ISSUE-04 — In the real game, the battle's texts are cut, T says the wrong text and the question isn't heard

[Docs](../index.md) · [Issues](index.md)

## Symptom

Observed by the user on 2026-12-09, checking [ST-22](../stories/st-22-battle-text.md)
criterion 6 by ear with their Spanish Platinum, after the story was merged:

- A press of A still cuts a text in a battle.
- T doesn't say the right text: in the test battle of save slot 6 it says "Turtwig".
- The battle's question isn't heard when it appears.

All 1081 tests pass, so the fakes and the real game differ.

## Root cause

Two causes, neither a defect in the code of [ST-22](../stories/st-22-battle-text.md):

1. The tool the player ran was the one installed before the story: the DLLs in
   `AccessiblePlatinum\Tool` and in BizHawk's `ExternalTools` dated from 09:43,
   and the story was merged after. Building the core, the tool or the launcher
   in WSL doesn't update them; the Windows build of the launcher does
   ([the tool on Windows](../stack/tool.md), "Build and install the tool"). With the tool rebuilt
   from `main`, the real game says "¿Qué debería hacer TURTWIG?" once the menu
   opens, and T repeats it (checked running BizHawk with the tool and recording
   what it said).
2. A press of A still cut the voice in the player's NVDA. With the Windows
   voice the behaviour is the one the story asks for: the player's NVDA, as they
   have it configured, cuts the speech on a key press, whatever the tool says. A
   replay of the real memory of save slot 6 through the core (the question's
   frames, a press while an attack's text is on screen) showed the next text
   queued, not interrupting.

## Goal

What [ST-22](../stories/st-22-battle-text.md) says, in the real game: criteria 1 to 5.

## Resolution

No code change. The agent rebuilt and reinstalled the
tool; the player tried it with the Windows voice and accepted the result on 2026-12-09:
the story's criterion 6 is checked. With NVDA as the player has it configured
the voice is still cut by a key press; the player accepted that too.

## Retro

- Corrections: the cause was first looked for in the code; the installed copy
  was older than the merge.
- Repeated questions: none.
- Escaped: nothing in the suite can see which build the player runs, or what
  their screen reader does with a key press.
- Gates: none ran; no code changed.
- Friction: BizHawk on a hidden desktop hung this time (it had worked before),
  so the trace ran in the visible desktop with the player's permission; the
  agent also closed every EmuHawk process, which could have closed the player's
  own game: it asks first now.
