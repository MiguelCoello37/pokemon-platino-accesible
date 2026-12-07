using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using AccessiblePlatinum.Core;
using BizHawk.Client.Common;
using BizHawk.Client.EmuHawk;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// The tool's window in BizHawk: one read-only text box with the last message
/// said, for a screen reader to find (plan tool/st-02, D5). It wires BizHawk,
/// Tolk and Windows' display language to the core, and decides nothing.
/// </summary>
[ExternalTool(ToolName)]
public sealed class AccessiblePlatinumTool : ToolFormBase, IExternalToolForm
{
    /// <summary>The tool's name, in BizHawk's menu, the window title and the text box's accessible name.</summary>
    private const string ToolName = "Accessible Platinum";

    /// <summary>BizHawk's main window (the game's), found by its type's name: the tool references no other way to it.</summary>
    private const string MainFormTypeName = "MainForm";

    /// <summary>How long after opening the focus goes to the game: "Listo" has started and the screen reader has said the window.</summary>
    private static readonly TimeSpan HandOverDelay = TimeSpan.FromMilliseconds(1500);

    private const int MaxHandOverAttempts = 3;

    /// <summary>How long after the hand-over the message is said again: the screen reader has said the game's window.</summary>
    private static readonly TimeSpan SaidAgainDelay = TimeSpan.FromMilliseconds(1000);

    private readonly TolkSpeech _speech = new();
    private readonly Timer _handOver = new();
    private int _handOverAttempts;
    private bool _handOverPending;
    private readonly ISpeech _spoken;

    private readonly TextBox _lastMessage = new()
    {
        ReadOnly = true,
        Multiline = true,
        Dock = DockStyle.Fill,
        AccessibleName = ToolName,
    };

    public AccessiblePlatinumTool()
    {
        // Only the end-to-end suite sets the variable; the player's run is unchanged.
        var record = Environment.GetEnvironmentVariable(RecordedSpeech.RecordVariable);
        _spoken = string.IsNullOrEmpty(record) ? _speech : new RecordedSpeech(_speech, record!);
        ClientSize = new System.Drawing.Size(400, 120);
        Controls.Add(_lastMessage);
    }

    [RequiredApi]
    public IMemoryApi? MemoryApi { get; set; }

    protected override string WindowTitleStatic => ToolName;

    /// <summary>Called by BizHawk after the APIs are set, and again whenever a ROM is loaded or closed.</summary>
    public override void Restart()
    {
        var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        _lastMessage.Text = Startup.Run(new BizHawkMemory(MemoryApi!), _spoken, language);
        _handOverPending = true;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _lastMessage.Focus();

        _handOver.Tick += (_, _) => HandOver();
    }

    /// <summary>
    /// BizHawk gives the game no keys while a tool has the focus (ISSUE-01): the first time the tool is
    /// activated after it said its message, the window is found by the screen reader and then handed over.
    /// </summary>
    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (_handOverPending)
        {
            _handOverPending = false;
            _handOverAttempts = 0;
            _handOver.Interval = (int)HandOverDelay.TotalMilliseconds;
            _handOver.Start();
        }
    }

    /// <summary>
    /// One step of the hand-over: give the focus to the game and, once the screen reader has said its
    /// window, say the message again whole. A move of the player's own wins; a refusal is tried again.
    /// </summary>
    private void HandOver()
    {
        _handOver.Stop();
        if (ContainsFocus)
        {
            if (_handOverAttempts++ >= MaxHandOverAttempts)
            {
                return;
            }

            var game = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.GetType().Name == MainFormTypeName);
            game?.Activate();
            if (game is not null)
            {
                NativeMethods.SetForegroundWindow(game.Handle);
            }

            _handOver.Interval = (int)SaidAgainDelay.TotalMilliseconds;
            _handOver.Start();
        }
        else if (_handOverAttempts > 0)
        {
            // The screen reader has said the game's window by now and cut "Listo": say it whole.
            _spoken.Speak(_lastMessage.Text, interrupt: true);
            _handOverAttempts = 0;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _speech.Dispose();
            _handOver.Dispose();
        }

        base.Dispose(disposing);
    }
}

internal static class NativeMethods
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    internal static extern bool SetForegroundWindow(IntPtr window);
}
