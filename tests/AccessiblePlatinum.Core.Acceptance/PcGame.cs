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
    private readonly Dictionary<int, uint> _nicknames = new();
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
    }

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

    internal uint ApplicationAddress => _applicationAddress;

    internal uint ManagerAddress => _managerAddress;

    internal uint PartyAddress => _partyAddress;

    /// <summary>How many frames the preview keeps the Pokémon of before after the cursor moves (the game fills it in steps).</summary>
    public int PreviewLag { get; set; }

    private int SlotOf(int position) => Math.Min(position, _team.Count - 1);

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
        _memory.WriteUInt32(_applicationAddress + 0x118, _sessionAddress);
        _memory.WriteUInt32(_applicationAddress + 0x120, _boxesAddress);
        _memory.WriteUInt32(_applicationAddress + 0x124, _partyAddress);
        WritePreview(_previewSlot);
        Tamper?.Invoke(_memory);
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
