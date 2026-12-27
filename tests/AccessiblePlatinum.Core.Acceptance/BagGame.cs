using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game opens the Bag for.</summary>
public enum BagPurpose
{
    StartMenu,
    GiveToTheTeam,
    GiveToThePc,
    Plant,
    CookPoffins,
}

/// <summary>
/// The Bag as the game keeps it, as far as the tool can tell from its memory:
/// the `FieldSystem` the game points to, its process manager and the child that runs the Bag (or
/// the PC's or the Poffins' application, which runs it from its own data), the
/// controller, the context with its eight pockets, the items and the list with its entries. The
/// states are the ones the trace of the player's game saw. The items are invented, and their
/// descriptions go in the cartridge. Plain numbers, as in every fake (plan core/st-27, section 5).
/// </summary>
public sealed class BagGame : IMenuGame
{
    /// <summary>Where the game keeps its Bag manager, context and list, for the tests that tamper with them.</summary>
    internal uint ManagerAddress => _managerAddress;

    /// <summary>The manager of the PC's or the Poffins' application, which runs the Bag from its data.</summary>
    internal uint HostManagerAddress => _hostManagerAddress;

    internal uint ContextAddress => _contextAddress;

    internal uint ListAddress => _listAddress;

    /// <summary>What <see cref="Selected"/> is when the entry that closes the Bag is.</summary>
    public const string CloseEntry = "<the entry that closes the Bag>";

    private const uint FieldSystemPointerAddress = 0x021C09DC;

    private const uint ManagerLength = 0x20;
    private const uint ControllerLength = 0x170;
    private const uint ContextLength = 0x70;
    private const uint BagLength = 0x780;
    private const uint ListLength = 0x30;

    // The Bag's states, as traced (plan core/st-27, section 1).
    private const uint ListAppearing = 0;
    private const uint ListShown = 1;
    private const uint ChangingPocket = 2;
    private const uint MovingAnItem = 3;
    private const uint ItemMenu = 4;
    private const uint Refusal = 15;
    private const uint Closing = 24;
    private const int FramesToChangePocket = 26;

    // Items are numbered as the game does: the TMs from 328, the HMs from 420, the berries from 149.
    private const int FirstTm = 328;
    private const int FirstHm = 420;
    private const int TextsFile = 379;
    private const int BagBank = 7;
    private const int CloseBagEntry = 94;
    private const int ItemDescriptionsBank = 391;
    private const int FirstBerry = 149;
    private const int FirstOtherItem = 16;
    private const int TmsAndHmsPocket = 3;
    private const int BerriesPocket = 4;
    private const string CloseBagText = "CERRAR BOLSA";

    private static readonly string[] PocketNames =
    {
        "Objetos", "Botiquín", "Poké Balls", "MT y MO", "Bayas", "Cartas", "Objetos de batalla", "Objetos clave",
    };

    // What each purpose writes: the context's mode, the state that shows the list, the pockets in the context's slots
    // and, when another application runs the Bag, where its data points to the Bag's manager (plan core/st-86, section 1).
    private static readonly Dictionary<BagPurpose, Opening> Openings = new()
    {
        [BagPurpose.StartMenu] = new(0, ListShown, new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, null),
        [BagPurpose.GiveToTheTeam] = new(1, 14, new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, null),
        [BagPurpose.GiveToThePc] = new(1, 14, new[] { 0, 1, 2, 3, 4, 6, 7 }, 0x210),
        [BagPurpose.Plant] = new(3, 23, new[] { BerriesPocket }, null),
        [BagPurpose.CookPoffins] = new(4, ListShown, new[] { BerriesPocket }, 0x1C),
    };

    private const uint HostLength = 0x300;
    private const uint ItemsLength = 0x1000;
    private const uint EntriesLength = 0x1000;
    private const uint OtherScreenLength = 0x1000;

    private readonly FakeMemory _memory;
    private readonly uint _processManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _controllerAddress;
    private readonly uint _contextAddress;
    private readonly uint _bagAddress;
    private readonly uint _itemsAddress;
    private readonly uint _listAddress;
    private readonly uint _entriesAddress;
    private readonly uint _otherScreenAddress;
    private readonly uint _hostManagerAddress;
    private readonly uint _hostAddress;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly FieldSystem _field;
    private readonly SaveData _save;
    private Opening _opening = Openings[BagPurpose.StartMenu];
    private readonly List<Entry>[] _pockets = Enumerable.Range(0, PocketNames.Length).Select(_ => new List<Entry>()).ToArray();
    private readonly Dictionary<string, int> _itemNumbers = new();
    private int _registered;
    private int _pocket;
    private int _selected;

    public BagGame(FakeMemory memory, FakeRom rom, GameFrames frames, FieldSystem field, SaveData save)
    {
        _memory = memory;
        _field = field;
        _save = save;
        _hostManagerAddress = memory.Allocate(ManagerLength);
        _hostAddress = memory.Allocate(HostLength);
        _processManagerAddress = memory.Allocate(8);
        _managerAddress = memory.Allocate(ManagerLength);
        _controllerAddress = memory.Allocate(ControllerLength);
        _contextAddress = memory.Allocate(ContextLength);
        _bagAddress = memory.Allocate(BagLength);
        _itemsAddress = memory.Allocate(ItemsLength);
        _listAddress = memory.Allocate(ListLength);
        _entriesAddress = memory.Allocate(EntriesLength);
        _otherScreenAddress = memory.Allocate(OtherScreenLength);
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

    public void Appear(string? selected, bool keepPage) =>
        Appear(_pocket, IndexOf(MenuAppearance.RequireOption(selected, keepPage, "Bag")));

    public void Press(ushort button, string selected) => Press(button, IndexOf(selected));

    public int IndexOf(string option) => IndexOf(_pocket, option);

    public int IndexOf(int pocket, string option) => option == CloseEntry
        ? _pockets[pocket].Count + 1
        : _pockets[pocket].FindIndex(entry => entry.Name == option) is var index and >= 0
            ? index + 1
            : throw new ArgumentException($"\"{option}\" isn't an entry of the pocket");

    public int IndexOfItem(int item) => IndexOfItem(_pocket, item);

    public int IndexOfItem(int pocket, int item) => _pockets[pocket].FindIndex(entry => entry.Item == item) + 1;

    /// <summary>The Bag opens for that, on a pocket, with its first entry selected unless another is given.</summary>
    public void OpenFor(BagPurpose purpose, int pocket, int? selected)
    {
        _opening = Openings[purpose];
        Appear(pocket, selected);
    }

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
        Write(_opening.ListState, listShown: true);
        _frames.Frame();
    }

    /// <summary>A button goes down, and the selection is `selected` in the same frame, as the game does.</summary>
    public void Press(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        Write(_opening.ListState, listShown: true);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    /// <summary>A button goes down and neither the selection nor the pocket changes.</summary>
    public void PressAndStay(ushort button) => Press(button, _selected);

    /// <summary>
    /// A on an item that can't be held: the refusal's state with the list still in memory. It writes no frame: the
    /// message the game writes from that same frame does.
    /// </summary>
    public void Refuse()
    {
        _frames.ReleaseButtons();
        Write(Refusal, listShown: true);
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
    }

    /// <summary>A closes the refusal's message. It writes no frame: the text box that closes does.</summary>
    public void CloseRefusal()
    {
        _frames.ReleaseButtons();
        Write(_opening.ListState, listShown: true);
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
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

        Write(_opening.ListState, listShown: true);
        _frames.Frame();
    }

    public void PressA()
    {
        _frames.ReleaseButtons();
        Write(ItemMenu, listShown: false);
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    public void PressSelect()
    {
        _frames.ReleaseButtons();
        Write(MovingAnItem, listShown: false);
        _frames.SetButtons(Pad.Select, Pad.Select, Pad.Select);
        _frames.Frame();
        _frames.ReleaseButtons();
    }

    /// <summary>The list comes back, as after the item's menu, a message or moving an item.</summary>
    public void ListComesBack()
    {
        _frames.ReleaseButtons();
        Write(_opening.ListState, listShown: true);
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
        RunningScreen.Show(_memory, _otherScreenAddress);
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
        // The Bag's own bank has the text of the entry that closes it; the items' bank has their descriptions, by item.
        _rom.AddText(TextsFile, BagBank, CloseBagEntry, "Cierra la bolsa");
        foreach (var entry in _pockets.SelectMany(pocket => pocket))
        {
            _rom.AddText(TextsFile, ItemDescriptionsBank, entry.Item, entry.Description);
        }
    }

    private void Write(uint state, bool listShown, uint execState = 2)
    {
        _memory.Fill(_managerAddress, ManagerLength);
        _memory.WriteUInt32(FieldSystemPointerAddress, _field.Address);
        _memory.WriteUInt32(_field.Address + 0x00, _processManagerAddress);
        _memory.Fill(_processManagerAddress, 8);
        _memory.WriteUInt32(_processManagerAddress + 0x04, _opening.HostOffset is null ? _managerAddress : _hostManagerAddress);
        WriteHost();
        var manager = _managerAddress;
        _memory.WriteUInt32(manager + 0x10, execState);
        _memory.WriteUInt32(manager + 0x14, state);
        _memory.WriteUInt32(manager + 0x18, _contextAddress);
        _memory.WriteUInt32(manager + 0x1C, _controllerAddress);
        RunningScreen.Show(_memory, _controllerAddress);

        _memory.Fill(_controllerAddress, ControllerLength);
        _memory.WriteUInt32(_controllerAddress + 0xC4, _contextAddress);
        _memory.WriteUInt32(_controllerAddress + 0xC8, _bagAddress);
        _memory.WriteUInt32(_controllerAddress + 0x15C, listShown ? _listAddress : 0);
        _memory.WriteUInt32(_controllerAddress + 0x160, _entriesAddress);

        WriteContext();
        _memory.Fill(_bagAddress, BagLength);
        _memory.WriteUInt32(_bagAddress + 0x770, (uint)_registered);
        WriteList();
        Tamper?.Invoke(_memory);
    }

    // The application that runs the Bag from its own data: it runs, its data isn't the running screen's.
    private void WriteHost()
    {
        _memory.Fill(_hostManagerAddress, ManagerLength);
        _memory.WriteUInt32(_hostManagerAddress + 0x10, 2);
        _memory.WriteUInt32(_hostManagerAddress + 0x1C, _hostAddress);
        _memory.Fill(_hostAddress, HostLength);
        if (_opening.HostOffset is { } offset)
        {
            _memory.WriteUInt32(_hostAddress + offset, _managerAddress);
        }
    }

    private void WriteContext()
    {
        // The saved game at 0x00; the slots the Bag doesn't fill are zeros.
        _memory.Fill(_contextAddress, ContextLength);
        _memory.WriteUInt32(_contextAddress, _save.Address);
        for (var index = 0; index < PocketNames.Length; index++)
        {
            var slot = _contextAddress + 0x04 + (12 * (uint)index);
            if (index >= _opening.Pockets.Length)
            {
                for (uint offset = 0; offset < 12; offset++)
                {
                    _memory.Write(slot + offset, 0);
                }

                continue;
            }

            var pocket = _opening.Pockets[index];
            var items = _itemsAddress + (0x100 * (uint)pocket);
            _memory.WriteUInt32(slot, items);
            _memory.Write(slot + 8, (byte)pocket);
            _memory.Write(slot + 9, (byte)(_pockets[pocket].Count + 3));
            for (var i = 0; i < _pockets[pocket].Count; i++)
            {
                _memory.WriteUInt16(items + (4 * (uint)i), (ushort)_pockets[pocket][i].Item);
                _memory.WriteUInt16(items + (4 * (uint)i) + 2, (ushort)_pockets[pocket][i].Quantity);
            }
        }

        _memory.Write(_contextAddress + 0x64, (byte)Array.IndexOf(_opening.Pockets, _pocket));
        _memory.Write(_contextAddress + 0x65, _opening.Mode);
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
        FakeOptions.Write(_memory, _entriesAddress, texts);

        _memory.Fill(_listAddress, ListLength);
        _memory.WriteUInt32(_listAddress + 0x00, _entriesAddress);
        _memory.WriteUInt32(_listAddress + 0x0C, _controllerAddress + 0x04);
        _memory.WriteUInt16(_listAddress + 0x10, (ushort)texts.Count);
        _memory.WriteUInt16(_listAddress + 0x2C, 0);
        _memory.WriteUInt16(_listAddress + 0x2E, (ushort)_selected);
    }

    private sealed record Opening(byte Mode, uint ListState, int[] Pockets, uint? HostOffset);

    private sealed record Entry(string Name, int Item, int Quantity, string Description);
}
