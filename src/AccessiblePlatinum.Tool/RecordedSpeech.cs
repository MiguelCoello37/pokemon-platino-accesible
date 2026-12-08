using System.IO;
using System.Text;
using AccessiblePlatinum.Core;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Says through another <see cref="ISpeech"/> and records each text that was
/// accepted, one line per text, so the end-to-end suite can tell what the player
/// heard (plan tool/st-04, §2). It copies what was said; it chooses neither text nor moment.
/// </summary>
public sealed class RecordedSpeech : ISpeech
{
    /// <summary>The variable that holds the record's path; without it nothing is recorded.</summary>
    public const string RecordVariable = "ACCESSIBLE_PLATINUM_SPEECH_FILE";

    private readonly ISpeech _inner;
    private readonly string _path;

    public RecordedSpeech(ISpeech inner, string path)
    {
        _inner = inner;
        _path = path;
    }

    public bool IsSpeaking => _inner.IsSpeaking;

    public bool Speak(string text, bool interrupt)
    {
        var spoken = _inner.Speak(text, interrupt);
        if (spoken)
        {
            // Opened and closed for each text, so it can be read meanwhile (D6).
            var line = text.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ') + "\n";
            using var stream = new FileStream(_path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            var bytes = new UTF8Encoding(false).GetBytes(line);
            stream.Write(bytes, 0, bytes.Length);
        }

        return spoken;
    }

    // The record is of texts said: a silence leaves no line.
    public void Silence() => _inner.Silence();
}
