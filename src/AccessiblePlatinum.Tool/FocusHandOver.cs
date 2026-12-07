using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// BizHawk gives the game no keys while a tool has the focus (ISSUE-01). The first time the tool's
/// window is activated after its message was said, this waits for the screen reader to find the
/// window, hands the focus to BizHawk's main window (the game's), and, once the screen reader has
/// said that window, asks for the message to be said again whole. Windows may refuse the move, so
/// it is tried again. A move of the player's own wins: it only acts while the tool has the focus.
/// </summary>
internal sealed class FocusHandOver : IDisposable
{
    /// <summary>BizHawk's main window, found by its type's name: the tool references no other way to it.</summary>
    private const string MainFormTypeName = "MainForm";

    private const int MaxAttempts = 3;

    /// <summary>From the tool's activation to the move: "Listo" has started and the screen reader has said the tool's window.</summary>
    private static readonly TimeSpan MoveDelay = TimeSpan.FromMilliseconds(1500);

    /// <summary>From the move to saying the message again: the screen reader has said the game's window.</summary>
    private static readonly TimeSpan SayAgainDelay = TimeSpan.FromMilliseconds(1000);

    private readonly Form _tool;
    private readonly Action _sayAgain;
    private readonly Timer _timer = new();
    private int _attempts;
    private bool _pending;

    public FocusHandOver(Form tool, Action sayAgain)
    {
        _tool = tool;
        _sayAgain = sayAgain;
        _timer.Tick += (_, _) => Step();
    }

    /// <summary>The tool has said its message: the next activation of its window starts the hand-over.</summary>
    public void Arm() => _pending = true;

    /// <summary>The tool's window was activated.</summary>
    public void Activated()
    {
        if (!_pending)
        {
            return;
        }

        _pending = false;
        _attempts = 0;
        _timer.Interval = (int)MoveDelay.TotalMilliseconds;
        _timer.Start();
    }

    public void Dispose() => _timer.Dispose();

    private void Step()
    {
        _timer.Stop();
        if (_tool.ContainsFocus)
        {
            if (_attempts++ >= MaxAttempts)
            {
                return;
            }

            var game = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.GetType().Name == MainFormTypeName);
            game?.Activate();
            if (game is not null)
            {
                SetForegroundWindow(game.Handle);
            }

            _timer.Interval = (int)SayAgainDelay.TotalMilliseconds;
            _timer.Start();
        }
        else if (_attempts > 0)
        {
            _sayAgain();
            _attempts = 0;
        }
    }

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr window);
}
