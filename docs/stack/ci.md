# Continuous integration

[Docs](../index.md) · [Stack](index.md)

`.github/workflows/ci.yml` runs on every push to `main` and on every pull
request, on `ubuntu-latest`, and does one thing:
`dotnet test`, the core's acceptance suite. `@pending` and `@e2e` scenarios
are skipped as in the default local run, because the workflow sets neither
`ACCESSIBLE_PLATINUM_RUN_PENDING` nor `ACCESSIBLE_PLATINUM_E2E`. It needs no
ROM, save state or Windows component, and has read-only access to the
repository.

The workflow installs the .NET 8 SDK, but `global.json` rolls forward to the
newest major installed, and `ubuntu-latest` ships newer ones: the first run
built and tested with SDK 11.0.100, and the step `dotnet --version` prints
which SDK each run used. So CI can fail on a newer SDK's warnings
(`TreatWarningsAsErrors`) before WSL, which has only SDK 8, does.

It doesn't build the BizHawk tool or the launcher, run the end-to-end suite
(local, on Windows, with the player's ROM) or check formatting
(`dotnet format --verify-no-changes` is a local pre-commit gate). Whether it
is a required check for merging is a branch protection setting on GitHub, not
part of the repository.
