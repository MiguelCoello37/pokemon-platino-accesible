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
| `nvdaControllerClient64.dll` | NVDA's controller client, unchanged: `x64/nvdaControllerClient.dll` of NVDA 2026.3.2's, with the name Tolk looks for. Tolk loads it to talk to NVDA, and the tool asks it whether NVDA is speaking (`NativeNvda`), which the client that comes with Tolk can't tell. | LGPL 2.1, [`LICENSE-NVDA.txt`](LICENSE-NVDA.txt) |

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

## Where NVDA's client comes from

`nvda_2026.3.2_controllerClient.zip`, from
<https://download.nvaccess.org/releases/2026.3.2/>, SHA-256
`6ce5e351429a0c992ccfaf3526fee32f2ef13dfa53c5a7189fda11c1f82c957b`
([plan tool/st-21, D1](../../docs/plans/tool/st-21-battle-actions.md#8-decisions)).
Its source is in <https://github.com/nvaccess/nvda>.
Updating it means copying the DLL of a newer zip here, with the same name, and
updating this page.

## SHA-256

```text
d7506707b2e649bfa507faf117cf87d11516c12a82427ee00af40a14191998d2  Tolk.dll
41160c1a1b2cf753d9fa51075eef9da0ca48415d59b1d0015affe5fcea42285c  nvdaControllerClient64.dll
```

To check `Tolk.dll`, run `scripts\build-tolk.cmd` with the same toolchain and
compare the hash it prints with this one; another compiler version gives a
different `Tolk.dll`. Updating Tolk means changing `TOLK_COMMIT` in the
script, rebuilding, copying `build\tolk\Tolk.dll` here, and updating this page.
