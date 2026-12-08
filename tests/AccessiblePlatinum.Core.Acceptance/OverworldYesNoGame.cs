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
    // gSystem (0x021BF87C) + 0x04: the data of the running screen.
    private const uint ScreenDataAddress = 0x021BF880;

    // Where this fake puts its structures, inside main RAM and away from the other fakes'.
    private const uint OverworldAddress = 0x02150000;
    private const uint TaskAddress = 0x02151000;
    private const uint ScriptManagerAddress = 0x02152000;
    private const uint MenuAddress = 0x02153000;
    private const uint WindowAddress = 0x02154000;
    private const uint OptionsAddress = 0x02155000;
    private const uint BgConfigAddress = 0x02156000;
    private const uint FirstOptionTextAddress = 0x02160000;

    // Rowan's structure and the start menu are read from the same data: as long as theirs, so those reads don't fail.
    private const uint ScreenLength = 0x48;
    private const uint TaskLength = 0x1C;
    private const uint ScriptManagerLength = 0x40;
    private const uint MenuLength = 0x18;
    private const uint WindowLength = 0x10;
    private const byte Filler = 0xA5;

    private const uint ScriptManagerMagic = 0x3643F;

    private readonly FakeMemory _memory;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private IReadOnlyList<string> _options = Array.Empty<string>();
    private int _selected;
    private bool _answered;

    public OverworldYesNoGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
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
        FakeOptions.Write(_memory, OptionsAddress, FirstOptionTextAddress, options);
        WriteScreen(TaskAddress);
        WriteTask();
        WriteScriptManager();
        WriteMenu();
        WriteWindow(open: true);
        _memory.WriteUInt32(ScreenDataAddress, OverworldAddress);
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

    public int IndexOf(string option)
    {
        var index = _options.ToList().IndexOf(option);
        return index >= 0 ? index : throw new ArgumentException($"\"{option}\" isn't one of the Yes/No's options");
    }

    // FieldSystem: bgConfig (a pointer) at 0x08, the running task (a pointer) at 0x10. The rest isn't zero.
    private void WriteScreen(uint task)
    {
        Fill(OverworldAddress, ScreenLength);
        _memory.WriteUInt32(OverworldAddress + 0x08, BgConfigAddress);
        _memory.WriteUInt32(OverworldAddress + 0x10, task);
    }

    // FieldTask: its data (a pointer) at 0x0C, here the ScriptManager, and the FieldSystem it runs in (a pointer) at 0x18.
    private void WriteTask()
    {
        Fill(TaskAddress, TaskLength);
        _memory.WriteUInt32(TaskAddress + 0x0C, ScriptManagerAddress);
        _memory.WriteUInt32(TaskAddress + 0x18, OverworldAddress);
    }

    // ScriptManager: magic (4 bytes) at 0x00, ctrlUI (a pointer to the Menu) at 0x24.
    private void WriteScriptManager()
    {
        Fill(ScriptManagerAddress, ScriptManagerLength);
        _memory.WriteUInt32(ScriptManagerAddress + 0x00, ScriptManagerMagic);
        _memory.WriteUInt32(ScriptManagerAddress + 0x24, MenuAddress);
    }

    // Menu: the options (a pointer) at 0x00, the window (a pointer) at 0x04, how many (a byte) at 0x0A, cursorPos (a byte) at 0x15.
    private void WriteMenu()
    {
        Fill(MenuAddress, MenuLength);
        _memory.WriteUInt32(MenuAddress + 0x00, OptionsAddress);
        _memory.WriteUInt32(MenuAddress + 0x04, WindowAddress);
        _memory.Write(MenuAddress + 0x0A, (byte)_options.Count);
        _memory.Write(MenuAddress + 0x15, (byte)_selected);
    }

    // Before the next question, the freed Menu is reused while saving: its pointers become numbers outside main RAM.
    private void WriteReusedMenu()
    {
        WriteMenu();
        _memory.WriteUInt32(MenuAddress + 0x00, 0x0000_1234);
        _memory.WriteUInt32(MenuAddress + 0x04, 0x0000_5678);
    }

    // Window: bgConfig (a pointer) at 0x00, the FieldSystem's while open, 0 once emptied.
    private void WriteWindow(bool open)
    {
        Fill(WindowAddress, WindowLength);
        _memory.WriteUInt32(WindowAddress + 0x00, open ? BgConfigAddress : 0);
    }

    private void Fill(uint address, uint length)
    {
        for (uint offset = 0; offset < length; offset++)
        {
            _memory.Write(address + offset, Filler);
        }
    }
}
