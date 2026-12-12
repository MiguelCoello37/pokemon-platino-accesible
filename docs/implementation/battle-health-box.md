# The battle's health box: experience

[Docs](../index.md) · [Implementation notes](index.md)

Traced on the user's ROM on 2026-12-12 (hidden BizHawk, first battle, ST-51
step 1); names from `include/battle/healthbox.h` and `src/battle/` of
[the decompilation](decompilation.md).

Offsets from the box: `state` 0x00, `curExp` 0x38, `maxExp` 0x3C, `expReward`
0x40, `expTemp` 0x44, `level` 0x48, `command` 0x4C.

| Moment | What memory holds | What the screen shows |
|---|---|---|
| Battle start, at rest | `curExp` 0, `maxExp` 44, `expReward` 0, `expTemp` 0 | empty bar |
| A gain being drawn (`maxExp` under 96) | `curExp` the old value, `expReward` −44, `expTemp` rising from 0 to 11264 (44 × 256), `state` 1 | the bar filling |
| The gain drawn | `curExp` 44, `expReward` −44 (stale), `expTemp` 0, `state` 100 | full bar |
| Level up: the message and the two stat lists | `level` 6, `curExp` 25, `maxExp` 57, `expReward` −44, `expTemp` 0, `state` 0 | the new level, the bar **still full** |
| The rest of the gain | `curExp` 0, `expReward` −25, `expTemp` rising, then `curExp` 25, `state` 100 | the bar filling from empty |

In the level up, `BattleController_EmitRefreshHPGauge` (`battle_script.c`,
`SEQ_GET_EXP_WAIT_LEVEL_UP_EFFECT`) writes the new level's `curExp` and
`maxExp` into the box and redraws everything but the experience bar
(`~HEALTHBOX_INFO_EXP_GAUGE`, `battle_display.c`). The bar is redrawn only by
the gauge task that follows.

## The experience task

`BattleContext.taskData` (context+0x178; 0 when no task runs) points to a `BattleScriptTaskData`: `battleSys` +0x00,
`battleCtx` +0x04, `seqNum` +0x28, `tmpData` +0x30 (so `GET_EXP_PARTY_SLOT`, its 7th, is +0x48). `seqNum` follows
`enum GetExpTaskState` (`battle_script.c`). The catch task uses the same pointer.

In the trace's level up, the box's `command` (0x4C) is 38 (`BATTLE_COMMAND_REFRESH_HP_GAUGE`) from step 7 to step 15
and through the next gauge steps (3, 4), until the draw writes 25 (`BATTLE_COMMAND_UPDATE_EXP_GAUGE`).
