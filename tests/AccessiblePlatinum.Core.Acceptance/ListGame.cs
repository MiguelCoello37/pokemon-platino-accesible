using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game showing one of Rowan's lists, as far as the tool can tell from its
/// memory: the screen's structure the system points to, the list, its options and
/// their texts. Addresses and offsets are plain numbers here on purpose, as for the
/// text boxes (plan core/st-09, section 1).
/// </summary>
public sealed class ListGame : IMenuGame
{

    private const uint ScreenLength = 0x48;
    private const uint ListLength = 0x30;

    // While held, the game repeats a button 16 frames after it went down, then every 8 (plan core/st-09, section 1).
    private const int FirstRepeat = 16;
    private const int NextRepeats = 8;
    private const int HeldFrames = 40;

    private const uint OptionsLength = 0x1000;

    private readonly FakeMemory _memory;
    private readonly uint _rowanScreenAddress;
    private readonly uint _otherScreenAddress;
    private readonly uint _listAddress;
    private readonly uint _optionsAddress;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private IReadOnlyList<string> _options = new List<string>();
    private int _selected;

    public ListGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _rowanScreenAddress = memory.Allocate(ScreenLength);
        _otherScreenAddress = memory.Allocate(ScreenLength);
        _listAddress = memory.Allocate(ListLength);
        _optionsAddress = memory.Allocate(OptionsLength);
        _game = game;
        _frames = frames;
    }

    /// <summary>Whether the list is on screen, as far as the scenario has gone.</summary>
    public bool IsOnScreen { get; private set; }

    /// <summary>The text of the selected option.</summary>
    public string Selected => _options[_selected];

    public void Appear(string? selected, bool keepPage)
    {
        if (keepPage || selected is null)
        {
            throw new ArgumentException("A list appears over no page and with an option selected");
        }

        Appear(_options, IndexOf(selected));
    }

    public void Press(ushort button, string selected) => Press(button, IndexOf(selected));

    public void Close(ushort button) => Choose(button);

    public int IndexOf(string option)
    {
        var index = _options.ToList().IndexOf(option);
        return index >= 0 ? index : throw new ArgumentException($"\"{option}\" isn't one of the list's options");
    }

    /// <summary>
    /// The list appears under the question: the question's text printer ends with
    /// its page left on screen, then the list is complete.
    /// </summary>
    public void Appear(IReadOnlyList<string> options, int selected)
    {
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        _options = options;
        _selected = selected;
        FakeOptions.Write(_memory, _optionsAddress, options);
        WriteList();
        WriteScreen(_rowanScreenAddress, listOpen: true);
        RunningScreen.Show(_memory, _rowanScreenAddress);
        _frames.Frame();
        IsOnScreen = true;
    }

    /// <summary>
    /// A button goes down, and the selection is `selected` in the same frame, as
    /// the game does. A frame with every button up goes first, if one was down.
    /// </summary>
    public void Press(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        WriteList();
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    /// <summary>The button goes down, with no list on screen, and stays held.</summary>
    public void HoldDown(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        KeepHolding(button);
    }

    /// <summary>The button stays held: it went down only in the frame before, and the game repeats it now and then.</summary>
    public void KeepHolding(ushort button)
    {
        for (var frame = 1; frame <= HeldFrames; frame++)
        {
            var repeated = frame >= FirstRepeat && (frame - FirstRepeat) % NextRepeats == 0;
            _frames.SetButtons(0, button, repeated ? button : (ushort)0);
            _frames.Frame();
        }
    }

    /// <summary>Down is held, with no new press, and the game moves the selection by itself.</summary>
    public void MoveWhileHeld(ushort button, int selected)
    {
        _selected = selected;
        WriteList();
        _frames.SetButtons(0, button, button);
        _frames.Frame();
    }

    /// <summary>The player chooses with a button: the list is freed in the same frame.</summary>
    public void Choose(ushort button)
    {
        _frames.ReleaseButtons();
        WriteScreen(_rowanScreenAddress, listOpen: false);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        IsOnScreen = false;
    }

    /// <summary>
    /// The game runs another screen, whose structure also has a 1 where Rowan's
    /// says a list is open, and points to the old list, still in memory.
    /// </summary>
    public void GoToAScreenWithNoList()
    {
        _frames.ReleaseButtons();
        WriteScreen(_otherScreenAddress, listOpen: true);
        RunningScreen.Show(_memory, _otherScreenAddress);
        for (var frame = 0; frame < 3; frame++)
        {
            _frames.Frame();
        }

        IsOnScreen = false;
    }

    /// <summary>Frames pass with nothing changed and nothing pressed.</summary>
    public void TimePasses()
    {
        _frames.ReleaseButtons();
        for (var frame = 0; frame < HeldFrames; frame++)
        {
            _frames.Frame();
        }
    }

    // Rowan's structure: choiceBoxState (4 bytes) at 0x2C, the list's window inside it at 0x30,
    // the list (a pointer) at 0x40 and the options (a pointer) at 0x44. The rest isn't zero.
    private void WriteScreen(uint address, bool listOpen)
    {
        _memory.Fill(address, ScreenLength);

        _memory.WriteUInt32(address + 0x2C, listOpen ? 1u : 0u);
        _memory.WriteUInt32(address + 0x40, _listAddress);
        _memory.WriteUInt32(address + 0x44, _optionsAddress);
    }

    // ListMenu: the options (a pointer) at 0x00, the window (a pointer) at 0x0C, the count (2 bytes)
    // at 0x10, listPos and cursorPos (2 bytes each) at 0x2C and 0x2E. The rest isn't zero.
    private void WriteList()
    {
        _memory.Fill(_listAddress, ListLength);

        _memory.WriteUInt32(_listAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_listAddress + 0x0C, _rowanScreenAddress + 0x30);
        _memory.WriteUInt16(_listAddress + 0x10, (ushort)_options.Count);
        _memory.WriteUInt16(_listAddress + 0x2C, 0);
        _memory.WriteUInt16(_listAddress + 0x2E, (ushort)_selected);
    }
}
