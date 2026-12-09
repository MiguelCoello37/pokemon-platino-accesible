using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The overworld asking a Yes/No, as far as the tool can tell from its memory: the
/// overworld's structure the system points to, its running task, the script's
/// manager, the `Menu` it points to, its window and its options. Addresses, offsets
/// and the magic number are plain numbers here on purpose, as for the start menu
/// (plan core/st-18, section 1).
/// </summary>
public sealed class OverworldYesNoGame : IMenuGame
{

    // Rowan's structure and the start menu are read from the same data: as long as theirs, so those reads don't fail.
    private const uint ScreenLength = 0x48;
    private const uint TaskLength = 0x1C;
    private const uint ScriptManagerLength = 0x40;
    private const uint MenuLength = 0x18;
    private const uint WindowLength = 0x10;

    private const uint ScriptManagerMagic = 0x3643F;

    private const uint OptionsLength = 0x1000;
    private const uint BgConfigLength = 0x1000;

    private readonly FakeMemory _memory;
    private readonly uint _overworldAddress;
    private readonly uint _taskAddress;
    private readonly uint _scriptManagerAddress;
    private readonly uint _menuAddress;
    private readonly uint _windowAddress;
    private readonly uint _optionsAddress;
    private readonly uint _bgConfigAddress;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private IReadOnlyList<string> _options = Array.Empty<string>();
    private int _selected;
    private bool _answered;

    public OverworldYesNoGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _overworldAddress = memory.Allocate(ScreenLength);
        _taskAddress = memory.Allocate(TaskLength);
        _scriptManagerAddress = memory.Allocate(ScriptManagerLength);
        _menuAddress = memory.Allocate(MenuLength);
        _windowAddress = memory.Allocate(WindowLength);
        _optionsAddress = memory.Allocate(OptionsLength);
        _bgConfigAddress = memory.Allocate(BgConfigLength);
        _game = game;
        _frames = frames;
    }

    public bool IsOnScreen { get; private set; }

    public string Selected => _options[_selected];

    /// <summary>
    /// The Yes/No appears under the question, whose page stays on screen; each
    /// Yes/No of a script is written at the same addresses, as the trace found.
    /// </summary>
    public void Appear(IReadOnlyList<string> options, int selected)
    {
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        _frames.ReleaseButtons();
        if (_answered)
        {
            WriteReusedMenu();
            _frames.Frame();
        }

        _options = options;
        _selected = selected;
        FakeOptions.Write(_memory, _optionsAddress, options);
        WriteScreen(_taskAddress);
        WriteTask();
        WriteScriptManager();
        WriteMenu();
        WriteWindow(open: true);
        RunningScreen.Show(_memory, _overworldAddress);
        _frames.Frame();
        IsOnScreen = true;
    }

    public void Press(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        WriteMenu();
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    /// <summary>
    /// The player answers: in the frame the button goes down the window is empty,
    /// with the script's manager and the `Menu` whole. With no more text the task
    /// goes 2 frames later; with `page`, the page starts 2 frames later and the task stays.
    /// </summary>
    public void Answer(ushort button, IReadOnlyList<ushort>? page)
    {
        _frames.ReleaseButtons();
        WriteWindow(open: false);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        IsOnScreen = false;
        _answered = true;

        _frames.SetButtons(0, button, 0);
        _frames.Frame();
        if (page is null)
        {
            WriteScreen(task: 0);
            _frames.Frame();
        }
        else
        {
            _game.StartPage(page, written: 1);
        }
    }

    public void Appear(string? selected, bool keepPage)
    {
        if (keepPage || selected is null)
        {
            throw new ArgumentException("The Yes/No appears under the question, with an option selected");
        }

        Appear(_options, IndexOf(selected));
    }

    public void Press(ushort button, string selected) => Press(button, IndexOf(selected));

    public void Close(ushort button) => Answer(button, page: null);

    public int IndexOf(string option)
    {
        var index = _options.ToList().IndexOf(option);
        return index >= 0 ? index : throw new ArgumentException($"\"{option}\" isn't one of the Yes/No's options");
    }

    // FieldSystem: bgConfig (a pointer) at 0x08, the running task (a pointer) at 0x10. The rest isn't zero.
    private void WriteScreen(uint task)
    {
        _memory.Fill(_overworldAddress, ScreenLength);
        _memory.WriteUInt32(_overworldAddress + 0x08, _bgConfigAddress);
        _memory.WriteUInt32(_overworldAddress + 0x10, task);
    }

    // FieldTask: its data (a pointer) at 0x0C, here the ScriptManager, and the FieldSystem it runs in (a pointer) at 0x18.
    private void WriteTask()
    {
        _memory.Fill(_taskAddress, TaskLength);
        _memory.WriteUInt32(_taskAddress + 0x0C, _scriptManagerAddress);
        _memory.WriteUInt32(_taskAddress + 0x18, _overworldAddress);
    }

    // ScriptManager: magic (4 bytes) at 0x00, ctrlUI (a pointer to the Menu) at 0x24.
    private void WriteScriptManager()
    {
        _memory.Fill(_scriptManagerAddress, ScriptManagerLength);
        _memory.WriteUInt32(_scriptManagerAddress + 0x00, ScriptManagerMagic);
        _memory.WriteUInt32(_scriptManagerAddress + 0x24, _menuAddress);
    }

    // Menu: the options (a pointer) at 0x00, the window (a pointer) at 0x04, how many (a byte) at 0x0A, cursorPos (a byte) at 0x15.
    private void WriteMenu()
    {
        _memory.Fill(_menuAddress, MenuLength);
        _memory.WriteUInt32(_menuAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_menuAddress + 0x04, _windowAddress);
        _memory.Write(_menuAddress + 0x0A, (byte)_options.Count);
        _memory.Write(_menuAddress + 0x15, (byte)_selected);
    }

    // Before the next question, the freed Menu is reused while saving: its pointers become numbers outside main RAM.
    private void WriteReusedMenu()
    {
        WriteMenu();
        _memory.WriteUInt32(_menuAddress + 0x00, 0x0000_1234);
        _memory.WriteUInt32(_menuAddress + 0x04, 0x0000_5678);
    }

    // Window: bgConfig (a pointer) at 0x00, the FieldSystem's while open, 0 once emptied.
    private void WriteWindow(bool open)
    {
        _memory.Fill(_windowAddress, WindowLength);
        _memory.WriteUInt32(_windowAddress + 0x00, open ? _bgConfigAddress : 0);
    }

    private void Fill(uint address, uint length)
    {
        _memory.Fill(address, length);
    }
}
