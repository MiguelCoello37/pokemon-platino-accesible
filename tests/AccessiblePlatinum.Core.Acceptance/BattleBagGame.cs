using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The battle's Bag as the game keeps it: a task of the main task manager whose argument is the `BattleBag`, with the
/// battle's background settings and its context pointing back to the battle. The battle's subscreen pointer stays as it was,
/// over memory already freed. It also keeps its pockets of items, the cursor and the states of its three screens. The
/// words come from the cartridge. Plain numbers, as in every fake (docs/implementation/battle-bag-screen.md).
/// </summary>
public sealed class BattleBagGame
{
    // The positions of the cursor on each screen.
    public const int LastUsedButton = 4;
    public const int FirstScreenGoBack = 5;
    public const int PreviousPageButton = 6;
    public const int NextPageButton = 7;
    public const int PocketGoBack = 8;
    public const int UseButton = 0;
    public const int SheetGoBack = 1;

    private const int Pockets = 5;
    private const int SlotsPerPocket = 36;
    private const int PlacesPerPage = 6;
    private const int BagLength = 0x1160;

    private const uint BackgroundOffset = 0x04;
    private const uint ItemsOffset = 0x3C;
    private const uint StateOffset = 0x114A;
    private const uint PocketOffset = 0x114D;
    private const uint CountsOffset = 0x114F;
    private const uint LastPagesOffset = 0x1154;
    private const uint CursorPointerOffset = 0x34;
    private const uint LastUsedPocketOffset = 0x1F;
    private const uint LastUsedItemOffset = 0x20;
    private const uint PlacesOffset = 0x27;
    private const uint PagesOffset = 0x2C;

    // What the trace found where the subscreen had its battle.
    private const uint FreedMemory = 0x004D004D;

    private const byte SetUpState = 0;
    private const byte FirstState = 1;
    private const byte PocketState = 2;
    private const byte SheetState = 3;
    private const byte ChangingState = 4;
    private const byte ChangingPageState = 7;
    private const byte ClearingState = 8;
    private const byte PrintingState = 9;
    private const byte WaitingState = 10;
    private const byte PressedState = 11;
    private const byte FirstClosingState = 13;
    private const byte LastClosingState = 14;

    private const int TextsFile = 379;
    private const int BagBank = 2;
    private const int UseEntry = 31;
    private const int LastUsedEntry = 8;
    private const int BattleTextsBank = 368;
    private const int NamesBank = 392;
    private const int DescriptionsBank = 391;
    private const int FirstItem = 100;

    private static readonly string[] PocketNames = ["Restaurar PS/PP", "Curación estados", "Poké Balls", "Obj. combate"];

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly BattleSubscreenGame _subscreen;
    private readonly BattleSystem _battle;
    private readonly TextBoxGame _textBox;
    private readonly GameFrames _frames;
    private readonly uint _manager;
    private readonly uint[] _tasks;
    private readonly uint _bag;
    private readonly uint _context;
    private readonly uint _cursor;
    private readonly List<(string Name, int Quantity)>[] _items = Enumerable.Range(0, Pockets).Select(_ => new List<(string, int)>()).ToArray();
    private readonly Dictionary<string, int> _numbers = new();
    private readonly Dictionary<string, string> _descriptions = new();
    private readonly int[] _pages = new int[Pockets];
    private readonly int[] _places = new int[Pockets];
    private string? _lastUsed;
    private int _pocket;
    private int _cursorPosition;
    private bool _cursorShown = true;
    private byte _screen;

    public BattleBagGame(FakeMemory memory, FakeRom rom, BattleSubscreenGame subscreen, BattleSystem battle, TextBoxGame textBox, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _subscreen = subscreen;
        _battle = battle;
        _textBox = textBox;
        _frames = frames;
        _manager = memory.Allocate(0x40);
        _tasks = BattleScreenTasks.Allocate(memory);
        _bag = memory.Allocate(BagLength);
        _context = memory.Allocate(0x40);
        _cursor = memory.Allocate(0x10);
    }

    public bool IsOnScreen { get; private set; }

    /// <summary>The heap gives the Bag the very place the battle's subscreen had, so the pointer left behind leads to it.</summary>
    public bool TakesTheSubscreensPlace { get; set; }

    /// <summary>The position the cursor is on.</summary>
    public int Cursor => _cursorPosition;

    public int Page => _pages[_pocket];

    public static int PocketNumber(string name) =>
        Array.IndexOf(PocketNames, name) is var number and >= 0 ? number : throw new ArgumentException($"The battle Bag has no pocket \"{name}\"");

    public void AddItem(string pocket, string name, int quantity) => _items[PocketNumber(pocket)].Add((name, quantity));

    public void Describe(string item, string description) => _descriptions[item] = description;

    public void SetLastUsed(string? item) => _lastUsed = item;

    /// <summary>Where the item is: its pocket, page and place; the places of a page are numbered from 0.</summary>
    public (int Pocket, int Page, int Place) Find(string item)
    {
        for (var pocket = 0; pocket < PocketNames.Length; pocket++)
        {
            var index = _items[pocket].FindIndex(entry => entry.Name == item);
            if (index >= 0)
            {
                return (pocket, index / PlacesPerPage, index % PlacesPerPage);
            }
        }

        throw new ArgumentException($"\"{item}\" isn't an item of the battle Bag");
    }

    /// <summary>The place of the item on its page, the cursor's position when it is selected in a pocket.</summary>
    public int PlaceOf(string item) => Find(item).Place;

    /// <summary>The Bag appears on its first screen with the cursor on a position, or hidden.</summary>
    public void AppearFirst(int? position)
    {
        Start();
        Show(FirstState, 0, position);
    }

    /// <summary>The Bag appears on a pocket, as it is when the scenario starts on it.</summary>
    public void AppearPocket(int pocket, int page, int? position)
    {
        Start();
        _pocket = pocket;
        _pages[pocket] = page;
        // A pocket opens with the cursor on a place; one on a page button got there by a press.
        var opensOnAButton = position >= PreviousPageButton;
        Show(PocketState, 1, opensOnAButton ? 0 : position);
        if (opensOnAButton)
        {
            WriteCursor(position!.Value);
            _frames.Frame();
        }
    }

    /// <summary>The Bag appears on the sheet of an item, as it is when the scenario starts on it.</summary>
    public void AppearSheet(string item, int? position)
    {
        Start();
        Locate(item);
        Show(SheetState, 2, position);
    }

    /// <summary>A press that moves the cursor to `position`, in the same frame, or leaves it where it was.</summary>
    public void Press(ushort button, int position)
    {
        Button(button);
        WriteCursor(position);
        _frames.Frame();
    }

    /// <summary>A on a pocket's button: the button is pressed, the screen is set up and the pocket shows.</summary>
    public void OpenPocket(int pocket, int page, int position) => ChangeScreen(Pad.A, () =>
    {
        _pocket = pocket;
        _pages[pocket] = page;
    }, PocketState, 1, position);

    /// <summary>A on an item, or on the button of the item used last: its sheet shows with the cursor on a button.</summary>
    public void OpenSheet(string item, int position) => ChangeScreen(Pad.A, () => Locate(item), SheetState, 2, position);

    /// <summary>B on a sheet: the pocket is back, the cursor on the item's place.</summary>
    public void GoBackToThePocket(int position) => ChangeScreen(Pad.B, () => { }, PocketState, 1, position);

    /// <summary>B on a pocket: the first screen is back with the cursor on its button.</summary>
    public void GoBackToTheFirstScreen(int position) => ChangeScreen(Pad.B, () => { }, FirstState, 0, position);

    /// <summary>A on a page button: the button is pressed, the page is written a few frames later and the pocket shows it, the cursor still on the button.</summary>
    public void ChangePage(int page)
    {
        Button(Pad.A);
        Step(PressedState, _screen);
        Step(PressedState, _screen);
        for (var frame = 0; frame < 5; frame++)
        {
            if (frame == 2)
            {
                _pages[_pocket] = page;
                _places[_pocket] = 0;
            }

            Step(ChangingPageState, _screen);
        }

        Step(PocketState, _screen);
        _frames.ReleaseButtons();
    }

    /// <summary>A on a button that does nothing.</summary>
    public void PressNothing() => Press(Pad.A, _cursorPosition);

    /// <summary>A on the button "Usar" of an item that can't be used: its message is printed in the Bag's own box.</summary>
    public void Say(string message)
    {
        Button(Pad.A);
        Step(PressedState, _screen);
        _frames.ReleaseButtons();
        _textBox.OpenNewTextBox(TextBoxGame.Page(message), written: 1);
        Step(PrintingState, _screen);
        _textBox.FinishWriting();
        _textBox.EndPrinterKeepingTheBox();
        Step(WaitingState, _screen);
    }

    /// <summary>A on the message: the box clears and the sheet is back, the cursor where it was.</summary>
    public void CloseMessage(int position)
    {
        Button(Pad.A);
        _textBox.CloseTextBox();
        Step(ClearingState, _screen);
        WriteCursor(position);
        Step(SheetState, _screen);
        _frames.ReleaseButtons();
    }

    /// <summary>The Bag closes, by going back or by using an item: the task ends and the battle's subscreen comes back.</summary>
    public void Close(ushort button)
    {
        Button(button);
        Step(FirstClosingState, _screen);
        Step(LastClosingState, _screen);
        IsOnScreen = false;
        LinkTasks(withScreen: false);
        _battle.LinkSubscreen();
        _memory.WriteUInt32(_battle.Address + 0x19C, _battle.SubscreenAddress);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    // For the unit tests: what the game may hold instead, written as it is for the next frame.

    public void WriteState(byte state, byte next, byte screen)
    {
        _screen = screen;
        _memory.Write(_bag + StateOffset, state);
        _memory.Write(_bag + StateOffset + 1, next);
        _memory.Write(_bag + StateOffset + 2, screen);
        _frames.Frame();
    }

    public void WriteCursorPosition(int position)
    {
        WriteCursor(position);
        _frames.Frame();
    }

    public void HideCursor()
    {
        _cursorShown = false;
        WriteCursor(_cursorPosition);
        _frames.Frame();
    }

    public void ShowCursor()
    {
        _cursorShown = true;
        WriteCursor(_cursorPosition);
        _frames.Frame();
    }

    public void WriteAnotherBattle() => _memory.WriteUInt32(_context, _battle.Address + 4);

    public void WritePocket(byte pocket) => _memory.Write(_bag + PocketOffset, pocket);

    public void WriteNoNames()
    {
        foreach (var number in _numbers.Values)
        {
            _rom.AddText(TextsFile, NamesBank, number, string.Empty);
        }
    }

    /// <summary>The Bag's task is gone, and the game has already put the battle's subscreen in its place.</summary>
    public void BecomeTheSubscreen()
    {
        LinkTasks(withScreen: false);
        _memory.WriteUInt32(_battle.Address + 0x19C, _bag);
        _memory.WriteUInt32(_bag, _battle.Address);
        _frames.Frame();
    }

    /// <summary>The task is another of the battle's, which reaches it through its subscreen, as one of the actions menu's does.</summary>
    public void BecomeATaskOfTheSubscreen()
    {
        _battle.LinkSubscreen();
        _memory.WriteUInt32(_bag, _battle.SubscreenAddress);
        _memory.WriteUInt32(_bag + BackgroundOffset, _battle.ContextAddress);
    }

    private void Start()
    {
        _subscreen.Start(keepPage: false);
        _memory.WriteUInt32(_battle.SubscreenAddress, FreedMemory);
        if (TakesTheSubscreensPlace)
        {
            _memory.WriteUInt32(_battle.Address + 0x19C, _bag);
        }

        BattleScreenTasks.WriteManager(_memory, _manager);
        LinkTasks(withScreen: true);
        WriteWords();
        IsOnScreen = true;
        _cursorShown = true;
        Write(SetUpState, SetUpState, 0);
        _frames.Frame();
    }

    private void LinkTasks(bool withScreen) =>
        BattleScreenTasks.Link(_memory, _manager, _tasks, _battle.ContextAddress, _bag, withScreen);

    private void Show(byte state, byte screen, int? position)
    {
        _screen = screen;
        _cursorShown = position is not null;
        WriteCursor(position ?? 0);
        Step(state, screen);
        _frames.ReleaseButtons();
    }

    // The button is pressed, the game sets the next screen up for a few frames and shows it.
    private void ChangeScreen(ushort button, Action locate, byte state, byte screen, int position)
    {
        Button(button);
        Step(PressedState, _screen);
        Step(PressedState, _screen);
        locate();
        Step(ChangingState, _screen);
        Step(ChangingState + 1, _screen);
        _screen = screen;
        WriteCursor(position);
        Step(state, screen);
        _frames.ReleaseButtons();
    }

    // The item the sheet shows is the one at the pocket's place the context holds.
    private void Locate(string item)
    {
        var (pocket, page, place) = Find(item);
        _pocket = pocket;
        _pages[pocket] = page;
        _places[pocket] = place;
    }

    private void Button(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
    }

    private void Step(int state, byte screen)
    {
        Write((byte)state, (byte)state, screen);
        _frames.Frame();
    }

    private void WriteCursor(int position)
    {
        _cursorPosition = position;
        _memory.Write(_cursor + 0x08, (byte)(_cursorShown ? 1 : 0));
        _memory.Write(_cursor + 0x09, (byte)position);
    }

    private void Write(byte state, byte next, byte screen)
    {
        _memory.WriteUInt32(_bag, _context);
        _memory.WriteUInt32(_bag + BackgroundOffset, _battle.BackgroundAddress);
        _memory.WriteUInt32(_bag + CursorPointerOffset, _cursor);
        _memory.WriteUInt32(_context, _battle.Address);
        _memory.Write(_bag + StateOffset, state);
        _memory.Write(_bag + StateOffset + 1, next);
        _memory.Write(_bag + StateOffset + 2, screen);
        _memory.Write(_bag + PocketOffset, (byte)_pocket);
        for (var pocket = 0; pocket < Pockets; pocket++)
        {
            var items = _items[pocket];
            _memory.Write(_bag + CountsOffset + (uint)pocket, (byte)items.Count);
            _memory.Write(_bag + LastPagesOffset + (uint)pocket, (byte)(items.Count == 0 ? 0 : (items.Count - 1) / PlacesPerPage));
            _memory.Write(_context + PlacesOffset + (uint)pocket, (byte)_places[pocket]);
            _memory.Write(_context + PagesOffset + (uint)pocket, (byte)_pages[pocket]);
            for (var slot = 0; slot < SlotsPerPocket; slot++)
            {
                var address = _bag + ItemsOffset + ((uint)((pocket * SlotsPerPocket) + slot) * 4);
                var (number, quantity) = slot < items.Count ? (NumberOf(items[slot].Name), items[slot].Quantity) : (0, 0);
                _memory.WriteUInt16(address, (ushort)number);
                _memory.WriteUInt16(address + 2, (ushort)quantity);
            }
        }

        var lastUsed = _lastUsed is null ? 0 : NumberOf(_lastUsed);
        _memory.Write(_context + LastUsedPocketOffset, (byte)(_lastUsed is null ? 0 : Find(_lastUsed).Pocket));
        _memory.WriteUInt16(_context + LastUsedItemOffset, (ushort)lastUsed);
    }

    private int NumberOf(string item)
    {
        if (!_numbers.TryGetValue(item, out var number))
        {
            number = FirstItem + _numbers.Count;
            _numbers[item] = number;
        }

        return number;
    }

    private void WriteWords()
    {
        _rom.AddText(TextsFile, BagBank, UseEntry, "Usar");
        _rom.AddText(TextsFile, BagBank, LastUsedEntry, "Último objeto usado");
        _rom.AddText(TextsFile, BattleTextsBank, FakeMoveWords.MovesGoBackText, "Volver");
        foreach (var item in _items.SelectMany(pocket => pocket.Select(entry => entry.Name)).Concat(_lastUsed is null ? [] : [_lastUsed]).Distinct())
        {
            _rom.AddText(TextsFile, NamesBank, NumberOf(item), item);
            _rom.AddText(TextsFile, DescriptionsBank, NumberOf(item), _descriptions.GetValueOrDefault(item, $"Descripción de {item}."));
        }
    }
}
