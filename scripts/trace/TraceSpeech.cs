using System;
using System.IO;
using System.Text;
using AccessiblePlatinum.Core;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Never speaks: writes what would be said into the trace's log, among the actions.
/// Only build-tool.ps1 compiles it, into its own copy of the tool.
/// </summary>
public sealed class TraceSpeech : ISpeech, IDisposable
{
    internal static readonly string Work = Environment.GetEnvironmentVariable("AP_TRACE") ?? throw new InvalidOperationException("AP_TRACE is unset: start BizHawk with run.ps1.");

    private int _frame;

    public bool IsSpeaking => false;

    public bool Speak(string text, bool interrupt)
    {
        Log((interrupt ? "SAY! " : "SAY+ ") + text.Replace("\r", "").Replace("\n", " "));
        return true;
    }

    public void Silence() => Log("silence");

    public void Dispose()
    {
    }

    /// <summary>Presses the project's key that the action "key" left in key.txt.</summary>
    public void AfterFrame(Action<Shortcut, bool> press)
    {
        _frame++;
        var asked = Work + "/key.txt";
        if (!File.Exists(asked))
        {
            return;
        }

        var name = File.ReadAllText(asked).Trim();
        File.Delete(asked);
        if (Enum.TryParse<Shortcut>(name, out var shortcut))
        {
            press(shortcut, false);
        }
        else
        {
            Log("unknown key: " + name);
        }
    }

    internal void Log(string line)
    {
        // actions.lua keeps the same file open.
        using var stream = new FileStream(Work + "/out/log.txt", FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
        var bytes = new UTF8Encoding(false).GetBytes("[" + _frame + "] " + line + "\n");
        stream.Write(bytes, 0, bytes.Length);
    }
}
