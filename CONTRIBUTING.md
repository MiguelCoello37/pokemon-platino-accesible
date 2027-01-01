# Contributing

Thank you for wanting to help blind players play Pokémon Platinum. This
guide says how the project works and what a contribution needs before it can
be merged. Read [docs/vision.md](docs/vision.md) first: its design principles
decide whether a feature belongs here, above all the first one, **parity, no
cheats**.

You can write issues and talk to the maintainer in Spanish or English. The
repository's documents and code are written in English.

## The rules

1. **Sanchin is mandatory.** Every change to the code, the scenarios or the
   project's documents goes through [sanchin](https://github.com/rai22474/sanchin),
   the process this project follows. Its adapter is
   [.claude/sanchin.yaml](.claude/sanchin.yaml). A pull request that skips it
   (code with no story or issue behind it, no scenarios, no plan, no reviews,
   no retro) is closed, however good the code is. Fixing a typo in a document
   is the only exception.
2. **Everything goes in through a pull request**, and only the maintainer
   merges. `main` is protected: no one else can push to it.
3. **The game never enters the repository.** No ROM, no saved game, no save
   state, no file extracted from them: the player brings their own copy
   (principle 3 of the vision). `.gitignore` covers the usual extensions; check
   your diff anyway.
4. **Take a piece of work before you start it.** Comment on its GitHub issue,
   or open one, so that two people don't build the same story.

## How sanchin works here

Sanchin splits the work into roles, each a Claude Code skill. You run the
role the work needs and follow what it asks of you:

| Work | Role | What it leaves |
|---|---|---|
| A new feature or a change players notice | `product-owner` | A story in [docs/stories/](docs/stories/index.md) with its acceptance scenarios, ready. |
| Designing a ready story | `tech-lead` | One plan per component in [docs/plans/](docs/plans/index.md); the story planned. |
| Building a planned story | `developer` | The scenarios red and then green, both reviews, the retro, the story implemented. |
| A known bug | `maintainer` | A regression scenario and the fix, through the short lane. |
| A change of architecture, a new tool or dependency | `architect` | A decision record in [docs/architecture/decisions/](docs/architecture/decisions/). |
| Reviewing against the standards and the spec | `reviewer` | Run by the developer and the maintainer at their review step. |

A new idea starts as a GitHub issue. Talk it over with the maintainer before
writing a story: the product owner's grill is done with them, because they
decide what the product is.

Every decision lives in [docs/](docs/index.md). Start at its index, and read
only the part the work needs: the glossary for every name, the
constitution in [docs/architecture/](docs/architecture/index.md) when
planning or reviewing, [docs/implementation/](docs/implementation/index.md)
before looking something up in BizHawk or NVDA.

## Setting up

The code is built in WSL and on Windows: the core and its acceptance suite
run in WSL (and in CI), the tool, the launcher and the end-to-end suite need
Windows, because they need BizHawk.

1. **WSL with Ubuntu**, and in it the .NET 8 SDK, Python 3,
   [uv](https://docs.astral.sh/uv/) and git. Clone your fork inside WSL, for
   example in `~/projects/pokemon-platino-accesible`.
2. **Claude Code in WSL.** Open it in the repository and trust the folder:
   [.claude/settings.json](.claude/settings.json) adds the sanchin
   marketplace and enables the plugin. If the skills don't appear, run
   `claude plugin marketplace add rai22474/sanchin` and
   `claude plugin install sanchin@sanchin --scope project`.
3. **On Windows:** the .NET SDK (8 or newer), BizHawk 2.11.1 with
   `BIZHAWK_HOME` pointing at it, a screen reader (NVDA) and your own
   Spanish Pokémon Platinum ROM. [docs/stack/tool.md](docs/stack/tool.md)
   says how.
4. Check that everything works: `scripts/check` in WSL runs the tests, the
   format gate, sanchin's validator and the checks of this repository's own.

[docs/stack/](docs/stack/index.md) has the rest: building and testing, the
end-to-end suite and its save states, and how each part is checked by ear.

## Doing a piece of work

1. Fork the repository and create a branch named like the story's file
   (`st-56-summary-skills`) or the issue's (`issue-06-other-level-of-a-bridge`).
2. In Claude Code, ask for the role and the work: "developer, ST-56". The
   role claims the story and moves its state; in your fork those are commits
   on your branch.
3. Follow the role to the end: scenarios, plans, implementation, the
   standards and spec reviews, the gates (`scripts/check`, and
   `scripts\windows-checks.ps1` on Windows when the tool, the launcher or the
   end-to-end suite change), the check by ear in
   [docs/stack/by-ear.md](docs/stack/by-ear.md) when what is heard changes,
   and the retro.
4. **Stop at the merge step.** The adapter says `merge: local` because the
   maintainer merges on their own machine; you don't run `scripts/merge-story`.
   Rebase on `main`, push your branch and open a pull request to `main`
   instead.
5. Fill in the pull request's checklist. CI must be green.

The maintainer reviews the pull request, may check it by ear with their own
game, and merges it. Expect questions: that is the process working.

## Conventions

- Names come from the [glossary](docs/glossary/index.md); a new term goes
  there first.
- Comments say why, never what: a good name replaces them.
- What the player hears is in the language of their ROM; the project's own
  messages too.
- The repeated steps are scripts, listed in
  [docs/stack/build-and-test.md](docs/stack/build-and-test.md): use them
  rather than commands of your own.

## License

The project is licensed under the [GNU GPL, version 3](LICENSE). By
contributing you agree that your contribution is licensed under it too.
