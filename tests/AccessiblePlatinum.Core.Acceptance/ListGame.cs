using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game showing one of Rowan's lists, as far as the tool can tell from its
/// memory: the screen's structure the system points to, the list, its options and
/// their texts. Addresses and offsets are plain numbers here on purpose, as for the
/// text boxes (plan core/st-09, section 1). It makes no frames of its own: the text
/// boxes' game does, with the buttons.
/// </summary>
public sealed class ListGame
{
    public const ushort ButtonA = 0x01;
    public const ushort ButtonB = 0x02;
    public const ushort ButtonUp = 0x40;
    public const ushort ButtonDown = 0x80;

    // gSystem (0x021BF87C) + 0x04: the data of the running screen.
    private const uint ScreenDataAddress = 0x021BF880;

    // Where this fake puts its structures, inside main RAM and away from the text boxes'.
    private const uint RowanScreenAddress = 0x02110000;
    private const uint OtherScreenAddress = 0x02111000;
    private const uint ListAddress = 0x02112000;
    private const uint OptionsAddress = 0x02113000;
    private const uint FirstOptionTextAddress = 0x02120000;
    private const uint OptionTextSpacing = 0x1000;

    private const uint ScreenLength = 0x48;
    private const uint ListLength = 0x30;
    private const byte Filler = 0xA5;

    private const ushort Integrity1 = 0xD2EC;
    private const ushort Integrity2 = 0xB6F8;
    private const ushort Terminator = 0xFFFF;

    // While held, the game repeats a button 16 frames after it went down, then every 8 (plan core/st-09, section 1).
    private const int FirstRepeat = 16;
    private const int NextRepeats = 8;
    private const int HeldFrames = 40;

    private readonly FakeMemory _memory;
    private readonly ToolSession _tool;
    private readonly TextBoxGame _game;
    private IReadOnlyList<string> _options = new List<string>();
    private int _selected;

    public ListGame(FakeMemory memory, ToolSession tool, TextBoxGame game)
    {
        _memory = memory;
        _tool = tool;
        _game = game;
    }

    /// <summary>The text of the selected option.</summary>
    public string Selected => _options[_selected];

    /// <summary>
    /// The list appears under the question: the question's text printer ends with
    /// its page left on screen, then the list is complete. The tool's window shows
    /// what the session says after it.
    /// </summary>
    public void Appear(IReadOnlyList<string> options, int selected)
    {
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        _options = options;
        _selected = selected;
        WriteOptions();
        WriteList();
        WriteScreen(RowanScreenAddress, listOpen: true);
        WriteUInt32(ScreenDataAddress, RowanScreenAddress);
        _game.Frame();
        _tool.WindowText = _tool.Game!.WindowText;
    }

    /// <summary>
    /// A button goes down, and the selection is `selected` in the same frame, as
    /// the game does. A frame with every button up goes first, if one was down.
    /// </summary>
    public void Press(ushort button, int selected)
    {
        ReleaseButtons();
        _selected = selected;
        WriteList();
        _game.SetButtons(button, button, button);
        _game.Frame();
    }

    /// <summary>The button stays held: it went down only in the frame before, and the game repeats it now and then.</summary>
    public void KeepHolding(ushort button)
    {
        for (var frame = 1; frame <= HeldFrames; frame++)
        {
            var repeated = frame >= FirstRepeat && (frame - FirstRepeat) % NextRepeats == 0;
            _game.SetButtons(0, button, repeated ? button : (ushort)0);
            _game.Frame();
        }
    }

    /// <summary>Down is held, with no new press, and the game moves the selection by itself.</summary>
    public void MoveWhileHeld(ushort button, int selected)
    {
        _selected = selected;
        WriteList();
        _game.SetButtons(0, button, button);
        _game.Frame();
    }

    /// <summary>The player chooses with a button: the list is freed in the same frame.</summary>
    public void Choose(ushort button)
    {
        ReleaseButtons();
        WriteScreen(RowanScreenAddress, listOpen: false);
        _game.SetButtons(button, button, button);
        _game.Frame();
    }

    /// <summary>
    /// The game runs another screen, whose structure also has a 1 where Rowan's
    /// says a list is open, and points to the old list, still in memory.
    /// </summary>
    public void GoToAScreenWithNoList()
    {
        ReleaseButtons();
        WriteScreen(OtherScreenAddress, listOpen: true);
        WriteUInt32(ScreenDataAddress, OtherScreenAddress);
        for (var frame = 0; frame < 3; frame++)
        {
            _game.Frame();
        }
    }

    /// <summary>Frames pass with nothing changed and nothing pressed.</summary>
    public void TimePasses()
    {
        ReleaseButtons();
        for (var frame = 0; frame < HeldFrames; frame++)
        {
            _game.Frame();
        }
    }

    private void ReleaseButtons()
    {
        if (_game.AnyButtonDown)
        {
            _game.SetButtons(0, 0, 0);
            _game.Frame();
        }
    }

    // Rowan's structure: choiceBoxState (4 bytes) at 0x2C, the list's window inside it at 0x30,
    // the list (a pointer) at 0x40 and the options (a pointer) at 0x44. The rest isn't zero.
    private void WriteScreen(uint address, bool listOpen)
    {
        for (uint offset = 0; offset < ScreenLength; offset++)
        {
            _memory.Write(address + offset, Filler);
        }

        WriteUInt32(address + 0x2C, listOpen ? 1u : 0u);
        WriteUInt32(address + 0x40, ListAddress);
        WriteUInt32(address + 0x44, OptionsAddress);
    }

    // ListMenu: the options (a pointer) at 0x00, the window (a pointer) at 0x0C, the count (2 bytes)
    // at 0x10, listPos and cursorPos (2 bytes each) at 0x2C and 0x2E. The rest isn't zero.
    private void WriteList()
    {
        for (uint offset = 0; offset < ListLength; offset++)
        {
            _memory.Write(ListAddress + offset, Filler);
        }

        WriteUInt32(ListAddress + 0x00, OptionsAddress);
        WriteUInt32(ListAddress + 0x0C, RowanScreenAddress + 0x30);
        WriteUInt16(ListAddress + 0x10, (ushort)_options.Count);
        WriteUInt16(ListAddress + 0x2C, 0);
        WriteUInt16(ListAddress + 0x2E, (ushort)_selected);
    }

    // StringList: 8 bytes per option, its String (a pointer) and then its value.
    // String: the room, the length, the integrity value, the characters and a terminator.
    private void WriteOptions()
    {
        for (var i = 0; i < _options.Count; i++)
        {
            var text = FirstOptionTextAddress + (OptionTextSpacing * (uint)i);
            WriteUInt32(OptionsAddress + (8 * (uint)i), text);
            WriteUInt32(OptionsAddress + (8 * (uint)i) + 4, (uint)(i + 1));

            var characters = TextBoxGame.Page(_options[i]);
            WriteUInt16(text + 0, 64);
            WriteUInt16(text + 2, (ushort)characters.Count);
            WriteUInt16(text + 4, Integrity1);
            WriteUInt16(text + 6, Integrity2);
            for (var c = 0; c < characters.Count; c++)
            {
                WriteUInt16(text + 8 + (2 * (uint)c), characters[c]);
            }

            WriteUInt16(text + 8 + (2 * (uint)characters.Count), Terminator);
        }
    }

    private void WriteUInt16(uint address, ushort value)
    {
        _memory.Write(address, (byte)(value & 0xFF));
        _memory.Write(address + 1, (byte)(value >> 8));
    }

    private void WriteUInt32(uint address, uint value)
    {
        WriteUInt16(address, (ushort)(value & 0xFFFF));
        WriteUInt16(address + 2, (ushort)(value >> 16));
    }
}
