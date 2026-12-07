using System.Linq;
using System.Windows.Forms;
using BizHawk.Client.EmuHawk;

namespace AccessiblePlatinum.Tool;

/// <summary>BizHawk's main window: the game's window, the one the player plays in.</summary>
internal static class GameWindow
{
    /// <summary>BizHawk's main window, found by its type's name: the tool references no other way to it.</summary>
    private const string MainFormTypeName = "MainForm";

    /// <summary>True when the game's window is the active one and its menu isn't in use.</summary>
    public static bool TakesKeys
    {
        get
        {
            var game = Find();
            return game is not null && Form.ActiveForm == game && game is not FormBase { MenuIsOpen: true };
        }
    }

    /// <summary>The game's window; null when there is none.</summary>
    public static Form? Find() =>
        Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.GetType().Name == MainFormTypeName);
}
