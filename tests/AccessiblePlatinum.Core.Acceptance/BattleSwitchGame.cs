using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The battle's switch screen as the game keeps it: a task of the main task manager whose argument is the battle's
/// `BattleParty`, over a battle whose touch screen is gone. Its six members come from the player's team, written as
/// the game's `BattlePartyPokemon` with their encrypted Pokémon. Plain numbers, as in every fake
/// (docs/implementation/battle-switch-screen.md).
/// </summary>
public sealed class BattleSwitchGame
{
    /// <summary>Where the cursor is on the list's button to go back; on the menu it is <see cref="MenuGoBack"/>.</summary>
    public const int ListGoBack = 6;
    public const int MenuGoBack = 3;

    private const int Members = 6;
    private const uint MemberLength = 0x50;
    private const byte ChoosingMode = 0;

    private const byte SetUpState = 0;
    private const byte ListState = 1;
    private const byte MenuState = 2;
    private const byte ClearingState = 16;
    private const byte PrintingState = 17;
    private const byte WaitingState = 18;
    private const byte ChangingState = 22;
    private const byte FirstClosingState = 25;
    private const byte LastClosingState = 26;
    private const byte ListScreen = 0;
    private const byte MenuScreen = 1;

    private const int TextsFile = 379;
    private const int PartyBank = 3;
    private const int QuestionEntry = 6;
    private const int ChangeEntry = 15;
    private const int DataEntry = 18;
    private const int MovesEntry = 19;
    private const int BattleTextsBank = 368;

    private const ushort Terminator = 0xFFFF;
    private const int NoPartner = 0xFF;

    // Not 0: a species read as no Pokémon would hide the member.
    private const ushort FirstSpecies = 390;

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly BattleSubscreenGame _subscreen;
    private readonly BattleSystem _battle;
    private readonly TextBoxGame _textBox;
    private readonly GameFrames _frames;
    private readonly TeamGame _team;
    private readonly uint _manager;
    private readonly uint[] _tasks;
    private readonly uint _party;
    private readonly uint _context;
    private readonly uint _cursor;
    private string[] _buttons = ["Cambiar", "Datos", "Movimientos", "Volver"];
    private string _question = "Elige un Pokémon.";
    private int[]? _places;
    private int _fighting;
    private int _partner = NoPartner;

    public BattleSwitchGame(FakeMemory memory, FakeRom rom, BattleSubscreenGame subscreen, BattleSystem battle, TextBoxGame textBox, GameFrames frames, TeamGame team)
    {
        _memory = memory;
        _rom = rom;
        _subscreen = subscreen;
        _battle = battle;
        _textBox = textBox;
        _frames = frames;
        _team = team;
        _manager = memory.Allocate(0x40);
        _tasks = BattlePartyTasks.Allocate(memory);

        _party = memory.Allocate(0x2090);
        _context = memory.Allocate(0x40);
        _cursor = memory.Allocate(0x10);
    }

    public bool IsOnScreen { get; private set; }

    /// <summary>The position the cursor is on; null while it is hidden.</summary>
    public int? Cursor { get; private set; }

    /// <summary>Whether the chosen Pokémon's menu is shown, rather than the list.</summary>
    public bool OnMenu { get; private set; }

    public void SetButtons(string change, string data, string moves, string goBack) => _buttons = [change, data, moves, goBack];

    public void SetFighting(int slot) => _fighting = slot;

    /// <summary>The party slot of each place of the list, which isn't the place's own number when the player has moved Pokémon.</summary>
    public void SetPlaces(params int[] slots) => _places = slots;

    /// <summary>In a double battle with a partner, the partner's Pokémon fights too.</summary>
    public void SetPartner(int slot) => _partner = slot;

    /// <summary>The game prints the question at once, with no text printer, and the list appears with the cursor on a position or hidden.</summary>
    public void Appear(int? position, string? question = null)
    {
        _question = question ?? _question;
        _subscreen.Start(keepPage: false);
        _memory.WriteUInt32(_battle.Address + 0x19C, 0);
        WriteWords();
        WriteStructures();
        LinkTasks(withScreen: true);
        IsOnScreen = true;
        Step(SetUpState, ListState);
        ShowList(position);
    }

    /// <summary>A press that moves the cursor to `position`, in the same frame, or leaves it where it was.</summary>
    public void Press(ushort button, int position)
    {
        Button(button);
        WriteCursor(position);
        _frames.Frame();
    }

    /// <summary>A on a Pokémon: the game changes to its menu over a few frames, the cursor on a button.</summary>
    public void OpenMenu(int slot, int button)
    {
        if (!IsOnScreen)
        {
            Appear(slot);
        }

        if (Cursor != slot)
        {
            Press(Pad.Right, slot);
        }

        _memory.Write(_context + 0x11, (byte)slot);
        Button(Pad.A);
        Step(ChangingState, MenuState);
        Step(ChangingState, MenuState);
        OnMenu = true;
        _memory.Write(_party + 0x207A, MenuScreen);
        WriteCursor(button);
        Step(MenuState, MenuState);
        _frames.ReleaseButtons();
    }

    /// <summary>A on the button that changes the Pokémon, which the game refuses: its message is printed in the touch screen's own box.</summary>
    public void Say(string message)
    {
        Button(Pad.A);
        Step(MenuState, MenuState);
        _frames.ReleaseButtons();
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        Step(PrintingState, MenuState);
        _textBox.FinishWriting();
        _textBox.EndPrinterKeepingTheBox();
        Step(WaitingState, MenuState);
    }

    /// <summary>A on the message: the box clears and the menu is back, the cursor where it was.</summary>
    public void CloseMessage(int position)
    {
        Button(Pad.A);
        _textBox.CloseTextBox();
        Step(ClearingState, MenuState);
        WriteCursor(position);
        Step(MenuState, MenuState);
        _frames.ReleaseButtons();
    }

    /// <summary>B on the menu: the game changes back to the list.</summary>
    public void GoBackToTheList(int slot)
    {
        Button(Pad.B);
        Step(ChangingState, ListState);
        Step(ChangingState, ListState);
        ShowList(slot);
        _frames.ReleaseButtons();
    }

    public void Close()
    {
        Button(Pad.B);
        Step(ChangingState, FirstClosingState);
        Step(FirstClosingState, FirstClosingState);
        Step(LastClosingState, FirstClosingState);
        LinkTasks(withScreen: false);
        IsOnScreen = false;
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    public int ButtonPosition(string button) =>
        Array.IndexOf(_buttons, button) is var position and >= 0 ? position : throw new ArgumentException($"The switch menu has no button \"{button}\"");

    // For the unit tests: what the screen's task may hold instead, written as it is for the next frame.

    public void WriteMode(byte mode) => _memory.Write(_context + 0x35, mode);

    /// <summary>The Pokémon's data can't be read: their pointers point nowhere.</summary>
    public void WriteNoNames()
    {
        for (var slot = 0; slot < _team.Count; slot++)
        {
            _memory.WriteUInt32(_party + 0x04 + ((uint)slot * MemberLength), 0);
        }
    }

    public void WriteAnotherBattle() => _memory.WriteUInt32(_context + 0x08, _battle.Address + 4);

    public void WriteState(byte state, byte next, byte screen)
    {
        _memory.Write(_party + 0x2078, state);
        _memory.Write(_party + 0x2079, next);
        _memory.Write(_party + 0x207A, screen);
        _frames.Frame();
    }

    private void Button(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
    }

    private void ShowList(int? position)
    {
        OnMenu = false;
        _memory.Write(_party + 0x207A, ListScreen);
        WriteCursor(position);
        Step(ListState, ListState);
    }

    private void Step(byte state, byte next)
    {
        _memory.Write(_party + 0x2078, state);
        _memory.Write(_party + 0x2079, next);
        _frames.Frame();
    }

    private void WriteCursor(int? position)
    {
        Cursor = position;
        _memory.Write(_cursor + 0x08, (byte)(position is null ? 0 : 1));
        _memory.Write(_cursor + 0x09, (byte)(position ?? 0));
    }

    private void WriteStructures()
    {
        BattlePartyTasks.WriteManager(_memory, _manager);

        _memory.WriteUInt32(_party, _context);
        _memory.WriteUInt32(_party + 0x2088, _cursor);
        _memory.WriteUInt32(_context + 0x08, _battle.Address);
        _memory.Write(_context + 0x11, 0);
        _memory.Write(_context + 0x14, (byte)_fighting);
        _memory.Write(_context + 0x15, (byte)_partner);
        _memory.Write(_context + 0x35, ChoosingMode);
        for (var slot = 0; slot < Members; slot++)
        {
            _memory.Write(_context + 0x2C + (uint)slot, (byte)(_places?[slot] ?? slot));
            WriteMember(slot);
        }
    }

    // A member: its Pokémon (a pointer), species, HP, maximum, level and the byte of gender, status icon and egg.
    private void WriteMember(int slot)
    {
        var address = _party + 0x04 + ((uint)slot * MemberLength);
        if (slot >= _team.Count)
        {
            _memory.WriteUInt16(address + 0x04, 0);
            return;
        }

        var member = _team[slot];
        var pokemon = EncryptedPokemon.Write(personality: 0, BlocksOf(member));
        var pokemonAddress = _memory.Allocate((uint)pokemon.Length);
        for (var at = 0; at < pokemon.Length; at++)
        {
            _memory.Write(pokemonAddress + (uint)at, pokemon[at]);
        }

        _memory.WriteUInt32(address + 0x00, pokemonAddress);
        _memory.WriteUInt16(address + 0x04, (ushort)(FirstSpecies + slot));
        _memory.WriteUInt16(address + 0x10, (ushort)member.Hp);
        _memory.WriteUInt16(address + 0x12, (ushort)member.MaximumHp);
        _memory.Write(address + 0x16, (byte)(member.Level | (member.HidesGender ? 0x80 : 0)));
        _memory.Write(address + 0x17, (byte)(member.Gender | (member.Status << 3) | (member.IsEgg ? 0x80 : 0)));
    }

    // The nickname is the first thing of block C.
    private static byte[] BlocksOf(TeamGame.Member member)
    {
        var blocks = new byte[4 * EncryptedPokemon.BlockLength];
        var name = TextBoxGame.Page(member.Name);
        for (var character = 0; character < name.Count; character++)
        {
            BitConverter.GetBytes(name[character]).CopyTo(blocks, (2 * EncryptedPokemon.BlockLength) + (2 * character));
        }

        BitConverter.GetBytes(Terminator).CopyTo(blocks, (2 * EncryptedPokemon.BlockLength) + (2 * name.Count));
        return blocks;
    }

    private void LinkTasks(bool withScreen) =>
        BattlePartyTasks.Link(_memory, _manager, _tasks, _battle.ContextAddress, _party, withScreen);

    private void WriteWords()
    {
        _rom.AddText(TextsFile, PartyBank, QuestionEntry, _question);
        _rom.AddText(TextsFile, PartyBank, ChangeEntry, _buttons[0]);
        _rom.AddText(TextsFile, PartyBank, DataEntry, _buttons[1]);
        _rom.AddText(TextsFile, PartyBank, MovesEntry, _buttons[2]);
        _rom.AddText(TextsFile, BattleTextsBank, FakeMoveWords.MovesGoBackText, _buttons[3]);
    }
}
