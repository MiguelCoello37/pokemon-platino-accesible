"""scripts/citations, run as a command over a small repository of its own."""

import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parent.parent / "citations"
MISSING = "`src/Gone.cs:1`"
PAST_THE_END = "`src/Walking.cs:4`"
RANGE_PAST_THE_END = "`src/Walking.cs:2-4`"
BROKEN = {
    MISSING: "path not found: src/Gone.cs",
    PAST_THE_END: "line 4 out of range for src/Walking.cs",
    RANGE_PAST_THE_END: "line 4 out of range for src/Walking.cs",
}


class CitationsTests(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.root = Path(folder.name)
        self.write("src/Walking.cs", "one\ntwo\nthree\n")

    def write(self, path, text):
        file = self.root / path
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text(text, encoding="utf-8")

    def write_story(self, state, text=""):
        self.write("docs/stories/st-01-walk.md", f"---\nid: ST-01\nstate: {state}\n---\n# ST-01\n{text}\n")

    def run_script(self):
        return subprocess.run([sys.executable, str(SCRIPT), str(self.root)], capture_output=True, text=True)

    def assert_fails(self, *lines):
        result = self.run_script()
        self.assertEqual((result.stdout.splitlines(), result.returncode), (list(lines), 1), result.stderr)

    def assert_passes(self, count):
        result = self.run_script()
        self.assertEqual((result.stdout, result.returncode), (f"citations: {count} in open documents OK\n", 0), result.stderr)

    def test_an_open_plan_is_checked(self):
        for state in ("planned", "in progress"):
            for citation, problem in BROKEN.items():
                with self.subTest(state=state, citation=citation):
                    self.write_story(state)
                    self.write("docs/plans/core/st-01-walk.md", f"# Plan\n\nSee {citation}.\n")
                    self.assert_fails(f"docs/plans/core/st-01-walk.md:3: {problem}")

    def test_the_plan_of_an_implemented_story_is_not(self):
        self.write_story("implemented")
        for component in ("core", "tool"):
            self.write(f"docs/plans/{component}/st-01-walk.md", " ".join(BROKEN))
        self.assert_passes(0)

    def test_every_other_document_is_checked(self):
        for citation, problem in BROKEN.items():
            with self.subTest(citation=citation):
                self.write_story("implemented", citation)
                self.write("docs/issues/issue-01-walk.md", citation)
                self.write("docs/plans/core/st-02-no-story.md", citation)
                self.assert_fails(
                    f"docs/issues/issue-01-walk.md:1: {problem}",
                    f"docs/plans/core/st-02-no-story.md:1: {problem}",
                    f"docs/stories/st-01-walk.md:6: {problem}")

    def test_only_the_frontmatter_says_the_state(self):
        self.write_story("planned", "state: implemented")
        self.write("docs/plans/core/st-01-walk.md", MISSING)
        self.assert_fails(f"docs/plans/core/st-01-walk.md:1: {BROKEN[MISSING]}")

    def test_a_story_without_frontmatter_closes_no_plan(self):
        self.write("docs/stories/st-01-walk.md", "# ST-01\nstate: implemented\n")
        self.write("docs/plans/core/st-01-walk.md", MISSING)
        self.assert_fails(f"docs/plans/core/st-01-walk.md:1: {BROKEN[MISSING]}")

    def test_one_of_the_files_of_that_name_having_the_line_is_enough(self):
        self.write("tests/Walking.cs", "one\n")
        self.write("docs/index.md", "`Walking.cs:3` and `./src/Walking.cs:3`")
        self.assert_passes(2)

    def test_a_file_is_found_by_its_name_alone_in_a_folder(self):
        self.write("tests/Suite/Walk/WayTests.cs", "one\n")
        self.write("docs/index.md", "`WayTests.cs:1` and `src/Walking.cs:1-3`")
        self.assert_passes(2)

    def test_a_name_is_not_the_end_of_another(self):
        self.write("src/BikeRiding.cs", "one\n")
        self.write("docs/index.md", "`Riding.cs:1`")
        self.assert_fails("docs/index.md:1: path not found: Riding.cs")

    def test_what_a_build_leaves_is_not_code(self):
        self.write("src/Core/obj/Made.cs", "one\n")
        self.write("src/Core/bin/Made.cs", "one\n")
        self.write("docs/index.md", "`Made.cs:1`")
        self.assert_fails("docs/index.md:1: path not found: Made.cs")


if __name__ == "__main__":
    unittest.main()