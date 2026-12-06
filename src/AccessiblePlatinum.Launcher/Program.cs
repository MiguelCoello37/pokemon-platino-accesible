using System;
using System.Globalization;
using System.Windows.Forms;
using AccessiblePlatinum.Core;
using AccessiblePlatinum.Tool;

namespace AccessiblePlatinum.Launcher;

/// <summary>
/// Wires BizHawk, the file dialog, Tolk and Windows' display language to the
/// core's <see cref="Launch"/>, and decides nothing.
/// </summary>
internal static class Program
{
    /// <summary>The product's name, the title of the window shown when speech fails.</summary>
    private const string ProductName = "Accessible Platinum";

    /// <summary>The longest the launcher stays open for SAPI to finish a message.</summary>
    private static readonly TimeSpan SpeechLimit = TimeSpan.FromSeconds(20);

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var emulator = new BizHawkEmulator(AppDomain.CurrentDomain.BaseDirectory);

        using var speech = new TolkSpeech();
        var unspoken = Launch.Run(emulator, new RomDialog(), speech, language);
        if (unspoken is null)
        {
            speech.WaitUntilSaid(SpeechLimit);
        }
        else
        {
            MessageBox.Show(unspoken, ProductName);
        }
    }
}
