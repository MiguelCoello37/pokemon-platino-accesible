using System;
using System.Windows.Forms;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// T alone, pressed in the game's window, asks for the page to be said again
/// (plan tool/st-08). The key goes no further: neither the game nor the screen
/// reader's echo of typed characters gets it (D1). Held down, it asks once (D2).
/// With a modifier, in another window or with BizHawk's menu open, it passes
/// untouched (D3).
/// </summary>
internal sealed class RepeatKey : IMessageFilter, IDisposable
{
    // Windows' key message (WM_KEYDOWN); Alt+T arrives as another one (WM_SYSKEYDOWN).
    private const int KeyDownMessage = 0x0100;

    // Bit 30 of the key message's LParam: the key was already down, so this is Windows' key repeat.
    private const long WasDownBit = 1L << 30;

    private readonly Action _repeat;

    public RepeatKey(Action repeat)
    {
        _repeat = repeat;
        Application.AddMessageFilter(this);
    }

    public bool PreFilterMessage(ref Message m)
    {
        if (m.Msg != KeyDownMessage
            || (Keys)(int)m.WParam != Keys.T
            || Control.ModifierKeys != Keys.None
            || !GameWindow.TakesKeys)
        {
            return false;
        }

        if ((m.LParam.ToInt64() & WasDownBit) == 0)
        {
            _repeat();
        }

        return true;
    }

    public void Dispose() => Application.RemoveMessageFilter(this);
}
