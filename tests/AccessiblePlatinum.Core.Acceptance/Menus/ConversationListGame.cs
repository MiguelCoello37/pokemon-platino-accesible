using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A conversation in the overworld offering an option list, as far as the tool can tell from its
/// memory: the overworld's structure the system points to, its running task, the script's manager,
/// the `FieldMenuManager` it keeps, and the `Menu` or the `ListMenu` that manager shows in its window.
/// Addresses, offsets and the magic number are plain numbers here on purpose, as for the
/// Yes/No (plan core/st-42, section 1).
/// </summary>
public sealed class ConversationListGame : IMenuGame
{
    private const uint ScreenLength = 0x48;
    private const uint TaskLength = 0x1C;
    private const uint ScriptManagerLength = 0x40;
    private const uint ManagerLength = 0x1C4;
    private const uint MenuLength = 0x18;
    private const uint ListMenuLength = 0x30;
    private const uint WindowOffsetInManager = 0x08;
    private const uint WindowLength = 0x10;
    private const uint OptionsLength = 0x1000;
    private const uint BgConfigLength = 0x1000;

    private const uint ScriptManagerMagic = 0x3643F;

    private readonly FakeMemory _memory;
    private readonly uint _overworldAddress;
    private readonly uint _taskAddress;
    private readonly uint _scriptManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _menuAddress;
    private readonly uint _listMenuAddress;
    private readonly uint _optionsAddress;
    private readonly uint _bgConfigAddress;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private const uint HeadingValue = 0xFFFFFFFD;
    private const int MostShown = 8;

    private List<string> _options = new();
    private IReadOnlyList<string> _headings = new List<string>();
    private int _columns = 1;
    private int _shown;
    private int _selected;
    private int _listPos;

    public ConversationListGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _overworldAddress = memory.Allocate(ScreenLength);
        _taskAddress = memory.Allocate(TaskLength);
        _scriptManagerAddress = memory.Allocate(ScriptManagerLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _menuAddress = memory.Allocate(MenuLength);
        _listMenuAddress = memory.Allocate(ListMenuLength);
        _optionsAddress = memory.Allocate(OptionsLength);
        _bgConfigAddress = memory.Allocate(BgConfigLength);
        _game = game;
        _frames = frames;
    }

    public bool IsOnScreen { get; private set; }

    public string Selected => _options[_selected];

    private bool IsLong => _shown > 0;

    /// <summary>
    /// The option list appears under the question, whose page stays on screen. The scenario names the
    /// options as they read, row by row; the game numbers them by column (plan core/st-42, section 1).
    /// </summary>
    public void AppearInColumns(IReadOnlyList<string> optionsByRows, int columns, string selected)
    {
        var rows = (optionsByRows.Count + columns - 1) / columns;
        _options = Enumerable.Range(0, optionsByRows.Count)
            .Select(i => optionsByRows[(i % rows * columns) + (i / rows)])
            .ToList();
        _columns = columns;
        _shown = 0;
        _listPos = 0;
        _selected = IndexOf(selected);
        Show();
    }

    /// <summary>
    /// A long option list in one column, `count` options of which the screen shows `shown`, with the
    /// option named `selected` the `position`th (from 1). The other options are named by their position.
    /// </summary>
    public void AppearLong(int count, int shown, string selected, int position)
    {
        _options = Enumerable.Range(1, count).Select(i => $"Fruta {(char)('a' + i - 1)}").ToList();
        _options[position - 1] = selected;
        _columns = 1;
        _shown = shown;
        _selected = position - 1;
        _listPos = Math.Max(0, _selected - (shown - 1));
        Show();
    }

    /// <summary>A long option list in one column whose `headings` are among its options but can't be selected, as the coliseum's.</summary>
    public void AppearWithHeadings(IReadOnlyList<string> headings, IReadOnlyList<string> options, string selected)
    {
        _options = options.ToList();
        _headings = headings;
        _columns = 1;
        _shown = MostShown;
        _listPos = 0;
        _selected = IndexOf(selected);
        Show();
    }

    public void Appear(string? selected, bool keepPage) =>
        throw new ArgumentException("A conversation's option list says how it is laid out when it appears");

    public void Press(ushort button, string selected) => Press(button, IndexOf(selected));

    /// <summary>The list scrolls: the option at `position` (from 1) gets the name the scenario gives it.</summary>
    public void Scroll(ushort button, string selected, int position)
    {
        _options[position - 1] = selected;
        WriteOptions();
        Press(button, position - 1);
    }

    public void Close(ushort button) => Answer(button, page: null);

    /// <summary>
    /// The player answers: in the frame the button goes down the window is empty, with the manager
    /// still whole. With no more text the task goes 2 frames later; with `page`, the page starts 2 frames later.
    /// </summary>
    public void Answer(ushort button, IReadOnlyList<ushort>? page)
    {
        _frames.ReleaseButtons();
        WriteManager(open: false);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        IsOnScreen = false;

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

    private void Show()
    {
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        _frames.ReleaseButtons();
        WriteOptions();
        WriteScreen(_taskAddress);
        WriteTask();
        WriteScriptManager();
        WriteManager(open: true);
        RunningScreen.Show(_memory, _overworldAddress);
        _frames.Frame();
        IsOnScreen = true;
    }

    private void Press(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        if (IsLong)
        {
            // The list scrolls only when the cursor is already on the last option the screen shows.
            _listPos = Math.Clamp(_listPos, _selected - (_shown - 1), _selected);
        }

        WriteManager(open: true);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    // Each option's value is its position from 1, but a heading's is the game's number for one (pret/pokeplatinum: LIST_HEADER).
    private void WriteOptions()
    {
        FakeOptions.Write(_memory, _optionsAddress, _options);
        for (var i = 0; i < _options.Count; i++)
        {
            if (_headings.Contains(_options[i]))
            {
                _memory.WriteUInt32(_optionsAddress + (8 * (uint)i) + 4, HeadingValue);
            }
        }
    }

    private int IndexOf(string option)
    {
        var index = _options.IndexOf(option);
        return index >= 0 ? index : throw new ArgumentException($"\"{option}\" isn't one of the option list's options");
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

    // ScriptManager: magic (4 bytes) at 0x00, ctrlUI (a pointer) at 0x24, empty here, fieldMenuMan (a pointer) at 0x10.
    private void WriteScriptManager()
    {
        _memory.Fill(_scriptManagerAddress, ScriptManagerLength);
        _memory.WriteUInt32(_scriptManagerAddress + 0x00, ScriptManagerMagic);
        _memory.WriteUInt32(_scriptManagerAddress + 0x10, _managerAddress);
    }

    // FieldMenuManager: its FieldSystem (a pointer) at 0x00, its window at 0x08 (whose bgConfig, a pointer, is the
    // FieldSystem's while open and 0 once emptied), optionsCount (a byte) at 0x9B, menu (a pointer) at 0xB8 and listMenu (a pointer) at 0x1BC.
    private void WriteManager(bool open)
    {
        _memory.Fill(_managerAddress, ManagerLength);
        _memory.WriteUInt32(_managerAddress + 0x00, _overworldAddress);
        _memory.Fill(_managerAddress + WindowOffsetInManager, WindowLength);
        _memory.WriteUInt32(_managerAddress + WindowOffsetInManager, open ? _bgConfigAddress : 0);
        _memory.Write(_managerAddress + 0x9B, (byte)_options.Count);
        if (IsLong)
        {
            WriteListMenu();
            _memory.WriteUInt32(_managerAddress + 0x1BC, _listMenuAddress);
        }
        else
        {
            WriteMenu();
            _memory.WriteUInt32(_managerAddress + 0xB8, _menuAddress);
        }
    }

    // Menu: the options (a pointer) at 0x00, the window (a pointer) at 0x04, xSize (a byte) at 0x09, how many rows
    // (a byte) at 0x0A, cursorPos (a byte) at 0x15, counted by column.
    private void WriteMenu()
    {
        _memory.Fill(_menuAddress, MenuLength);
        _memory.WriteUInt32(_menuAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_menuAddress + 0x04, _managerAddress + WindowOffsetInManager);
        _memory.Write(_menuAddress + 0x09, (byte)_columns);
        _memory.Write(_menuAddress + 0x0A, (byte)(_options.Count / _columns));
        _memory.Write(_menuAddress + 0x15, (byte)_selected);
    }

    // ListMenu: the options (a pointer) at 0x00, the window (a pointer) at 0x0C, how many (2 bytes) at 0x10,
    // listPos (2 bytes) at 0x2C and cursorPos (2 bytes) at 0x2E, whose sum is the selected option (plan core/st-09, section 1).
    private void WriteListMenu()
    {
        _memory.Fill(_listMenuAddress, ListMenuLength);
        _memory.WriteUInt32(_listMenuAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_listMenuAddress + 0x0C, _managerAddress + WindowOffsetInManager);
        _memory.WriteUInt16(_listMenuAddress + 0x10, (ushort)_options.Count);
        _memory.WriteUInt16(_listMenuAddress + 0x2C, (ushort)_listPos);
        _memory.WriteUInt16(_listMenuAddress + 0x2E, (ushort)(_selected - _listPos));
    }
}
