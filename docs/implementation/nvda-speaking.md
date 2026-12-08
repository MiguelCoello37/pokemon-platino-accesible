# When NVDA says it is speaking

[Docs](../index.md) · [Implementation notes](index.md)

`nvdaController_isSpeaking`, of NVDA's controller client (API 3.0, NVDA 2026.3 or later; an older NVDA answers error
1717). Measured on 2026-12-08, planning ST-21, with NVDA 2026.3.2 and the IBMTTS voice, against the sound of NVDA's
own audio session:

| What | Measured |
|---|---|
| From `speakText` until it says it is speaking | 30 to 50 ms |
| From when it says it has finished until the sound ends | about 0.3 s: the voice reports the end when it hands over the last sound |
| "Luchar" alone | speaking for 15 ms, heard for 0.27 s |
| Two texts in the queue | speaking without a gap from the first to the end of the second |
| After `cancelSpeech` | 30 to 50 ms until it says it isn't speaking |
| Each call | 0.2 ms |

It is also true when NVDA is speaking for another program, and false with speech off or paused
(`source/speech/speech.py`, `isSpeaking`). `Tolk_IsSpeaking` is always false with NVDA and works with SAPI.
