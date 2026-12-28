using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The team screen as the game keeps it, as far as the tool can tell from its memory:
/// the `FieldSystem`, its process manager and the child that runs the screen, the screen's
/// own arguments and its application, with six members, the cursor, the question and the open
/// menu. Plain numbers, as in every fake (docs/implementation/party-screen.md).
/// </summary>
public sealed class TeamGame
{
    private const uint FieldSystemPointerAddress = 0x021C09DC;

    private const uint ProcessManagerLength = 0x08;
    private const uint ManagerLength = 0x20;
    private const uint ArgumentsLength = 0x44;
    private const uint PartyLength = 8 + (Slots * PartyMemberLength);
    private const uint PartyMemberLength = 0xEC;
    private const uint ApplicationLength = 0xB30;

    private const int Slots = 6;

    /// <summary>Where the cursor is on the button that leaves.</summary>
    public const byte LeaveCursor = 7;

    // The screen's states, as traced.
    private const uint FadingIn = 0;
    private const uint Choosing = 1;
    private const uint Menu = 2;
    private const uint ItemMenu = 15;
    private const uint Message = 17;
    private const uint AskingToSwap = 9;
    private const uint SwapYesNo = 10;
    private const uint YesNo = 27;
    private const uint ChoosingForAnItem = 4;
    private const uint UsingAnItem = 5;
    private const uint ListOfMoves = 6;
    private const uint ChoosingToGive = 8;
    private const uint ChoosingToTeach = 21;
    private const uint WritingMessage = 24;
    private const uint MessageShown = 25;
    private const uint LastMessage = 11;
    private const uint Giving = 16;
    private const uint Moving = 28;
    private const uint Sliding = 29;
    private const uint FadingOut = 32;

    // Where each menu's window lies inside the application.
    private const uint MenuWindowOffset = 0x254;
    private const uint ItemMenuWindowOffset = 0x234;
    private const uint MovesWindowOffset = 0x244;

    private const uint MenuLength = 0x18;
    private const uint OptionsLength = 0x100;

    // The status icon, as the screen numbers it.
    private const ushort Poisoned = 4;
    private const ushort Fainted = 6;
    private const ushort NoStatus = 7;

    private const int TextsFile = 379;
    private const int PartyMenuBank = 453;
    private const int LeaveEntry = 1;
    private const int FirstPanelWordEntry = 175;

    // The cartridge's data by species: the TMs each one learns, and how it evolves.
    private const int SpeciesDataFile = 396;
    private const int EvolutionsFile = 392;
    private const int SpeciesDataMembers = 508;
    private const int SpeciesMemberLength = 44;
    private const int MachinesOffset = 28;
    private const int FirstMachine = 328;
    private const int FirstSpecies = 387;
    private const ushort TM04 = 331;
    private const ushort FireStone = 82;
    private const ushort OtherStone = 83;
    private const ushort TaughtMove = 92;
    private const ushort OtherMove = 33;
    private const ushort ByStone = 7;
    private const ushort ByLevel = 4;

    private const int MoveRows = 4;
    private const uint EmptyRow = 0xFFFFFFFD;

    private readonly FakeMemory _memory;
    private readonly FieldSystem _field;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly uint _processManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _argumentsAddress;
    private readonly uint _applicationAddress;
    private readonly uint _menuAddress;
    private readonly uint _optionsAddress;
    private readonly uint _answerWindowAddress;
    private readonly uint _bgConfigAddress;
    private readonly TextBoxGame _textBox;
    private IReadOnlyList<string>? _answers;
    private bool _answerWindowOpen;
    private uint _answerState;
    private readonly uint _partyAddress;
    private uint _asked;
    private readonly List<Member> _members = new();
    private byte _cursor;
    private uint _state = Choosing;
    private uint _question;
    private IReadOnlyList<string>? _options;
    private int _selected;

    public TeamGame(FakeMemory memory, FakeRom rom, GameFrames frames, FieldSystem field, TextBoxGame textBox)
    {
        _textBox = textBox;
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _field = field;
        _processManagerAddress = memory.Allocate(ProcessManagerLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _argumentsAddress = memory.Allocate(ArgumentsLength);
        _applicationAddress = memory.Allocate(ApplicationLength);
        _partyAddress = memory.Allocate(PartyLength);
        _menuAddress = memory.Allocate(MenuLength);
        _optionsAddress = memory.Allocate(OptionsLength);
        _answerWindowAddress = memory.Allocate(MenuLength);
        _bgConfigAddress = memory.Allocate(MenuLength);
    }

    public void Add(string name, int level, string gender, int hp, int maximumHp) =>
        _members.Add(new Member(name, level, GenderNumber(gender), hp, maximumHp) { Species = FirstSpecies + _members.Count });

    public int Count => _members.Count;

    /// <summary>The Pokémon leaves the team (the PC left it in a box).</summary>
    public void Remove(int slot) => _members.RemoveAt(slot);

    public Member this[int slot] => _members[slot];

    public void Poison(int slot) => _members[slot].Status = Poisoned;

    public void Faint(int slot)
    {
        _members[slot].Status = Fainted;
        _members[slot].Hp = 0;
    }

    public void LearnFieldMove(int slot, string move) => _members[slot].FieldMoves.Add(move);

    public void SetLeaveWord(string word) => _rom.AddText(TextsFile, PartyMenuBank, LeaveEntry, word);

    /// <summary>The screen opens: a frame while the picture fades in, and then the player can choose.</summary>
    public void Appear(int cursor)
    {
        _cursor = (byte)cursor;
        _frames.ReleaseButtons();
        Frame(FadingIn);
        Frame(Choosing);
    }

    /// <summary>The words of a Pokémon's panel, in the game's order: able, unable, learned, and whether a stone works or not.</summary>
    public void SetPanelWords(params string[] words)
    {
        for (var word = 0; word < words.Length; word++)
        {
            _rom.AddText(TextsFile, PartyMenuBank, FirstPanelWordEntry + word, words[word]);
        }
    }

    /// <summary>A person or the Bag opens the screen: what it asks is there from the first frame, while the picture fades in.</summary>
    public void OpenFor(TeamUse use, string question, int cursor)
    {
        Mode = (byte)use;
        _cursor = (byte)cursor;
        _asked = _question = FakeStrings.Write(_memory, question);
        if (use is TeamUse.Teach or TeamUse.Stone)
        {
            ItemInUse ??= use == TeamUse.Teach ? TM04 : FireStone;
            WriteParty();
            WriteSpecies();
        }

        _frames.ReleaseButtons();
        Frame(FadingIn);
        Frame(ChoosingState);
    }

    /// <summary>The screen is back from choosing the move to forget: it asks for no Pokémon and writes a message.</summary>
    public void ComeBackToTeach(string message, TeamUse use = TeamUse.BackToTeach)
    {
        Mode = (byte)use;
        _cursor = 0;
        _question = FakeStrings.Write(_memory, message);
        _frames.ReleaseButtons();
        Frame(FadingIn);
        Frame(FadingIn);
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        Frame(WritingMessage);
        _textBox.FinishWriting();
    }

    /// <summary>The player chooses the selected Pokémon: its menu, under the question, with one option per action.</summary>
    public void OpenMenu(string question, string selected)
    {
        var options = new[] { "Datos" }.Concat(_members[_cursor].FieldMoves).Concat(new[] { "Mover", "Objeto", "Salir" }).ToList();
        Open(Menu, question, options, selected);
    }

    public void OpenMenu(string question, IReadOnlyList<string> options, string selected) => Open(Menu, question, options, selected);

    /// <summary>The list of moves of a PP item: always four rows, the empty ones last and with no action.</summary>
    public void OpenMoves(string question, IReadOnlyList<string> moves, string selected)
    {
        var rows = moves.Concat(Enumerable.Repeat("-", MoveRows - moves.Count)).ToList();
        Open(ListOfMoves, question, rows, selected, actions: moves.Count);
    }

    public void OpenItemMenu(string question, string selected) =>
        Open(ItemMenu, question, new[] { "Dar", "Quitar", "Salir" }, selected);

    /// <summary>A button goes down and the open menu selects `selected` in the same frame.</summary>
    public void PressInMenu(ushort button, string selected)
    {
        _frames.ReleaseButtons();
        _selected = IndexOf(selected);
        _frames.SetButtons(button, button, button);
        Frame(_state);
    }

    public void CloseMenu()
    {
        _frames.ReleaseButtons();
        _options = null;
        _question = _asked;
        _frames.SetButtons(Pad.B, Pad.B, Pad.B);
        Frame(ChoosingState);
    }

    /// <summary>The menu closes over freed memory, the question is written and, a frame later, moving starts.</summary>
    public void ChooseToMove(string question)
    {
        _frames.ReleaseButtons();
        _options = null;
        _question = FakeStrings.Write(_memory, question);
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Frame(_state);
        _frames.ReleaseButtons();
        Frame(Moving);
    }

    /// <summary>The two rows slide, their members change places half way, and the player is choosing again.</summary>
    public void ConfirmMove(int other)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Frame(Sliding);
        _frames.ReleaseButtons();
        (_members[_cursor], _members[other]) = (_members[other], _members[_cursor]);
        Frame(Sliding);
        Frame(Choosing);
    }

    public void CancelMove()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.B, Pad.B, Pad.B);
        Frame(Choosing);
    }

    /// <summary>The menu closes and a text printer writes what the screen says, which stays until A or B.</summary>
    public void Say(string message, uint state = Message)
    {
        _frames.ReleaseButtons();
        _options = null;
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Frame(_state);
        _frames.ReleaseButtons();
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        // The screen's state changes a frame after the text is loaded.
        Frame(_state);
        Frame(state);
        _textBox.FinishWriting();
        _textBox.EndPrinterKeepingTheBox();
    }

    /// <summary>An item is used: the cursor goes to the button that leaves while the message shows.</summary>
    public void SayAfterUsing(string message)
    {
        _frames.ReleaseButtons();
        _options = null;
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        _cursor = LeaveCursor;
        Frame(UsingAnItem);
        _frames.ReleaseButtons();
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        Frame(WritingMessage);
        _textBox.FinishWriting();
        _textBox.EndPrinterKeepingTheBox();
        Frame(MessageShown);
    }

    /// <summary>The screen comes back from the Bag, gives the item and writes its last message.</summary>
    public void SayAfterGiving(int cursor, string message)
    {
        ComeBackToGive(cursor);
        _members[cursor].HeldItem = 149;
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        Frame(LastMessage);
        _textBox.FinishWriting();
        _textBox.EndPrinterKeepingTheBox();
    }

    /// <summary>The screen comes back from the Bag to a Pokémon that holds an item: the question and its Yes/No.</summary>
    public void AskToSwap(int cursor, string question, IReadOnlyList<string> answers, string selected)
    {
        ComeBackToGive(cursor);
        _textBox.OpenNewTextBox(TextBoxGame.Page(question), written: 1);
        Frame(AskingToSwap);
        _textBox.FinishWriting();
        OpenYesNo(answers, selected);
    }

    /// <summary>The Yes/No appears under the page on screen, if there is one.</summary>
    public void OpenYesNo(IReadOnlyList<string> answers, string selected)
    {
        if (_textBox.IsWriting)
        {
            _textBox.KeepPageOnScreenUnderAMenu();
        }

        _frames.ReleaseButtons();
        _answers = answers;
        _answerWindowOpen = true;
        _selected = IndexOf(answers, selected);
        FakeOptions.Write(_memory, _optionsAddress, answers);
        _answerState = Mode is (byte)TeamUse.GiveItem or (byte)TeamUse.GivenItem ? SwapYesNo : YesNo;
        Frame(_answerState);
    }

    public bool IsAsking => _answerWindowOpen;

    public string? SelectedAnswer => _answers?[_selected];

    /// <summary>The player answers, and the game goes on with a page.</summary>
    public void AnswerAndSay(string page)
    {
        EmptyTheAnswerWindow(Pad.A);
        _answers = null;
        _state = WritingMessage;
        Write(_state);
        _textBox.OpenNewTextBox(TextBoxGame.Page(page), written: 1);
    }

    public void PressInAnswer(ushort button, string selected)
    {
        _frames.ReleaseButtons();
        _selected = IndexOf(_answers!, selected);
        _frames.SetButtons(button, button, button);
        Frame(_answerState);
    }

    /// <summary>Yes: the window is emptied, and a frame later the last message starts.</summary>
    public void SwapAndSay(string message)
    {
        EmptyTheAnswerWindow(Pad.A);
        _state = LastMessage;
        Write(_state);
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        _textBox.FinishWriting();
        _textBox.EndPrinterKeepingTheBox();
    }

    /// <summary>No: the window is emptied, and two frames later the player is choosing again.</summary>
    public void DontSwap()
    {
        EmptyTheAnswerWindow(Pad.A);
        Frame(SwapYesNo);
        GoBackToChoosing();
    }

    public void CloseMessage()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        if (Mode == (byte)TeamUse.GivenItem)
        {
            GoBackToChoosing();
            return;
        }

        _textBox.CloseTextBox();
        Frame(Choosing);
    }

    private void ComeBackToGive(int cursor)
    {
        _cursor = (byte)cursor;
        _options = null;
        Mode = (byte)TeamUse.GivenItem;
        _frames.ReleaseButtons();
        Frame(FadingIn);
        Frame(Giving);
    }

    public void EmptyTheAnswerWindow(ushort button)
    {
        _frames.ReleaseButtons();
        _answerWindowOpen = false;
        _frames.SetButtons(button, button, button);
        Frame(_answerState);
        _frames.ReleaseButtons();
    }

    // The mode and the state change on the same frame as the text box closes.
    private void GoBackToChoosing()
    {
        Mode = 0;
        _answers = null;
        _state = Choosing;
        Write(_state);
        _textBox.CloseTextBox();
    }

    public void Press(ushort button, int cursor)
    {
        _frames.ReleaseButtons();
        _cursor = (byte)cursor;
        _frames.SetButtons(button, button, button);
        Frame(_state);
    }

    /// <summary>The screen fades out and the child that ran it is gone.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        Frame(FadingOut);
        _frames.ReleaseButtons();
        _memory.WriteUInt32(_processManagerAddress + 0x04, 0);
        _frames.Frame();
    }

    // The state in which the player chooses, for what the screen is open for.
    private uint ChoosingState => (TeamUse)Mode switch
    {
        TeamUse.UseItem or TeamUse.Stone => ChoosingForAnItem,
        TeamUse.Teach => ChoosingToTeach,
        TeamUse.GiveItem => ChoosingToGive,
        _ => Choosing,
    };

    // Each Pokémon of the party with its species (block A), its moves and whether it is an egg (block B).
    private void WriteParty()
    {
        for (var slot = 0; slot < _members.Count; slot++)
        {
            var member = _members[slot];
            var blocks = new byte[4 * EncryptedPokemon.BlockLength];
            BitConverter.GetBytes((ushort)member.Species).CopyTo(blocks, 0);
            BitConverter.GetBytes(OtherMove).CopyTo(blocks, EncryptedPokemon.BlockLength);
            BitConverter.GetBytes(member.KnowsTheMove ? TaughtMove : (ushort)0).CopyTo(blocks, EncryptedPokemon.BlockLength + 6);
            BitConverter.GetBytes(member.IsEgg ? 1u << 30 : 0).CopyTo(blocks, EncryptedPokemon.BlockLength + 0x10);
            var bytes = EncryptedPokemon.Write(0x1234, blocks);
            for (var i = 0; i < bytes.Length; i++)
            {
                _memory.Write(_partyAddress + 8 + ((uint)slot * PartyMemberLength) + (uint)i, bytes[i]);
            }
        }
    }

    // A species that doesn't learn the TM learns every other, and one the stone doesn't work on evolves with another
    // stone and at the level with the stone's number: reading the wrong place gives the wrong word.
    private void WriteSpecies()
    {
        var species = Enumerable.Range(0, SpeciesDataMembers).Select(_ => new byte[SpeciesMemberLength]).ToArray();
        var evolutions = Enumerable.Range(0, SpeciesDataMembers).Select(_ => new byte[SpeciesMemberLength]).ToArray();
        foreach (var member in _members)
        {
            var data = species[member.SpeciesDataMember ?? member.Species];
            var bit = ItemInUse!.Value - FirstMachine;
            for (var machine = 0; machine < 128; machine++)
            {
                if ((machine == bit) == member.LearnsTheMachine)
                {
                    data[MachinesOffset + (machine / 8)] |= (byte)(1 << (machine % 8));
                }
            }

            WriteEvolution(evolutions[member.Species], 0, ByLevel, ItemInUse.Value);
            WriteEvolution(evolutions[member.Species], 1, ByStone, OtherStone);
            WriteEvolution(evolutions[member.Species], 6, member.StoneMethod, member.EvolvesWithTheStone ? ItemInUse.Value : OtherStone);
        }

        _rom.SetFile(SpeciesDataFile, FakeRom.Archive(species));
        _rom.SetFile(EvolutionsFile, FakeRom.Archive(evolutions));
    }

    private static void WriteEvolution(byte[] data, int entry, ushort method, ushort parameter)
    {
        BitConverter.GetBytes(method).CopyTo(data, entry * 6);
        BitConverter.GetBytes(parameter).CopyTo(data, (entry * 6) + 2);
        BitConverter.GetBytes((ushort)1).CopyTo(data, (entry * 6) + 4);
    }

    private void Open(uint state, string question, IReadOnlyList<string> options, string selected, int? actions = null)
    {
        _frames.ReleaseButtons();
        _question = FakeStrings.Write(_memory, question);
        _options = options;
        _selected = IndexOf(selected);
        FakeOptions.Write(_memory, _optionsAddress, options);
        for (var row = actions ?? options.Count; row < options.Count; row++)
        {
            _memory.WriteUInt32(_optionsAddress + (8 * (uint)row) + 4, EmptyRow);
        }

        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Frame(state);
    }

    private int IndexOf(string option) => IndexOf(_options!, option);

    private static int IndexOf(IReadOnlyList<string> options, string option)
    {
        var index = options.ToList().IndexOf(option);
        return index >= 0 ? index : throw new ArgumentException($"The menu has no option \"{option}\"");
    }

    // Menu: the options and the window (pointers), columns, how many options and the selected one (bytes).
    // A closed one is left as freed memory, its pointer in place.
    private void WriteMenu()
    {
        _memory.Fill(_menuAddress, MenuLength);
        _memory.WriteUInt32(_applicationAddress + 0x6A4, _question);
        _memory.WriteUInt32(_applicationAddress + 0x6FC, _optionsAddress);
        _memory.WriteUInt32(_applicationAddress + 0x700, _menuAddress);
        _memory.WriteUInt32(_applicationAddress + 0x00, _bgConfigAddress);
        if (_answers is not null)
        {
            // The Yes/No of teaching and forgetting leaves the application's own options at 0.
            if (_answerState == YesNo)
            {
                _memory.WriteUInt32(_applicationAddress + 0x6FC, 0);
            }

            WriteAnswers();
            return;
        }

        if (_options is null)
        {
            return;
        }

        var window = _state switch
        {
            ItemMenu => ItemMenuWindowOffset,
            ListOfMoves => MovesWindowOffset,
            _ => MenuWindowOffset,
        };
        _memory.WriteUInt32(_menuAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_menuAddress + 0x04, _applicationAddress + window);
        _memory.Write(_menuAddress + 0x09, 1);
        _memory.Write(_menuAddress + 0x0A, (byte)_options.Count);
        _memory.Write(_menuAddress + 0x15, (byte)_selected);
    }

    // The Yes/No: its window is outside the application, drawn on the application's layers until answered.
    private void WriteAnswers()
    {
        _memory.Fill(_answerWindowAddress, MenuLength);
        _memory.WriteUInt32(_answerWindowAddress + 0x00, _answerWindowOpen ? _bgConfigAddress : 0);
        _memory.WriteUInt32(_menuAddress + 0x00, _optionsAddress);
        _memory.WriteUInt32(_menuAddress + 0x04, _answerWindowAddress);
        _memory.Write(_menuAddress + 0x09, 1);
        _memory.Write(_menuAddress + 0x0A, (byte)_answers!.Count);
        _memory.Write(_menuAddress + 0x15, (byte)_selected);
    }

    private static int GenderNumber(string gender) => gender switch
    {
        "male" => 0,
        "female" => 1,
        "none" => 2,
        _ => throw new ArgumentException($"There is no gender \"{gender}\""),
    };

    private void Frame(uint state)
    {
        _state = state;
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
        _memory.WriteUInt32(_argumentsAddress + 0x00, _partyAddress);
        _memory.WriteUInt32(_argumentsAddress + 0x1C, _field.Address);
        _memory.Write(_argumentsAddress + 0x20, Mode);
        _memory.WriteUInt16(_argumentsAddress + 0x24, ItemInUse ?? 0);
        _memory.WriteUInt16(_argumentsAddress + 0x26, TaughtMove);

        _memory.Fill(_applicationAddress, ApplicationLength);
        _memory.WriteUInt32(_applicationAddress + 0x5A4, _argumentsAddress);
        for (var slot = 0; slot < Slots; slot++)
        {
            WriteMember(_applicationAddress + 0x704 + (0x2C * (uint)slot), slot < _members.Count ? _members[slot] : null);
        }

        _memory.Write(_applicationAddress + 0xB29, _cursor);
        WriteMenu();
        Tamper?.Invoke(_memory);
    }

    /// <summary>Which of the screen's uses it is open for; 0 is from the start menu.</summary>
    public byte Mode { get; set; }

    /// <summary>The item the screen is open for; for a TM or a stone, one of each when the test doesn't say.</summary>
    public ushort? ItemInUse { get; set; }

    internal uint PartyAddress => _partyAddress;

    /// <summary>Changes the game's memory after each frame is written, for a test of what the scenarios don't show.</summary>
    public Action<FakeMemory>? Tamper { get; set; }

    /// <summary>Where the game keeps the application, for the tests that tamper with it.</summary>
    internal uint ApplicationAddress => _applicationAddress;

    internal uint ManagerAddress => _managerAddress;

    internal uint AnswerWindowAddress => _answerWindowAddress;

    // PartyMenuMember: name (a pointer), species, HP, maximum, level, held item, icon and gender bits, egg, present.
    private void WriteMember(uint address, Member? member)
    {
        if (member is null)
        {
            _memory.Write(address + 0x29, 0);
            return;
        }

        member.NameAddress ??= FakeStrings.Write(_memory, member.Name);
        _memory.WriteUInt32(address, member.NameAddress.Value);
        _memory.WriteUInt16(address + 0x04, (ushort)member.Species);
        _memory.WriteUInt16(address + 0x06, (ushort)member.Hp);
        _memory.WriteUInt16(address + 0x08, (ushort)member.MaximumHp);
        _memory.WriteUInt16(address + 0x0A, (ushort)member.Level);
        _memory.WriteUInt16(address + 0x0C, (ushort)member.HeldItem);
        _memory.WriteUInt16(address + 0x0E, (ushort)(member.Status | (member.HidesGender ? 1 << 12 : 0) | (member.Gender << 13)));
        _memory.Write(address + 0x10, (byte)(member.IsEgg ? 1 : 0));
        _memory.Write(address + 0x11, member.Form);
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

        public int Species { get; set; }

        public byte Form { get; set; }

        /// <summary>The member of the species' data that holds its form's, when it isn't its species' own.</summary>
        public int? SpeciesDataMember { get; set; }

        public bool LearnsTheMachine { get; set; }

        public bool KnowsTheMove { get; set; }

        public bool EvolvesWithTheStone { get; set; }

        /// <summary>How it evolves with a stone: 7 whatever its gender, 16 only a male, 17 only a female.</summary>
        public ushort StoneMethod { get; set; } = ByStone;

        public List<string> FieldMoves { get; } = new();

        internal uint? NameAddress { get; set; }
    }
}
