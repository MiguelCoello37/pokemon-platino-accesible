---
id: ST-103
state: pending
holder: st-103-core-in-folders
kind: technical
plan: docs/plans/core/st-103-core-in-folders.md
---
# ST-103 — The core and its tests are in folders by what they are about

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-103-core-in-folders.md)

The core keeps its 325 files in one folder, and its acceptance suite its 189 in
another. What belongs together is only told by the first word of its name, and a new
file goes to the same heap. The user asked for folders on 2027-01-01.

What stood in the way are the plans. Sanchin checks that every citation of a line of
code in the docs, `src/…/File.cs:12`, names a file that exists and has that line, and
it also forbids editing the plan of an implemented story. So a closed plan, which
tells how the code was on the day it was built, holds today's code in place: moving
the core's files breaks 287 citations, all in plans, 61 of them closed and two not
built yet ([ST-49](st-49-shop-buy.md) and [ST-76](st-76-region-map-places.md)). The
validator has no setting that frees a closed plan from it: `plans.legacy` skips other
rules.

## Acceptance criteria

1. A citation of a line of code in the plan of an implemented story is no longer
   checked against today's code. In every other document it still is, and a file or a
   line that doesn't exist still turns `scripts/check` red, naming the document and
   the citation.
2. Everything else that is checked of closed plans and stories stays: their sections,
   the constitution's checklist, and that nobody edits them. No closed plan or story
   is edited by this story.
3. The core's files are in folders by what they are about, such as the battle, the
   map, the walk or the Bag. Only what the whole core shares stays outside them, and
   the plan says what that is.
4. The acceptance suite's files follow the core's folders, so that what tests a
   folder is found under the same name.
5. The docs say what each folder holds, in one place, so that whoever adds a file
   knows where it goes.
6. Open documents that name a file's path are updated: the plans of ST-49 and ST-76,
   and [ISSUE-02](../issues/issue-02-lists-unreadable-memory.md).
7. Files are only moved: besides what a move itself asks for, no line of code, test
   or scenario changes, git follows each file's history across the move, and every
   test passes as before.

## Out of scope

- Splitting, joining or renaming files or types.
- Taking off the lists of exceptions the plans that are there only for their
  citations: it can be done once criterion 1 holds, if nothing else asks for it.
- Changing Sanchin itself, whose rule this repository works around.
- Folders for the tool and the launcher, which have few files.

## Notes for the plan

- Tried in a throwaway clone on 2027-01-01: with `docs.code_reference_globs` empty in
  the adapter, which turns the check off, and the core's files moved,
  `scripts/sanchin check` passes and the core builds. A script of this repository
  would then check the open documents, as `scripts/dated-rules` does for the rules
  with a date ([decision 0004](../architecture/decisions/0004-solid.md), point 4).
  The suite wasn't run with the files moved.
- To settle: whether the namespace stays one for the whole core. One each would edit
  nearly every file, against criterion 7.
- It collides with any work in flight that touches the core, so it is built with
  nothing else open, before [ST-97](st-97-snowpoint-gym-ice.md) (user, 2027-01-01).

## Retro

- Corrections: the user didn't accept that the docs' citations kept the files in one
  folder.
- Repeated questions: none.
- Escaped:
- Gates:
- Friction:
