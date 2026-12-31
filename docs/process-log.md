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
