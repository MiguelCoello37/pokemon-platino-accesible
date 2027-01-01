using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The overworld showing its start menu, as far as the tool can tell from its
/// memory: the overworld's structure the system points to, its running task, the
/// start menu, the menu inside it, its options and their texts. Addresses, offsets
/// and states are plain numbers here on purpose, as for the lists (plan core/st-17,
/// section 1).
/// </summary>
public sealed class StartMenuGame : IMenuGame
{
    /// <summary>Which option the trainer card is, in the start menu's own numbering.</summary>
    public const byte TrainerCard = 3;


    // Rowan's structure is read from the running screen's data too: as long as his, so that read doesn't fail.
    private const uint ScreenLength = 0x48;
    private const uint TaskLength = 0x1C;
    private const uint StartMenuLength = 0x38;
    private const uint MenuLength = 0x18;

    // StartMenu's states, as the trace of the player's game saw them (plan core/st-17, section 1).
    private const ushort StateOpening = 0;
    private const ushort StateChoosing = 1;
    private const ushort StateOptionChosen = 2;
    private const ushort StateBackFromScreen = 12;
    private const ushort StateClosing = 13;
    private const ushort StateFadingIn = 14;

    private const int ChosenFrames = 14;
    private const int FadingInFrames = 12;

    private const uint OptionsLength = 0x1000;

    private readonly FakeMemory _memory;
    private readonly FieldSystem _field;
    private readonly uint _taskAddress;
    private readonly uint _startMenuAddress;
    private readonly uint _menuAddress;
    private readonly uint _optionsAddress;
    private readonly uint _otherScreenAddress;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private IReadOnlyList<(string Text, byte Option)> _options = Array.Empty<(string, byte)>();
    private int _selected;
    private ushort _state;

    public StartMenuGame(FakeMemory memory, TextBoxGame game, GameFrames frames, FieldSystem field)
    {
        _memory = memory;
        _field = field;
        _taskAddress = memory.Allocate(TaskLength);
        _startMenuAddress = memory.Allocate(StartMenuLength);
        _menuAddress = memory.Allocate(MenuLength);
        _optionsAddress = memory.Allocate(OptionsLength);
        _otherScreenAddress = memory.Allocate(ScreenLength);
        _game = game;
        _frames = frames;
    }

    /// <summary>Whether the start menu is on screen, as far as the scenario has gone.</summary>
    public bool IsOnScreen { get; private set; }

    /// <summary>The text of the selected option.</summary>
    public string Selected => _options[_selected].Text;

    /// <summary>
    /// The start menu appears: a text box on screen closes first, or, with `keepPage`,
    /// its page stays on screen under the menu. One frame while the menu opens, whole, then it takes keys.
    /// </summary>
    public void Appear(IReadOnlyList<(string Text, byte Option)> options, int selected, bool keepPage)
    {
        if (keepPage)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }
        else if (_game.IsWriting)
        {
            _game.CloseTextBox();
        }

        _frames.ReleaseButtons();
        _options = options;
        _selected = selected;
        FakeOptions.Write(_memory, _optionsAddress, options.Select(option => option.Text).ToList());
        WriteMenu();
        WriteTask();
        WriteScreen(_field.Address, _taskAddress);
        RunningScreen.Show(_memory, _field.Address);
        Frame(StateOpening);
        Frame(StateChoosing);
        IsOnScreen = true;
    }

    /// <summary>A button goes down, and the selection is `selected` in the same frame, as the game does.</summary>
    public void Press(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        _frames.SetButtons(button, button, button);
        Frame(_state);
    }

    /// <summary>The menu closes: in the frame the button goes down the menu is still whole; then the overworld has no task.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        Frame(StateClosing);

        WriteScreen(_field.Address, task: 0);
        _frames.SetButtons(0, button, 0);
        _frames.Frame();
        _frames.Frame();
        IsOnScreen = false;
    }

    /// <summary>
    /// The player chooses the selected option and the game goes to its screen: the
    /// menu stays whole for some frames, then there is no screen's data, then another
    /// screen's structure whose would-be task leads to the old menu, back in its
    /// choosing state, without pointing back to that screen.
    /// </summary>
    public void ChooseAndGoToAnotherScreen()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Frame(StateOptionChosen);
        _frames.SetButtons(0, Pad.A, 0);
        for (var frame = 1; frame < ChosenFrames; frame++)
        {
            Frame(StateOptionChosen);
        }

        _frames.ReleaseButtons();
        RunningScreen.None(_memory);
        _frames.Frame();

        WriteScreen(_otherScreenAddress, _taskAddress);
        RunningScreen.Show(_memory, _otherScreenAddress);
        for (var frame = 0; frame < 3; frame++)
        {
            Frame(StateChoosing);
        }

        IsOnScreen = false;
    }

    /// <summary>
    /// Back from an option's screen to the overworld: the menu is whole and the
    /// screen's data is the overworld again; one frame in the state of the way back,
    /// some while the picture fades in, then it takes keys.
    /// </summary>
    public void ComeBack(int selected)
    {
        _selected = selected;
        RunningScreen.Show(_memory, _field.Address);
        Frame(StateBackFromScreen);
        for (var frame = 0; frame < FadingInFrames; frame++)
        {
            Frame(StateFadingIn);
        }

        Frame(StateChoosing);
        Frame(StateChoosing);
        IsOnScreen = true;
    }

    /// <summary>Scenarios that don't list the options mean the four every start menu of the suite has.</summary>
    public void Appear(string? selected, bool keepPage)
    {
        var texts = new[] { "Mapa", "Mochila", "Ajustes", "Volver" };
        var index = selected is null ? -1 : Array.IndexOf(texts, selected);
        if (index < 0)
        {
            throw new ArgumentException($"The start menu can't appear with {(selected is null ? "nothing" : $"\"{selected}\"")} selected");
        }

        Appear(texts.Select((text, i) => (text, (byte)i)).ToList(), index, keepPage);
    }

    public void Press(ushort button, string selected) => Press(button, IndexOf(selected));

    public int IndexOf(string option)
    {
        for (var i = 0; i < _options.Count; i++)
        {
            if (_options[i].Text == option)
            {
                return i;
            }
        }

        throw new ArgumentException($"\"{option}\" isn't one of the start menu's options");
    }

    private void Frame(ushort state)
    {
        _state = state;
        WriteStartMenu();
        _frames.Frame();
    }

    // The overworld's FieldSystem: its running task (a pointer) at 0x10. The rest isn't zero.
    private void WriteScreen(uint address, uint task)
    {
        _memory.Fill(address, ScreenLength);

        _memory.WriteUInt32(address + 0x10, task);
    }

    // FieldTask: its data (a pointer) at 0x0C, and the FieldSystem it runs in (a pointer) at 0x18.
    private void WriteTask()
    {
        _memory.Fill(_taskAddress, TaskLength);

        _memory.WriteUInt32(_taskAddress + 0x0C, _startMenuAddress);
        _memory.WriteUInt32(_taskAddress + 0x18, _field.Address);
    }

    // StartMenu: its window first, inside it; the menu (a pointer) at 0x20, the options (a pointer)
    // at 0x24, the selected option (2 bytes) at 0x28, the state (2 bytes) at 0x2A, and which option
    // each one is (a byte each) from 0x30. The rest isn't zero.
    private void WriteStartMenu()
    {
        _memory.Fill(_startMenuAddress, StartMenuLength);

        _memory.WriteUInt32(_startMenuAddress + 0x20, _menuAddress);
        _memory.WriteUInt32(_startMenuAddress + 0x24, _optionsAddress);
        _memory.WriteUInt16(_startMenuAddress + 0x28, (ushort)_selected);
        _memory.WriteUInt16(_startMenuAddress + 0x2A, _state);
        for (var i = 0; i < _options.Count; i++)
        {
            _memory.Write(_startMenuAddress + 0x30 + (uint)i, _options[i].Option);
        }
    }

    // Menu: the options (a pointer) at 0x00, the window (a pointer) at 0x04, how many options (a byte) at 0x0A.
    private void WriteMenu()
    {
        _memory.Fill(_menuAddress, MenuLength);

        _memory.WriteUInt32(_menuAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_menuAddress + 0x04, _startMenuAddress);
        _memory.Write(_menuAddress + 0x0A, (byte)_options.Count);
    }
}
