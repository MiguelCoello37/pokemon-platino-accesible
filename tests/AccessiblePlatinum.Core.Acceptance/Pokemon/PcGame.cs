using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The PC's box screen as the game keeps it, as far as the tool can tell from its memory: the `FieldSystem`, its process
/// manager and the child that runs the PC, its session, its application with the cursor and the preview of the Pokémon
/// under it, and the team's party. The running screen's data stays 0, as the trace found it. Plain numbers, as in every
/// fake (docs/implementation/pc-boxes.md). The team is the one of <see cref="TeamGame"/>.
/// </summary>
public sealed class PcGame
{
    private const uint FieldSystemPointerAddress = 0x021C09DC;

    private const uint ProcessManagerLength = 0x08;
    private const uint ManagerLength = 0x20;
    private const uint SessionLength = 0x10;
    private const uint ApplicationLength = 0x230;
    private const uint PartyLength = 0x10;
    private const uint BoxesLength = 0x10;

    private const byte CursorInTeamWindow = 1;
    private const byte CursorInBox = 0;

    /// <summary>The position of the cursor on the button that leaves the window.</summary>
    public const int ButtonPosition = 6;

    private const int ItemNamesBank = 392;
    private const int TextsFile = 379;

    // The BoxGraphics (the manager's pointer at +0x114) holds the menu graphics at +0x65F4 (docs/implementation/pc-boxes.md).
    private const uint GraphicsLength = 0x6700;
    private const uint MenuGraphicsOffset = 0x65F4;

    // The labels of the menus are entries of the text bank 18, entry 24 plus the item.
    private const int MenuLabelsBank = 18;
    private const int FirstLabelEntry = 24;
    private const int MarkItemBase = 0x38;
    private const int ConfirmItem = 0x2C;
    private const int LeaveItem = 0x2D;
    private const int YesItem = 54;
    private const int NoItem = 55;

    /// <summary>The kinds of menu the game keeps.</summary>
    public const byte PokemonMenu = 1;
    public const byte MarksMenu = 4;
    public const byte YesNoMenu = 0;

    // The Pokémon's menu in deposit mode: store, summary, mark, release and cancel.
    private static readonly (int Item, string Label)[] PokemonItems =
    {
        (39, "Depositar"), (37, "Datos"), (41, "Marcar"), (42, "Liberar"), (43, "Salir"),
    };

    private static readonly string[] MarkNames = { "Círculo", "Triángulo", "Cuadrado", "Corazón", "Estrella", "Rombo" };

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly FieldSystem _field;
    private readonly TeamGame _team;
    private readonly uint _processManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _sessionAddress;
    private readonly uint _applicationAddress;
    private readonly uint _partyAddress;
    private readonly uint _boxesAddress;
    private readonly uint _graphicsAddress;
    private readonly Dictionary<int, uint> _nicknames = new();
    private readonly Dictionary<string, uint> _texts = new();
    private (int Item, string Label)[] _items = Array.Empty<(int, string)>();
    private byte _kind;
    private int _selected;
    private byte _marks;
    private bool _menuOpen;
    private bool _messageOpen;
    private uint _messageId;
    private string _message = "";
    private int _position;
    private int _previewSlot;
    private byte _section = CursorInTeamWindow;
    private byte _mode;

    public PcGame(FakeMemory memory, FakeRom rom, GameFrames frames, FieldSystem field, TeamGame team)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _field = field;
        _team = team;
        _processManagerAddress = memory.Allocate(ProcessManagerLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _sessionAddress = memory.Allocate(SessionLength);
        _applicationAddress = memory.Allocate(ApplicationLength);
        _partyAddress = memory.Allocate(PartyLength);
        _boxesAddress = memory.Allocate(BoxesLength);
        _graphicsAddress = memory.Allocate(GraphicsLength);
    }

    /// <summary>Where the game keeps the PC's process manager and application, for the tests that open the Bag over it.</summary>
    internal uint ProcessManagerAddress => _processManagerAddress;

    /// <summary>The PC's mode that moves Pokémon between boxes, where the window slides in and out.</summary>
    public const byte MovePokemonMode = 2;

    /// <summary>Which of the PC's modes it is open in; 0 is deposit.</summary>
    public byte Mode
    {
        get => _mode;
        set => _mode = value;
    }

    /// <summary>The Pokémon holds the item, whose name the game's texts have.</summary>
    public void GiveItem(int slot, int number, string name)
    {
        _team[slot].HeldItem = number;
        _rom.AddText(TextsFile, ItemNamesBank, number, name);
    }

    /// <summary>The window is on screen, with the cursor on `position` (the button is <see cref="ButtonPosition"/>).</summary>
    public void Appear(int position)
    {
        _frames.ReleaseButtons();
        _position = position;
        _section = CursorInTeamWindow;
        _previewSlot = SlotOf(position);
        Settle();
    }

    /// <summary>A button goes down and the cursor is on `position` in the same frame.</summary>
    public void Press(ushort button, int position)
    {
        _frames.ReleaseButtons();
        _position = position;
        _frames.SetButtons(button, button, button);
        var old = _previewSlot;
        for (var frame = 0; frame < PreviewLag; frame++)
        {
            _previewSlot = old;
            Frame();
        }

        _previewSlot = SlotOf(position);
        Settle();
    }

    /// <summary>The mark of the Pokémon is set before the menu of the marks opens.</summary>
    public void SetMark(string name) => _marks |= (byte)(1 << MarkIndex(name));

    /// <summary>The menu of the Pokémon on `position` opens under its statement, with the option selected.</summary>
    public void OpenMenu(int position, string message, string selected)
    {
        Appear(position);
        _kind = PokemonMenu;
        _items = PokemonItems;
        Show(selected, message, 0);
    }

    /// <summary>The menu of the marks opens on the Pokémon on `position` under the game's message.</summary>
    public void OpenMarks(int position, string message, string selected)
    {
        Appear(position);
        _kind = MarksMenu;
        var items = new (int, string)[8];
        for (var mark = 0; mark < MarkNames.Length; mark++)
        {
            items[mark] = (MarkItemBase + mark, MarkNames[mark]);
        }

        items[6] = (ConfirmItem, "Vale");
        items[7] = (LeaveItem, "Salir");
        _items = items;
        Show(selected, message, 1);
    }

    /// <summary>The menu of the Pokémon becomes the Yes/No under the game's question.</summary>
    public void AskYesNo(string question, string selected)
    {
        _kind = YesNoMenu;
        _items = new[] { (YesItem, "Sí"), (NoItem, "No") };
        Show(selected, question, 2);
    }

    /// <summary>A button goes down and the selected option of the open menu is another one.</summary>
    public void PressInMenu(ushort button, string selected)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        _selected = IndexOf(selected);
        Settle();
        _frames.ReleaseButtons();
    }

    /// <summary>A is pressed on a mark: its bit flips and the menu stays.</summary>
    public void ToggleMark(string name)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        _marks ^= (byte)(1 << MarkIndex(name));
        Settle();
        _frames.ReleaseButtons();
    }

    /// <summary>The menu is gone and the game writes a message of its box.</summary>
    public void WriteMessage(uint id, string message)
    {
        _menuOpen = false;
        _messageOpen = true;
        _messageId = id;
        _message = message;
        Settle();
    }

    /// <summary>The menu is gone; the window is back with the cursor on `position`.</summary>
    public void CloseMenu(int position)
    {
        _menuOpen = false;
        _messageOpen = false;
        _position = position;
        _previewSlot = SlotOf(position);
        Settle();
    }

    /// <summary>The Pokémon on the cursor is left in a box: the team is one shorter and the cursor stays where it was.</summary>
    public void Leave()
    {
        _team.Remove(_position);
        _nicknames.Clear();
        _menuOpen = false;
        _messageOpen = false;
        _previewSlot = SlotOf(_position);
        Settle();
    }

    /// <summary>The window slides out and the cursor is back in the box.</summary>
    public void Close()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.B, Pad.B, Pad.B);
        _section = CursorInBox;
        Frame();
        _frames.ReleaseButtons();
    }

    /// <summary>Changes the game's memory after each frame is written, for a test of what the scenarios don't show.</summary>
    public Action<FakeMemory>? Tamper { get; set; }

    /// <summary>Where the cursor is: a Pokémon, the empty place after the team, or the button.</summary>
    public int Position => _position;

    internal uint FormattedStringAddress => _graphicsAddress + MenuGraphicsOffset + 0x34;

    internal uint ApplicationAddress => _applicationAddress;

    internal uint ManagerAddress => _managerAddress;

    internal uint PartyAddress => _partyAddress;

    /// <summary>How many frames the preview keeps the Pokémon of before after the cursor moves (the game fills it in steps).</summary>
    public int PreviewLag { get; set; }

    private int SlotOf(int position) => Math.Min(position, _team.Count - 1);

    private static int MarkIndex(string name) => Array.IndexOf(MarkNames, name);

    private int IndexOf(string label) => Array.FindIndex(_items, item => item.Label == label);

    private void Show(string selected, string message, uint messageId)
    {
        foreach (var (item, label) in _items)
        {
            if (item < MarkItemBase || item >= MarkItemBase + MarkNames.Length)
            {
                _rom.AddText(TextsFile, MenuLabelsBank, FirstLabelEntry + item, label);
            }
        }

        _selected = IndexOf(selected);
        _menuOpen = true;
        _messageOpen = true;
        _messageId = messageId;
        _message = message;
        Settle();
    }

    // The game has the preview filled a frame after the cursor moves; two frames show it settled.
    private void Settle()
    {
        Frame();
        Frame();
    }

    private void Frame()
    {
        Write();
        _frames.Frame();
    }

    private void Write()
    {
        _memory.WriteUInt32(FieldSystemPointerAddress, _field.Address);
        _memory.WriteUInt32(_field.Address + 0x00, _processManagerAddress);
        _memory.Fill(_processManagerAddress, ProcessManagerLength);
        _memory.WriteUInt32(_processManagerAddress + 0x04, _managerAddress);

        // ApplicationManager: execState, procState, arguments, data. The running screen's data (gSystem + 0x04) isn't set.
        _memory.Fill(_managerAddress, ManagerLength);
        _memory.WriteUInt32(_managerAddress + 0x10, 2);
        _memory.WriteUInt32(_managerAddress + 0x18, _sessionAddress);
        _memory.WriteUInt32(_managerAddress + 0x1C, _applicationAddress);

        // PokemonStorageSession: the save data (a pointer) and the mode.
        _memory.Fill(_sessionAddress, SessionLength);
        _memory.WriteUInt32(_sessionAddress + 0x00, _boxesAddress);
        _memory.WriteUInt32(_sessionAddress + 0x04, _mode);

        // Party: its room and how many Pokémon it holds.
        _memory.Fill(_partyAddress, PartyLength);
        _memory.WriteUInt32(_partyAddress + 0x00, 6);
        _memory.WriteUInt32(_partyAddress + 0x04, (uint)_team.Count);

        // BoxApplicationManager: the BoxApplication first, then the session, the boxes and the party again.
        _memory.Fill(_applicationAddress, ApplicationLength);
        _memory.WriteUInt32(_applicationAddress + 0x00, _boxesAddress);
        _memory.WriteUInt32(_applicationAddress + 0x04, _partyAddress);
        _memory.Write(_applicationAddress + 0x0C, _section);
        _memory.Write(_applicationAddress + 0x10, (byte)_position);
        _memory.Write(_applicationAddress + 0x12, (byte)(_position == ButtonPosition ? 0 : 1));
        _memory.Write(_applicationAddress + 0x48, _mode);
        WriteMenu();
        _memory.WriteUInt32(_applicationAddress + 0x118, _sessionAddress);
        _memory.WriteUInt32(_applicationAddress + 0x120, _boxesAddress);
        _memory.WriteUInt32(_applicationAddress + 0x124, _partyAddress);
        WritePreview(_previewSlot);
        Tamper?.Invoke(_memory);
    }

    // The menu in the application (+0x74 items, +0x94 selected, +0x95 count, +0x96 marks, +0x97 kind, +0x10C message) and the
    // flags and message of the menu graphics.
    private void WriteMenu()
    {
        _memory.WriteUInt32(_applicationAddress + 0x114, _graphicsAddress);
        for (var at = 0; at < _items.Length; at++)
        {
            _memory.WriteUInt32(_applicationAddress + 0x74 + (uint)(4 * at), (uint)_items[at].Item);
        }

        _memory.Write(_applicationAddress + 0x94, (byte)Math.Max(_selected, 0));
        _memory.Write(_applicationAddress + 0x95, (byte)_items.Length);
        _memory.Write(_applicationAddress + 0x96, _marks);
        _memory.Write(_applicationAddress + 0x97, _kind);
        _memory.WriteUInt32(_applicationAddress + 0x10C, _messageId);

        _memory.Fill(_graphicsAddress, GraphicsLength);
        var graphics = _graphicsAddress + MenuGraphicsOffset;
        _memory.WriteUInt16(graphics + 0x1C, (ushort)(_messageOpen ? 1 : 0));
        _memory.WriteUInt16(graphics + 0x1E, (ushort)(_menuOpen ? 1 : 0));
        if (!_texts.TryGetValue(_message, out var text))
        {
            _texts[_message] = text = FakeStrings.Write(_memory, _message);
        }

        _memory.WriteUInt32(graphics + 0x34, text);
    }

    // PCMonPreview at +0x4C: species, held item, level (a byte), gender, egg and the nickname (a pointer to a String).
    private void WritePreview(int slot)
    {
        var member = _team[slot];
        var preview = _applicationAddress + 0x4C;
        if (!_nicknames.TryGetValue(slot, out var nickname) || _nicknames[slot] == 0)
        {
            _nicknames[slot] = nickname = FakeStrings.Write(_memory, member.Name);
        }

        _memory.WriteUInt16(preview + 0x04, 1);
        _memory.WriteUInt16(preview + 0x06, (ushort)member.HeldItem);
        _memory.Write(preview + 0x0A, (byte)member.Level);
        _memory.Write(preview + 0x0E, (byte)member.Gender);
        _memory.Write(preview + 0x0F, (byte)(member.IsEgg ? 1 : 0));
        _memory.WriteUInt32(preview + 0x14, nickname);
    }
}
