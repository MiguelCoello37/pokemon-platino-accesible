# Process log

[Docs](index.md)

When to consult: before changing the process, to see which signals were
already found and what was changed. The coach appends one entry per run.

## 2026-12-06 — adoption

sanchin adopted with no prior history: `rules_since` 2026-12-06, no legacy
stories or plans.

## 2026-12-31 — what building ST-95 cost

Asked for by the user, not a coach run. Building ST-95 rebuilt by hand, in
temporary folders, tools the next stories need too.

| Signal | Change |
|---|---|
| Save states were looked for in old temporary folders, with names that say nothing. | A fixed collection named by place, and `scripts/trace/states.ps1` ([trace kit](implementation/trace-kit.md#the-collection-of-states)). |
| "Does the real game say the same as before?" took scripts written for that story. | `scripts/trace/compare.ps1` ([trace kit](implementation/trace-kit.md#comparing-two-versions)). |
| `scripts/check` was red with other stories' `@pending` scenarios, and new failures hid among them (ST-48, ST-51, ST-67, ST-75). | Only new failures make it red ([build and test](stack/build-and-test.md#expected-and-new-failures)). |
| The gates ran one after another. | They run at the same time, and the tests in groups. |
| Sessions wrote in the primary checkout, which all the others read. | `scripts/primary-guard` and the rule in `CLAUDE.md`. |

## 2027-01-01 — what the trace kit made each story rebuild

Asked for by the user, not a coach run: the first of four packages of tools to test the game. The signals are the Friction
lines of the retros.

| Signal | Change |
|---|---|
| A copy of the trace kit to log fields in every frame (ST-45, 65, 75, 83, 84, 85, 86, 91). | `watch` and `field` ([trace kit](implementation/trace-kit.md#fields)). |
| Runs lost to fixed waits. | `until`, with a limit that fails the run. |
| Copies of the kit to write a field, hold a repel or calm the trainers (ST-45, 84, 91). | `set`, `repel` and `calm`, which say in the log that the game was altered ([trace kit](implementation/trace-kit.md#altering-the-game)). |
| Each run deleted the results of the one before (ST-70). | The last ten stay, each in its own folder. |
| A wrong action was only logged, and a failed `load` played on over another game. | Both fail the run with the line that is wrong. |
| `scripts/install-tool.ps1` recorded no commit from a worktree, and exited with 255 though it had installed (ST-45, 75, 78, 85, 86, 87, 91, 92). | It asks git inside WSL, also whether there were uncommitted changes, and exits with 0 ([the tool](stack/tool.md#install-a-build-in-the-players-own-bizhawk-for-a-by-ear-check)). |
