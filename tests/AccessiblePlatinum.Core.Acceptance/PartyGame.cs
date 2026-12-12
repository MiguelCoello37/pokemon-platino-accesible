using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The team screen as the game keeps it, as far as the tool can tell from its memory:
/// the `FieldSystem`, its process manager and the child that runs the screen, the screen's
/// own arguments and its application, with six members and the cursor. Plain numbers, as in
/// every fake (docs/implementation/party-screen.md).
/// </summary>
public sealed class PartyGame : IMenuGame
{
    /// <summary>The button that leaves the screen, as <see cref="Selected"/> calls it.</summary>
    public const string LeaveButton = "<the button that leaves>";

    private const uint FieldSystemPointerAddress = 0x021C09DC;

    private const uint ProcessManagerLength = 0x08;
    private const uint ManagerLength = 0x20;
    private const uint ArgumentsLength = 0x44;
    private const uint ApplicationLength = 0xB30;

    private const int Slots = 6;
    private const byte LeaveCursor = 7;

    // The screen's states, as traced.
    private const uint FadingIn = 0;
    private const uint Choosing = 1;
    private const uint FadingOut = 32;

    // The status icon, as the screen numbers it.
    private const ushort Poisoned = 4;
    private const ushort Fainted = 6;
    private const ushort NoStatus = 7;

    private const int TextsFile = 379;
    private const int PartyMenuBank = 453;
    private const int LeaveEntry = 1;

    private readonly FakeMemory _memory;
    private readonly FieldSystem _field;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly uint _processManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _argumentsAddress;
    private readonly uint _applicationAddress;
    private readonly List<Member> _members = new();
    private byte _cursor;

    public PartyGame(FakeMemory memory, FakeRom rom, GameFrames frames, FieldSystem field)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _field = field;
        _processManagerAddress = memory.Allocate(ProcessManagerLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _argumentsAddress = memory.Allocate(ArgumentsLength);
        _applicationAddress = memory.Allocate(ApplicationLength);
    }

    public bool IsOnScreen { get; private set; }

    public string Selected => _cursor == LeaveCursor ? LeaveButton : _members[_cursor].Name;

    public void Add(string name, int level, string gender, int hp, int maximumHp) =>
        _members.Add(new Member(name, level, GenderNumber(gender), hp, maximumHp));

    public Member this[int slot] => _members[slot];

    public void Poison(int slot) => _members[slot].Status = Poisoned;

    public void Faint(int slot)
    {
        _members[slot].Status = Fainted;
        _members[slot].Hp = 0;
    }

    public void SetLeaveWord(string word) => _rom.AddText(TextsFile, PartyMenuBank, LeaveEntry, word);

    /// <summary>The screen opens: a frame while the picture fades in, and then the player can choose.</summary>
    public void Appear(int cursor)
    {
        _cursor = (byte)cursor;
        _frames.ReleaseButtons();
        IsOnScreen = true;
        Frame(FadingIn);
        Frame(Choosing);
    }

    public void Appear(string? selected, bool keepPage) =>
        Appear(CursorOf(MenuAppearance.RequireOption(selected, keepPage, "team screen")));

    public void Press(ushort button, int cursor)
    {
        _frames.ReleaseButtons();
        _cursor = (byte)cursor;
        _frames.SetButtons(button, button, button);
        Frame(Choosing);
    }

    public void Press(ushort button, string selected) => Press(button, CursorOf(selected));

    /// <summary>The screen fades out and the child that ran it is gone.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        Frame(FadingOut);
        _frames.ReleaseButtons();
        IsOnScreen = false;
        _memory.WriteUInt32(_processManagerAddress + 0x04, 0);
        _frames.Frame();
    }

    public int LeaveButtonCursor => LeaveCursor;

    private int CursorOf(string option) => option == LeaveButton
        ? LeaveCursor
        : _members.FindIndex(member => member.Name == option) is var index and >= 0
            ? index
            : throw new ArgumentException($"\"{option}\" isn't in the team");

    private static int GenderNumber(string gender) => gender switch
    {
        "male" => 0,
        "female" => 1,
        "none" => 2,
        _ => throw new ArgumentException($"There is no gender \"{gender}\""),
    };

    private void Frame(uint state)
    {
        Write(state);
        _frames.Frame();
    }

    private void Write(uint state)
    {
        _memory.WriteUInt32(FieldSystemPointerAddress, _field.Address);
        _memory.WriteUInt32(_field.Address + 0x00, _processManagerAddress);
        _memory.Fill(_processManagerAddress, ProcessManagerLength);
        _memory.WriteUInt32(_processManagerAddress + 0x04, _managerAddress);
        _memory.Fill(_managerAddress, ManagerLength);
        _memory.WriteUInt32(_managerAddress + 0x10, 2);
        _memory.WriteUInt32(_managerAddress + 0x14, state);
        _memory.WriteUInt32(_managerAddress + 0x18, _argumentsAddress);
        _memory.WriteUInt32(_managerAddress + 0x1C, _applicationAddress);
        RunningScreen.Show(_memory, _applicationAddress);

        _memory.Fill(_argumentsAddress, ArgumentsLength);
        _memory.WriteUInt32(_argumentsAddress + 0x1C, _field.Address);
        _memory.Write(_argumentsAddress + 0x20, Mode);

        _memory.Fill(_applicationAddress, ApplicationLength);
        _memory.WriteUInt32(_applicationAddress + 0x5A4, _argumentsAddress);
        for (var slot = 0; slot < Slots; slot++)
        {
            WriteMember(_applicationAddress + 0x704 + (0x2C * (uint)slot), slot < _members.Count ? _members[slot] : null);
        }

        _memory.Write(_applicationAddress + 0xB29, _cursor);
        Tamper?.Invoke(_memory);
    }

    /// <summary>Which of the screen's uses it is open for; 0 is from the start menu.</summary>
    public byte Mode { get; set; }

    /// <summary>Changes the game's memory after each frame is written, for a test of what the scenarios don't show.</summary>
    public Action<FakeMemory>? Tamper { get; set; }

    /// <summary>Where the game keeps the application, for the tests that tamper with it.</summary>
    internal uint ApplicationAddress => _applicationAddress;

    internal uint ManagerAddress => _managerAddress;

    // PartyMenuMember: name (a pointer), species, HP, maximum, level, held item, icon and gender bits, egg, present.
    private void WriteMember(uint address, Member? member)
    {
        if (member is null)
        {
            _memory.Write(address + 0x29, 0);
            return;
        }

        member.NameAddress ??= FakeOptions.WriteText(_memory, member.Name);
        _memory.WriteUInt32(address, member.NameAddress.Value);
        _memory.WriteUInt16(address + 0x06, (ushort)member.Hp);
        _memory.WriteUInt16(address + 0x08, (ushort)member.MaximumHp);
        _memory.WriteUInt16(address + 0x0A, (ushort)member.Level);
        _memory.WriteUInt16(address + 0x0C, (ushort)member.HeldItem);
        _memory.WriteUInt16(address + 0x0E, (ushort)(member.Status | (member.HidesGender ? 1 << 12 : 0) | (member.Gender << 13)));
        _memory.Write(address + 0x10, (byte)(member.IsEgg ? 1 : 0));
        _memory.Write(address + 0x29, 1);
    }

    public sealed class Member
    {
        public Member(string name, int level, int gender, int hp, int maximumHp)
        {
            Name = name;
            Level = level;
            Gender = gender;
            Hp = hp;
            MaximumHp = maximumHp;
        }

        public string Name { get; set; }

        public int Level { get; }

        public int Gender { get; set; }

        public bool HidesGender { get; set; }

        public int Hp { get; set; }

        public int MaximumHp { get; }

        public ushort Status { get; set; } = NoStatus;

        public int HeldItem { get; set; }

        public bool IsEgg { get; set; }

        internal uint? NameAddress { get; set; }
    }
}
