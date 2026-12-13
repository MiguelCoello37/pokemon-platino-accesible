using System;
using System.Globalization;
using System.Windows.Forms;
using AccessiblePlatinum.Core;
using BizHawk.Client.Common;
using BizHawk.Client.EmuHawk;
using Shortcut = AccessiblePlatinum.Core.Shortcut;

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

    private readonly TolkSpeech _speech = new();
    private readonly ISpeech _spoken;
    private readonly FocusHandOver _handOver;
    private readonly ShortcutKeys _shortcutKeys;
    private BizHawkTouchScreen _touchScreen = new();
    private BizHawkPad _pad = new();
    private GameSession? _session;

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
        _handOver = new FocusHandOver(this, () => _spoken.Speak(_lastMessage.Text, interrupt: true));
        _shortcutKeys = new ShortcutKeys(Press);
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
        // A touch left over from another game is lost with it.
        _touchScreen = new BizHawkTouchScreen();
        // A walk under way goes with its game: a new pad holds nothing.
        _pad = new BizHawkPad();
        _session = GameSession.Start(new BizHawkMemory(MemoryApi!), new BizHawkRom(MemoryApi!), _spoken, _touchScreen, _pad, ShortcutKeys.TouchScreenKey.ToString(), language);
        _lastMessage.Text = _session.WindowText;
        _handOver.Arm();
    }

    /// <summary>Called by BizHawk before each frame, just after it clears its input overrides: the touch and the walk's D-pad go in there (plan tool/st-10, section 1, and tool/st-63).</summary>
    protected override void UpdateBefore() => BeforeFrame();

    /// <summary>Called instead of <see cref="UpdateBefore"/> while BizHawk runs in turbo.</summary>
    protected override void FastUpdateBefore() => BeforeFrame();

    /// <summary>Called by BizHawk after each frame, after a rewind and after loading a state.</summary>
    protected override void UpdateAfter() => AfterFrame();

    /// <summary>Called instead of <see cref="UpdateAfter"/> while BizHawk runs in turbo: pages are said then too (plan tool/st-07, D1).</summary>
    protected override void FastUpdateAfter() => AfterFrame();

    private void BeforeFrame()
    {
        _pad.BeforeFrame(InputManager);
        _touchScreen.BeforeFrame(InputManager);
    }

    private void AfterFrame()
    {
        // Before the session looks at the game, so what it holds next starts from the player's input alone.
        _pad.AfterFrame(InputManager);
        if (_session is null)
        {
            return;
        }

        _session.AfterFrame();
        ShowWindowText(_session);
    }

    /// <summary>The player pressed one of the project's keys in the game's window: between two frames, also with the game paused.</summary>
    private void Press(Shortcut shortcut, bool held)
    {
        if (_session is null)
        {
            return;
        }

        _session.Press(shortcut, held);
        ShowWindowText(_session);
    }

    private void ShowWindowText(GameSession session)
    {
        // Only a change reaches the tool's window, so the screen reader has nothing new to read otherwise.
        if (_lastMessage.Text != session.WindowText)
        {
            _lastMessage.Text = session.WindowText;
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // BizHawk makes the game's window the owner, and Windows keeps an owned window in front of its owner (ISSUE-03).
        Owner = null;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _lastMessage.Focus();
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        _handOver.Activated();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _shortcutKeys.Dispose();
            _speech.Dispose();
            _handOver.Dispose();
        }

        base.Dispose(disposing);
    }
}
