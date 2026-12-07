using System;
using System.Diagnostics;
using System.Threading;
using AccessiblePlatinum.Core;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Speech through Tolk: the running screen reader, or SAPI when none runs.
/// Tolk isn't thread-safe: use it from the window's thread only. The launcher
/// compiles this file too (plan launcher/st-06, D3).
/// </summary>
public sealed class TolkSpeech : ISpeech, IDisposable
{
    /// <summary>How long SAPI may take to start speaking a text it has accepted.</summary>
    private static readonly TimeSpan StartLimit = TimeSpan.FromSeconds(1);

    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(20);

    private readonly bool _loaded = NativeTolk.TryLoad();

    public bool Speak(string text, bool interrupt) => _loaded && NativeTolk.Tolk_Output(text, interrupt);

    public void Silence()
    {
        if (_loaded)
        {
            NativeTolk.Tolk_Silence();
        }
    }

    /// <summary>
    /// Returns when the text has been said, or after `limit`: SAPI goes silent
    /// when its process ends. NVDA doesn't report when it speaks, so with it
    /// this returns after <see cref="StartLimit"/>; it goes on by itself.
    /// </summary>
    public void WaitUntilSaid(TimeSpan limit)
    {
        if (_loaded && WaitUntilSpeakingIs(true, StartLimit))
        {
            WaitUntilSpeakingIs(false, limit);
        }
    }

    public void Dispose()
    {
        if (_loaded)
        {
            NativeTolk.Tolk_Unload();
        }
    }

    private static bool WaitUntilSpeakingIs(bool speaking, TimeSpan limit)
    {
        var waited = Stopwatch.StartNew();
        while (NativeTolk.Tolk_IsSpeaking() != speaking)
        {
            if (waited.Elapsed >= limit)
            {
                return false;
            }

            Thread.Sleep(PollInterval);
        }

        return true;
    }
}
