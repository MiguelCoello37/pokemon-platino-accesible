# Tolk

[Docs](../../docs/index.md)

The tool speaks through [Tolk](https://github.com/dkager/tolk), which talks
to the running screen reader, or to SAPI when none runs. Tolk has no
releases, so `Tolk.dll` is built here from source; the tool loads it
dynamically and declares its functions itself (`NativeTolk`), so no Tolk
source is compiled into the project's assemblies
([plan tool/st-02, D4](../../docs/plans/tool/st-02-walking-skeleton.md#8-decisions)).

| File | What it is | License |
|---|---|---|
| `Tolk.dll` | Tolk, x64, built by [`scripts/build-tolk.cmd`](../../scripts/build-tolk.cmd) from unmodified source, without the Java bindings (no JDK needed). | LGPLv3, [`LICENSE.txt`](LICENSE.txt) |
| `nvdaControllerClient64.dll` | NVDA's controller client, copied unchanged from Tolk's `libs/x64/`. Tolk loads it to talk to NVDA. | LGPL 2.1, [`LICENSE-NVDA.txt`](LICENSE-NVDA.txt) |

`SAAPI64.dll`, Tolk's System Access client, is not shipped: its license isn't
stated. Without it only System Access support is lost.

## How it was built

- Source: `dkager/tolk` commit `e5149f0cb6ef9b941673017e0e7b7c409e485fbe`
  (2024-06-08), the last one; the source is at
  <https://github.com/dkager/tolk/tree/e5149f0cb6ef9b941673017e0e7b7c409e485fbe>.
- Toolchain: Visual Studio Build Tools 2026 (18.12.1), MSVC 19.52.37029 for x64.
- Command: `scripts\build-tolk.cmd`, which compiles the x64 line of Tolk's
  `src/Makefile` without `/D_WITH_JNI` and `TolkJNI.cpp`, with `/Brepro` so
  the output doesn't change between builds.

## SHA-256

```text
d7506707b2e649bfa507faf117cf87d11516c12a82427ee00af40a14191998d2  Tolk.dll
41c1f5df5997e798fcfbf7c8f2589de811e768b069a60710600cf57cb23a0b09  nvdaControllerClient64.dll
```

To check them, run `scripts\build-tolk.cmd` with the same toolchain and
compare the hashes it prints with these; another compiler version gives a
different `Tolk.dll`. Updating Tolk means changing `TOLK_COMMIT` in the
script, rebuilding, copying `build\tolk\Tolk.dll` and
`nvdaControllerClient64.dll` here, and updating this page.
