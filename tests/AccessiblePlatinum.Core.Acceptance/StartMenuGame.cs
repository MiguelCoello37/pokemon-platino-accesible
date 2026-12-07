using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The overworld showing its start menu, as far as the tool can tell from its
/// memory: the overworld's structure the system points to, its running task, the
/// start menu, the menu inside it, its options and their texts. Addresses, offsets
/// and states are plain numbers here on purpose, as for the lists (plan core/st-17,
/// section 1).
/// </summary>
public sealed class StartMenuGame
{
    public const ushort ButtonX = 0x400;

    /// <summary>Which option the trainer card is, in the start menu's own numbering.</summary>
    public const byte TrainerCard = 3;

    // gSystem (0x021BF87C) + 0x04: the data of the running screen.
    private const uint ScreenDataAddress = 0x021BF880;

    // Where this fake puts its structures, inside main RAM and away from the text boxes' and the lists'.
    private const uint OverworldAddress = 0x02130000;
    private const uint TaskAddress = 0x02131000;
    private const uint StartMenuAddress = 0x02132000;
    private const uint MenuAddress = 0x02133000;
    private const uint OptionsAddress = 0x02134000;
    private const uint OtherScreenAddress = 0x02135000;
    private const uint FirstOptionTextAddress = 0x02140000;
    private const uint OptionTextSpacing = 0x1000;

    // Rowan's structure is read from the running screen's data too: as long as his, so that read doesn't fail.
    private const uint ScreenLength = 0x48;
    private const uint TaskLength = 0x1C;
    private const uint StartMenuLength = 0x38;
    private const uint MenuLength = 0x0C;
    private const byte Filler = 0xA5;

    private const ushort Integrity1 = 0xD2EC;
    private const ushort Integrity2 = 0xB6F8;
    private const ushort Terminator = 0xFFFF;

    // StartMenu's states, as the trace of the user's game saw them (plan core/st-17, section 1).
    private const ushort StateOpening = 0;
    private const ushort StateChoosing = 1;
    private const ushort StateOptionChosen = 2;
    private const ushort StateBackFromScreen = 12;
    private const ushort StateClosing = 13;
    private const ushort StateFadingIn = 14;

    private const int ChosenFrames = 14;
    private const int FadingInFrames = 12;

    private readonly FakeMemory _memory;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private IReadOnlyList<(string Text, byte Option)> _options = Array.Empty<(string, byte)>();
    private int _selected;
    private ushort _state;

    public StartMenuGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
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
        WriteOptions();
        WriteMenu();
        WriteTask();
        WriteScreen(OverworldAddress);
        _memory.WriteUInt32(ScreenDataAddress, OverworldAddress);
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

        _memory.WriteUInt32(OverworldAddress + 0x10, 0);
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
        _frames.SetButtons(ListGame.ButtonA, ListGame.ButtonA, ListGame.ButtonA);
        Frame(StateOptionChosen);
        _frames.SetButtons(0, ListGame.ButtonA, 0);
        for (var frame = 1; frame < ChosenFrames; frame++)
        {
            Frame(StateOptionChosen);
        }

        _frames.ReleaseButtons();
        _memory.WriteUInt32(ScreenDataAddress, 0);
        _frames.Frame();

        WriteScreen(OtherScreenAddress);
        _memory.WriteUInt32(ScreenDataAddress, OtherScreenAddress);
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
        _memory.WriteUInt32(ScreenDataAddress, OverworldAddress);
        Frame(StateBackFromScreen);
        for (var frame = 0; frame < FadingInFrames; frame++)
        {
            Frame(StateFadingIn);
        }

        Frame(StateChoosing);
        Frame(StateChoosing);
        IsOnScreen = true;
    }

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
    private void WriteScreen(uint address)
    {
        for (uint offset = 0; offset < ScreenLength; offset++)
        {
            _memory.Write(address + offset, Filler);
        }

        _memory.WriteUInt32(address + 0x10, TaskAddress);
    }

    // FieldTask: its data (a pointer) at 0x0C, and the FieldSystem it runs in (a pointer) at 0x18.
    private void WriteTask()
    {
        for (uint offset = 0; offset < TaskLength; offset++)
        {
            _memory.Write(TaskAddress + offset, Filler);
        }

        _memory.WriteUInt32(TaskAddress + 0x0C, StartMenuAddress);
        _memory.WriteUInt32(TaskAddress + 0x18, OverworldAddress);
    }

    // StartMenu: its window first, inside it; the menu (a pointer) at 0x20, the options (a pointer)
    // at 0x24, the selected option (2 bytes) at 0x28, the state (2 bytes) at 0x2A, and which option
    // each one is (a byte each) from 0x30. The rest isn't zero.
    private void WriteStartMenu()
    {
        for (uint offset = 0; offset < StartMenuLength; offset++)
        {
            _memory.Write(StartMenuAddress + offset, Filler);
        }

        _memory.WriteUInt32(StartMenuAddress + 0x20, MenuAddress);
        _memory.WriteUInt32(StartMenuAddress + 0x24, OptionsAddress);
        _memory.WriteUInt16(StartMenuAddress + 0x28, (ushort)_selected);
        _memory.WriteUInt16(StartMenuAddress + 0x2A, _state);
        for (var i = 0; i < _options.Count; i++)
        {
            _memory.Write(StartMenuAddress + 0x30 + (uint)i, _options[i].Option);
        }
    }

    // Menu: the options (a pointer) at 0x00, the window (a pointer) at 0x04, how many options (a byte) at 0x0A.
    private void WriteMenu()
    {
        for (uint offset = 0; offset < MenuLength; offset++)
        {
            _memory.Write(MenuAddress + offset, Filler);
        }

        _memory.WriteUInt32(MenuAddress + 0x00, OptionsAddress);
        _memory.WriteUInt32(MenuAddress + 0x04, StartMenuAddress);
        _memory.Write(MenuAddress + 0x0A, (byte)_options.Count);
    }

    // StringList: 8 bytes per option, its String (a pointer) and then its value.
    // String: the room, the length, the integrity value, the characters and a terminator.
    private void WriteOptions()
    {
        for (var i = 0; i < _options.Count; i++)
        {
            var text = FirstOptionTextAddress + (OptionTextSpacing * (uint)i);
            _memory.WriteUInt32(OptionsAddress + (8 * (uint)i), text);
            _memory.WriteUInt32(OptionsAddress + (8 * (uint)i) + 4, (uint)(i + 1));

            var characters = TextBoxGame.Page(_options[i].Text);
            _memory.WriteUInt16(text + 0, 64);
            _memory.WriteUInt16(text + 2, (ushort)characters.Count);
            _memory.WriteUInt16(text + 4, Integrity1);
            _memory.WriteUInt16(text + 6, Integrity2);
            for (var c = 0; c < characters.Count; c++)
            {
                _memory.WriteUInt16(text + 8 + (2 * (uint)c), characters[c]);
            }

            _memory.WriteUInt16(text + 8 + (2 * (uint)characters.Count), Terminator);
        }
    }
}
