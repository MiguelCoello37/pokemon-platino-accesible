using System;
using AccessiblePlatinum.Core;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Speech through Tolk: the running screen reader, or SAPI when none runs.
/// Tolk isn't thread-safe: use it from the window's thread only.
/// </summary>
public sealed class TolkSpeech : ISpeech, IDisposable
{
    private readonly bool _loaded = NativeTolk.TryLoad();

    public bool Speak(string text, bool interrupt) => _loaded && NativeTolk.Tolk_Output(text, interrupt);

    public void Dispose()
    {
        if (_loaded)
        {
            NativeTolk.Tolk_Unload();
        }
    }
}
