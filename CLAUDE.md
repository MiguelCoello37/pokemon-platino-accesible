# Pokémon Platino accesible

Start at [docs/index.md](docs/index.md): it says what each area of the
project holds and when to read it. This project follows the sanchin
process; its adapter is [.claude/sanchin.yaml](.claude/sanchin.yaml).

## No session writes in the primary checkout

Several sessions work at once, and all of them read the primary checkout,
the one that has `main`. Before the first write, of code, stories,
scenarios, plans or docs alike, create a worktree with its own branch, and
write only there:

```sh
git worktree add -b <branch> ../pokemon-platino-accesible-worktrees/<branch> main
```

- Stories, scenarios, plans and docs reach `main` with
  `scripts/sanchin sync --publish`; a closed story, with
  `scripts/merge-story`; any other change, with a fast-forward after
  `scripts/check --no-pending`. The user's approval comes first, as always.
- Only the scripts change the primary checkout: those two, and
  `scripts/sanchin claim`, `release` and `set-state`, which commit a story's
  state on `main`. Run them from the worktree.
- `scripts/primary-guard` refuses an edit or a commit there. It doesn't see
  what a shell command writes, so the rule stands even when nothing stops it.
