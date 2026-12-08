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

    /// <summary>
    /// How long a text just accepted counts as being spoken: NVDA takes 30 to 50 ms to say
    /// it is speaking (docs/implementation/nvda-speaking.md; plan tool/st-21, D2).
    /// </summary>
    private static readonly TimeSpan AboutToSpeak = TimeSpan.FromMilliseconds(100);

    private readonly Stopwatch _sinceAccepted = new();

    private readonly bool _loaded = NativeTolk.TryLoad();

    public bool IsSpeaking =>
        _loaded
        && ((_sinceAccepted.IsRunning && _sinceAccepted.Elapsed < AboutToSpeak)
            || NativeTolk.Tolk_IsSpeaking()
            || NativeNvda.IsSpeaking());

    public bool Speak(string text, bool interrupt)
    {
        var accepted = _loaded && NativeTolk.Tolk_Output(text, interrupt);
        if (accepted)
        {
            _sinceAccepted.Restart();
        }

        return accepted;
    }

    public void Silence()
    {
        _sinceAccepted.Reset();
        if (_loaded)
        {
            NativeTolk.Tolk_Silence();
        }
    }

    /// <summary>
    /// Returns when the text has been said, or after `limit`: SAPI goes silent
    /// when its process ends. Tolk can't tell when NVDA speaks, so with it
    /// this returns after <see cref="StartLimit"/>; NVDA goes on by itself.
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
