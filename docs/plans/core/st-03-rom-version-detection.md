# Plan — The core recognises the ROM version and speaks its language (ST-03)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-03 — ROM version detection and the first address table](../../stories/st-03-rom-version-detection.md) · **Other plans:** none; the tool's code doesn't change (D1)

## 1. Current state

- `Startup.Run(memory, speech, languageCode)` says "Listo" if one byte of the
  header can be read, whatever that byte is
  (`src/AccessiblePlatinum.Core/Startup.cs:11-17`,
  `src/AccessiblePlatinum.Core/MemoryCheck.cs`, deleted by this story). Any DS game gets "Listo".
- `SpeechEvent` has one user, `MemoryCheck`
  (`src/AccessiblePlatinum.Core/SpeechEvent.cs`).
- `Messages.Text` takes arguments and falls back to English
  (`src/AccessiblePlatinum.Core/Messages.cs:41-45`); it can't say whether a
  language has a translation.
- The tool calls `Startup.Run` on every `Restart()` with Windows' display
  language and shows the text returned
  (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:43-47`).

Facts checked on 2026-12-06:

- The user's ROM has game code `CPUS` at header offset `0x0C` and revision 0
  at offset `0x1E`.
- BizHawk 2.11.1 puts the header in memory before the first frame: creating
  the console calls `ResetConsole` (`waterbox/melon/BizConsoleCreator.cpp`),
  which with `SkipFirmware` calls melonDS's `SetupDirectBoot`, and that copies
  the header's first `0x170` bytes to `0x027FFE00` (`src/NDS.cpp`).
  `SkipFirmware` is true by default, forced when there is no real BIOS, and
  true in both `config.ini` files on this machine. So the header is there when
  `Restart()` runs.

## 2. Design

`Startup.Run` keeps its signature; its third parameter is renamed
`displayLanguage`. All in `AccessiblePlatinum.Core`:

```csharp
/// What the ROM header says about the version. Read from the game's memory.
public sealed class RomHeader
{
    public const uint Address = 0x027FFE00;   // moved from MemoryCheck.HeaderAddress
    public string GameCode { get; }           // four characters; '?' for one that isn't printable ASCII
    public byte Revision { get; }
    public static RomHeader? Read(IMemory memory);  // null: unreadable, or no header there (D4)
}

/// Where things live in one ROM version's memory. Empty until a story needs an entry.
public sealed class AddressTable { }

/// A supported ROM version.
public sealed class RomVersion
{
    public MessageId GameName { get; }        // GamePlatinum
    public MessageId LanguageName { get; }    // LanguageSpanish
    public string LanguageCode { get; }       // "es"
    public AddressTable Addresses { get; }
}

/// The supported versions, by game code and revision.
public static class RomVersions
{
    public static RomVersion? Find(string gameCode, byte revision);  // null: not supported
}

/// The language the project's messages are said in (vision principle 5).
public static class MessageLanguage
{
    public static string Choose(string? romLanguage, string displayLanguage);
}
```

- The offsets `0x0C` (game code, 4 bytes) and `0x1E` (revision) are named
  constants in `RomHeader`, citing the DS cartridge header (GBATEK). They are
  the DS's, the same for every game, so they don't go in an `AddressTable`.
- `MessageLanguage.Choose` returns the first of the ROM's language and the
  display language that has a translation, else English. `Messages` gains
  `HasTranslation(string languageCode)`.
- `Startup.Run`, each outcome one message, interrupting:

  | Outcome | Says | Language |
  |---|---|---|
  | `RomHeader.Read` is null | `MemoryUnreadable` | display language |
  | `RomVersions.Find` is null | `VersionUnsupported` | display language |
  | supported | `VersionReady` | the ROM's |

  If speech fails it returns `SpeechUnavailable`, as today, in that outcome's
  language.
- Messages. `Ready` goes; these come:

  | MessageId | es | en |
  |---|---|---|
  | `VersionReady` | Listo. {game}, {language} | Ready. {game}, {language} |
  | `VersionUnsupported` | Versión no compatible: {code}, revisión {revision} | Unsupported version: {code}, revision {revision} |
  | `GamePlatinum` | Platino | Platinum |
  | `LanguageSpanish` | español | Spanish |

  The names in braces are positional placeholders in the code. The game code
  is said letter by letter: "C P U E" (D5).
- `MemoryCheck` and `SpeechEvent` are deleted (D2).

## 3. Constitution checklist

- atdd: ok — every outcome has a scenario written first (§5); the unit tests are pure logic
- core-puro: ok — memory through `IMemory`, the display language is a parameter
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — "ROM version", "game code", "revision" and "address table" enter the glossary in step 1
- fallos-esperados-sin-excepciones: ok — an unreadable header and an unsupported version are nulls the compiler makes the caller check, each with its message
- god-module: ok — `RomHeader` (header layout), `RomVersions` (what is supported), `MessageLanguage` (language rule), `Startup` (what is said at start)
- magic-address: ok — address and offsets named and cited in `RomHeader`; no other game address is added
- literal-speech-text: ok — game and language names are messages too

## 4. Risks

- **A player who turns `SkipFirmware` off and uses a real BIOS** starts the
  tool before the header is in memory. They hear "No puedo leer la memoria del
  juego" (D4), and reopening the tool once the game runs fixes it. Not
  handled further: the launcher's BizHawk has it on.
- **The game code's letters** depend on how the screen reader reads "C P U E".
  It can't be heard with the user's ROM, which is supported.
- **`MessagesTests`** formats every message with two arguments; the new ones
  take two at most.

## 5. Tests

New `tests/features/rom-version.feature`, tagged `@pending`, written first:

- **AC 1, 2, 3, 4, 6** — `CPUS` revision 0, display language es, en and fr: the
  player hears "Listo. Platino, español", and heard 1 message.
- **AC 1, 5, 6** — not supported, heard 1 message, in the display language:
  - `CPUE` revision 0, es: "Versión no compatible: C P U E, revisión 0"
  - `CPUE` revision 0, en and fr: "Unsupported version: C P U E, revision 0"
  - `CPUS` revision 1, es: "Versión no compatible: C P U S, revisión 1" (the
    revision counts, not only the game code)
- **D4** — the memory can be read but holds no ROM header (zeros), es: "No
  puedo leer la memoria del juego".

Existing scenarios:

- `announcements.feature`, "The memory can be read" — removed: it asserts the
  bare "Listo" / "Ready", which nobody hears any more.
- `announcements.feature`, "Speech fails" — its first step becomes "the game's
  memory can't be read": with a supported ROM the English row would now be in
  Spanish. Add the trace `# ST-03: AC 4` on its own line. The feature's
  description is updated.
- `announcements.feature`, the other two, and `memory-check.feature` — text
  unchanged. "The game's memory holds the ROM header" now writes a synthetic
  `CPUS` revision 0 header; the memory check's steps call `RomHeader.Read`.

Unit tests (pure logic):

- `MessageLanguage.Choose`: ROM language translated; not translated and
  display language translated; neither → English; no ROM language.
- `RomVersions.Find`: `CPUS` 0 has an address table.
- `RomHeader.Read`: a byte that isn't printable becomes `?`; null when only
  the revision can't be read.

By hand (no scenario until ST-04): the user hears "Listo. Platino, español"
from the launcher, with their ROM.

## 6. Steps

- [ ] 1 — `rom-version.feature` and its steps, the four glossary terms; empty
  types so the scenarios fail on behaviour, not compilation.
- [ ] 2 — `RomHeader`, `AddressTable`, `RomVersion`, `RomVersions`, with their
  unit tests.
- [ ] 3 — The messages, `Messages.HasTranslation`, `MessageLanguage` and its
  unit test.
- [ ] 4 — `Startup.Run`; the existing scenarios changed as in §5;
  `MemoryCheck`, `SpeechEvent` and `Ready` deleted; `dotnet test` and
  `dotnet format --verify-no-changes` clean.
- [ ] 5 — Docs: every "Listo" / "Ready" the tool says in `stack.md` (with a
  Spanish ROM, English Windows no longer changes it), and the example in the
  `magic-address` smell, now `RomHeader.Address`.
- [ ] 6 — Build the launcher on Windows (it builds the tool and the core); the
  user runs it and listens.

## 7. Open questions

## 8. Decisions

The user delegated D1–D6 to the recommendations. D4, and keeping
`memory-check.feature` in D2, came after that answer, from facts found later.

- **D1** — Core only. The header is five bytes, read one by one through
  today's `IMemory`; a `TryReadBytes` comes with the first story that reads
  text, along with the domain-list scan noted in ST-02's review (T7).
- **D2** — `MemoryCheck` and `SpeechEvent` are deleted: reading the header is
  now the memory check. `memory-check.feature` stays, with its steps bound to
  `RomHeader.Read`, because ST-01 is closed and names that file.
- **D3** — The language rule lives in `MessageLanguage`, not in `Messages`
  (ST-02's review left it to this plan, C8). A ROM language without
  translation falls to the display language before English. No supported
  version reaches that branch yet.
- **D4** — A game code of four zero bytes means there is no header in memory,
  and is said as `MemoryUnreadable`, not as an unsupported "? ? ? ?".
- **D5** — The game code is said with its letters separated, so a screen
  reader spells it instead of reading it as a word.
- **D6** — Game and language names are messages, and a version points at
  them. A whole sentence per version would repeat text for every version and
  language.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: none; the user delegated every choice.
- Repeated questions: none.
- Escaped: the first design deleted `memory-check.feature`, which a closed
  story names; found by reading the story rules after the grill. The
  cross-check found that "Speech fails" would contradict criterion 4 in its
  English row, and that the story had no scenario delta; both fixed.
- Gates: `scripts/sanchin check` green.
- Friction: the grill asked six questions in code vocabulary and the user
  couldn't follow them. None changed what the player hears except the spelled
  game code; the rest could have been decided in the plan and told in plain
  words.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:
