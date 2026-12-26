using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AccessiblePlatinum.Core;
using Shortcut = AccessiblePlatinum.Core.Shortcut;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// The project's keys in the game's window: T asks for the page to be said again (plan
/// tool/st-08), C for the screen to be touched (plan tool/st-10), J, K and L for the
/// places of the map (plan tool/st-19), G for the way to the selected one (plan tool/st-43), Shift+G to walk it or stop walking (plan tool/st-63), Shift+J, Shift+K and Shift+L for their category
/// (plan tool/st-26), H for the opposing Pokémon in battle (plan
/// tool/st-24), Shift+H for the player's (plan tool/st-23), N for the money (plan tool/st-48) and V for a hint in the
/// Veilstone Gym and the Pastoria Gym (plan tool/st-74). The key goes no further:
/// neither the game nor the screen reader's echo of typed characters gets it (plan
/// tool/st-08, D1). Windows' key repeats are passed on as held, and the core ignores them
/// (plan core/st-10, D4). A key is bound with its modifiers: with any other, in another
/// window or with BizHawk's menu open, the key passes untouched (plan tool/st-08, D3).
/// </summary>
internal sealed class ShortcutKeys : IMessageFilter, IDisposable
{
    // Windows' key message (WM_KEYDOWN); Alt with a key arrives as another one (WM_SYSKEYDOWN).
    private const int KeyDownMessage = 0x0100;

    // Bit 30 of the key message's LParam: the key was already down, so this is Windows' key repeat.
    private const long WasDownBit = 1L << 30;

    /// <summary>C and not P: P alone is BizHawk's "Quick Load" (plan tool/st-10, D1).</summary>
    public const Keys TouchScreenKey = Keys.C;

    private static readonly Dictionary<Keys, Shortcut> Bindings = new()
    {
        [Keys.T] = Shortcut.RepeatPage,
        [TouchScreenKey] = Shortcut.TouchScreen,
        [Keys.J] = Shortcut.PreviousPlace,
        [Keys.K] = Shortcut.SelectedPlace,
        [Keys.L] = Shortcut.NextPlace,
        [Keys.Shift | Keys.J] = Shortcut.PreviousCategory,
        [Keys.Shift | Keys.K] = Shortcut.CurrentCategory,
        [Keys.Shift | Keys.L] = Shortcut.NextCategory,
        [Keys.G] = Shortcut.Way,
        [Keys.Shift | Keys.G] = Shortcut.Walk,
        [Keys.H] = Shortcut.OpposingPokemon,
        [Keys.Shift | Keys.H] = Shortcut.PlayerPokemon,
        [Keys.Shift | Keys.E] = Shortcut.PlayerExperience,
        [Keys.N] = Shortcut.Money,
        [Keys.V] = Shortcut.Hint,
    };

    private readonly Action<Shortcut, bool> _press;

    /// <param name="press">Called with the shortcut and whether its key was already down.</param>
    public ShortcutKeys(Action<Shortcut, bool> press)
    {
        _press = press;
        Application.AddMessageFilter(this);
    }

    public bool PreFilterMessage(ref Message m)
    {
        if (m.Msg != KeyDownMessage
            || !Bindings.TryGetValue((Keys)(int)m.WParam | Control.ModifierKeys, out var shortcut)
            || !GameWindow.TakesKeys)
        {
            return false;
        }

        _press(shortcut, (m.LParam.ToInt64() & WasDownBit) != 0);
        return true;
    }

    public void Dispose() => Application.RemoveMessageFilter(this);
}
