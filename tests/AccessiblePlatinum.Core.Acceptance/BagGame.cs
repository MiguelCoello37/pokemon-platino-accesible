using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The Bag of the start menu as the game keeps it, as far as the tool can tell from its memory:
/// the `FieldSystem` the game points to, its process manager and the child that runs the Bag, the
/// controller, the context with its eight pockets, the items and the list with its entries. The
/// states are the ones the trace of the player's game saw. The items are invented, and their
/// descriptions go in the cartridge. Plain numbers, as in every fake (plan core/st-27, section 5).
/// </summary>
public sealed class BagGame : IMenuGame
{
    public const ushort ButtonSelect = 0x04;

    /// <summary>What <see cref="Selected"/> is when the entry that closes the Bag is.</summary>
    public const string CloseEntry = "<the entry that closes the Bag>";

    private const uint FieldSystemPointerAddress = 0x021C09DC;
    private const uint ScreenDataAddress = 0x021BF880;

    // Where this fake puts its structures, inside main RAM and away from the others'.
    private const uint FieldAddress = 0x02190000;
    private const uint ProcessManagerAddress = 0x02191000;
    public const uint ManagerAddress = 0x02192000;
    public const uint ControllerAddress = 0x02193000;
    public const uint ContextAddress = 0x02194000;
    private const uint BagAddress = 0x02195000;
    private const uint ItemsAddress = 0x02196000;
    public const uint ListAddress = 0x02197000;
    private const uint EntriesAddress = 0x02198000;
    private const uint OtherScreenAddress = 0x02199000;
    private const uint FirstEntryTextAddress = 0x02210000;

    private const uint ManagerLength = 0x20;
    private const uint ControllerLength = 0x170;
    private const uint ContextLength = 0x70;
    private const uint BagLength = 0x780;
    private const uint ListLength = 0x30;
    private const byte Filler = 0xA5;

    // The Bag's states, as traced (plan core/st-27, section 1).
    private const uint ListAppearing = 0;
    private const uint ListShown = 1;
    private const uint ChangingPocket = 2;
    private const uint MovingAnItem = 3;
    private const uint ItemMenu = 4;
    private const uint Closing = 24;
    private const int FramesToChangePocket = 26;

    // Items are numbered as the game does: the TMs from 328, the HMs from 420, the berries from 149.
    private const int FirstTm = 328;
    private const int FirstHm = 420;
    private const int FirstBerry = 149;
    private const int FirstOtherItem = 16;
    private const int TmsAndHmsPocket = 3;
    private const int BerriesPocket = 4;
    private const string CloseBagText = "CERRAR BOLSA";

    private static readonly string[] PocketNames =
    {
        "Objetos", "Botiquín", "Poké Balls", "MT y MO", "Bayas", "Cartas", "Objetos de batalla", "Objetos clave",
    };

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly List<Entry>[] _pockets = Enumerable.Range(0, PocketNames.Length).Select(_ => new List<Entry>()).ToArray();
    private readonly Dictionary<string, int> _itemNumbers = new();
    private int _registered;
    private int _pocket;
    private int _selected;

    public BagGame(FakeMemory memory, FakeRom rom, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
    }

    /// <summary>Whether the Bag is on screen, as far as the scenario has gone.</summary>
    public bool IsOnScreen { get; private set; }

    /// <summary>The text of the selected entry; <see cref="CloseEntry"/> for the one that closes the Bag.</summary>
    public string Selected => _selected > _pockets[_pocket].Count ? CloseEntry : _pockets[_pocket][_selected - 1].Name;

    public static int PocketNumber(string name) =>
        Array.IndexOf(PocketNames, name) is var number and >= 0 ? number : throw new ArgumentException($"The Bag has no pocket \"{name}\"");

    public static int TmItem(int number) => FirstTm + number - 1;

    public static int HmItem(int number) => FirstHm + number - 1;

    public void Clear(int pocket) => _pockets[pocket].Clear();

    public void AddItem(int pocket, string name, int quantity, string description) =>
        _pockets[pocket].Add(new Entry(name, ItemNumber(name), quantity, description));

    public void AddTm(int number, string move, int quantity) =>
        _pockets[TmsAndHmsPocket].Add(new Entry(move, TmItem(number), quantity, string.Empty));

    public void AddHm(int number, string move) =>
        _pockets[TmsAndHmsPocket].Add(new Entry(move, HmItem(number), 1, string.Empty));

    public void AddBerry(int number, string name, int quantity) =>
        _pockets[BerriesPocket].Add(new Entry(name, FirstBerry + number - 1, quantity, string.Empty));

    public void Register(string keyItem) => _registered = ItemNumber(keyItem);

    /// <summary>Changes the game's memory after each frame is written, for a test of what the game may hold that the scenarios don't show.</summary>
    public Action<FakeMemory>? Tamper { get; set; }

    /// <summary>The pocket the Bag is on.</summary>
    public int Pocket => _pocket;

    public int IndexOf(string option) => IndexOf(_pocket, option);

    public int IndexOf(int pocket, string option) => option == CloseEntry
        ? _pockets[pocket].Count + 1
        : _pockets[pocket].FindIndex(entry => entry.Name == option) is var index and >= 0
            ? index + 1
            : throw new ArgumentException($"\"{option}\" isn't an entry of the pocket");

    public int IndexOfItem(int item) => IndexOfItem(_pocket, item);

    public int IndexOfItem(int pocket, int item) => _pockets[pocket].FindIndex(entry => entry.Item == item) + 1;

    /// <summary>The Bag opens on a pocket: the list shows while the picture fades in, and then it stays.</summary>
    public void Appear(int pocket, int? selected)
    {
        _pocket = pocket;
        _selected = selected ?? Math.Min(1, _pockets[pocket].Count + 1);
        WriteDescriptions();
        _frames.ReleaseButtons();
        IsOnScreen = true;
        Write(ListAppearing, listShown: true);
        _frames.Frame();
        Write(ListShown, listShown: true);
        _frames.Frame();
    }

    /// <summary>A button goes down, and the selection is `selected` in the same frame, as the game does.</summary>
    public void Press(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        Write(ListShown, listShown: true);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    /// <summary>The player changes pocket: the list is freed in the frame of the press, and the new one isn't there yet.</summary>
    public void PressToChangePocket(ushort button)
    {
        _frames.ReleaseButtons();
        Write(ChangingPocket, listShown: false);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    /// <summary>The new pocket's list appears, about half a second after the press.</summary>
    public void ShowPocket(int pocket)
    {
        _frames.ReleaseButtons();
        _pocket = pocket;
        _selected = Math.Min(1, _pockets[pocket].Count + 1);
        WriteDescriptions();
        Write(ChangingPocket, listShown: false);
        for (var frame = 0; frame < FramesToChangePocket; frame++)
        {
            _frames.Frame();
        }

        Write(ListShown, listShown: true);
        _frames.Frame();
    }

    public void PressA()
    {
        _frames.ReleaseButtons();
        Write(ItemMenu, listShown: false);
        _frames.SetButtons(1, 1, 1);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    public void PressSelect()
    {
        _frames.ReleaseButtons();
        Write(MovingAnItem, listShown: false);
        _frames.SetButtons(ButtonSelect, ButtonSelect, ButtonSelect);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    /// <summary>The list comes back, as after the item's menu, a message or moving an item.</summary>
    public void ListComesBack()
    {
        _frames.ReleaseButtons();
        Write(ListShown, listShown: true);
        _frames.Frame();
    }

    public void SetQuantity(int quantity) => _pockets[_pocket][_selected - 1] = _pockets[_pocket][_selected - 1] with { Quantity = quantity };

    /// <summary>The Bag closes: state 24, and then the game's own state again with the list still in memory.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        Write(Closing, listShown: true);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        _frames.ReleaseButtons();
        IsOnScreen = false;
        Write(0, listShown: true, execState: 3);
        _frames.Frame();
    }

    /// <summary>The Bag opens another screen: a frame with the running screen's data elsewhere.</summary>
    public void GoToAnotherScreen()
    {
        _frames.ReleaseButtons();
        _memory.WriteUInt32(ScreenDataAddress, OtherScreenAddress);
        _frames.Frame();
        _frames.Frame();
    }

    private int ItemNumber(string name)
    {
        if (!_itemNumbers.TryGetValue(name, out var number))
        {
            number = FirstOtherItem + _itemNumbers.Count;
            _itemNumbers[name] = number;
        }

        return number;
    }

    private void WriteDescriptions()
    {
        // The Bag's bank is 7, with entry 94 for the entry that closes it; the items' is 391, by item.
        var descriptions = new string?[FirstHm + 16];
        foreach (var entry in _pockets.SelectMany(pocket => pocket))
        {
            descriptions[entry.Item] = entry.Description;
        }

        var closeBag = new string?[95];
        closeBag[94] = "Cierra la bolsa";
        var banks = new byte[392][];
        for (var bank = 0; bank < banks.Length; bank++)
        {
            banks[bank] = bank switch
            {
                391 => FakeRom.Bank(descriptions),
                7 => FakeRom.Bank(closeBag),
                _ => FakeRom.Bank(new string?[] { "Otro texto" }),
            };
        }

        _rom.SetFile(379, FakeRom.Archive(banks));
    }

    private void Write(uint state, bool listShown, uint execState = 2)
    {
        Fill(ManagerAddress, Filler, ManagerLength);
        _memory.WriteUInt32(FieldSystemPointerAddress, FieldAddress);
        Fill(FieldAddress, Filler, 8);
        _memory.WriteUInt32(FieldAddress + 0x00, ProcessManagerAddress);
        Fill(ProcessManagerAddress, Filler, 8);
        _memory.WriteUInt32(ProcessManagerAddress + 0x04, ManagerAddress);
        var manager = ManagerAddress;
        _memory.WriteUInt32(manager + 0x10, execState);
        _memory.WriteUInt32(manager + 0x14, state);
        _memory.WriteUInt32(manager + 0x18, ContextAddress);
        _memory.WriteUInt32(manager + 0x1C, ControllerAddress);
        _memory.WriteUInt32(ScreenDataAddress, ControllerAddress);

        Fill(ControllerAddress, Filler, ControllerLength);
        _memory.WriteUInt32(ControllerAddress + 0xC4, ContextAddress);
        _memory.WriteUInt32(ControllerAddress + 0xC8, BagAddress);
        _memory.WriteUInt32(ControllerAddress + 0x15C, listShown ? ListAddress : 0);
        _memory.WriteUInt32(ControllerAddress + 0x160, EntriesAddress);

        WriteContext();
        Fill(BagAddress, Filler, BagLength);
        _memory.WriteUInt32(BagAddress + 0x770, (uint)_registered);
        WriteList();
        Tamper?.Invoke(_memory);
    }

    private void WriteContext()
    {
        Fill(ContextAddress, Filler, ContextLength);
        for (var pocket = 0; pocket < PocketNames.Length; pocket++)
        {
            var slot = ContextAddress + 0x04 + (12 * (uint)pocket);
            var items = ItemsAddress + (0x100 * (uint)pocket);
            _memory.WriteUInt32(slot, items);
            _memory.Write(slot + 8, (byte)pocket);
            _memory.Write(slot + 9, (byte)(_pockets[pocket].Count + 3));
            for (var i = 0; i < _pockets[pocket].Count; i++)
            {
                _memory.WriteUInt16(items + (4 * (uint)i), (ushort)_pockets[pocket][i].Item);
                _memory.WriteUInt16(items + (4 * (uint)i) + 2, (ushort)_pockets[pocket][i].Quantity);
            }
        }

        _memory.Write(ContextAddress + 0x64, (byte)_pocket);
        _memory.Write(ContextAddress + 0x65, 0);
    }

    // ListMenu: the options (a pointer) at 0x00, the window (a pointer, inside the controller) at 0x0C,
    // the count (2 bytes) at 0x10, listPos and cursorPos at 0x2C and 0x2E. The list has an empty entry first,
    // the items, the one that closes the Bag, and another empty one; the game leaves the closing entry empty in two pockets.
    private void WriteList()
    {
        var closeText = _pocket is TmsAndHmsPocket or BerriesPocket ? string.Empty : CloseBagText;
        var texts = new List<string> { string.Empty };
        texts.AddRange(_pockets[_pocket].Select(entry => entry.Name));
        texts.Add(closeText);
        texts.Add(string.Empty);
        FakeOptions.Write(_memory, EntriesAddress, FirstEntryTextAddress, texts);

        Fill(ListAddress, Filler, ListLength);
        _memory.WriteUInt32(ListAddress + 0x00, EntriesAddress);
        _memory.WriteUInt32(ListAddress + 0x0C, ControllerAddress + 0x04);
        _memory.WriteUInt16(ListAddress + 0x10, (ushort)texts.Count);
        _memory.WriteUInt16(ListAddress + 0x2C, 0);
        _memory.WriteUInt16(ListAddress + 0x2E, (ushort)_selected);
    }

    private void Fill(uint address, byte value, uint length)
    {
        for (uint offset = 0; offset < length; offset++)
        {
            _memory.Write(address + offset, value);
        }
    }

    private sealed record Entry(string Name, int Item, int Quantity, string Description);
}
