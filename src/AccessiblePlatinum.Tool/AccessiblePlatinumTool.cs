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

    private readonly TolkSpeech _speech = new();
    private readonly Timer _handOver = new();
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
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _lastMessage.Focus();

        // BizHawk gives the game no keys while a tool has the focus (ISSUE-01): after the
        // window has been found by the screen reader and "Listo" has started, hand it over.
        _handOver.Interval = (int)HandOverDelay.TotalMilliseconds;
        _handOver.Tick += (_, _) =>
        {
            _handOver.Stop();

            // Only if the player is still in this window: a move of theirs wins.
            if (ContainsFocus)
            {
                Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.GetType().Name == MainFormTypeName)?.Activate();
            }
        };
        _handOver.Start();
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
