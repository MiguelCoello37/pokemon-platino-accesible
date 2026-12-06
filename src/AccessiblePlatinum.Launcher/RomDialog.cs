using System;
using System.Threading;
using System.Windows.Forms;
using AccessiblePlatinum.Core;

namespace AccessiblePlatinum.Launcher;

/// <summary>The standard Windows open-file dialog, for the player to choose the ROM.</summary>
internal sealed class RomDialog : IRomChooser
{
    private const string RomFiles = "*.nds";
    private const string AllFiles = "*.*";

    /// <summary>
    /// Lets the screen reader announce where the focus goes when the dialog
    /// closes, so that announcement doesn't cut the launcher's message.
    /// </summary>
    private static readonly TimeSpan FocusAnnouncement = TimeSpan.FromMilliseconds(300);

    public string? ChooseRom(string prompt)
    {
        using var dialog = new OpenFileDialog { Title = prompt, Filter = $"{RomFiles}|{RomFiles}|{AllFiles}|{AllFiles}" };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            return dialog.FileName;
        }

        Thread.Sleep(FocusAnnouncement);
        return null;
    }
}
