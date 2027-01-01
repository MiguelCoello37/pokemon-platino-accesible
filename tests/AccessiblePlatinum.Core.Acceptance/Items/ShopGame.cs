using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A shop of the overworld, as far as the tool can tell from its memory: the overworld's structure,
/// its running task, the shop's `ShopMenu` with the clerk's menu, the list of items on sale and the
/// trainer's money. The cartridge holds each item's price and description. Plain numbers, as in every
/// fake (plan core/st-48, section 5).
/// </summary>
public sealed class ShopGame : IMenuGame
{
    private const uint ScreenLength = 0x48;
    private const uint TaskLength = 0x1C;
    private const uint ShopMenuLength = 0x250;
    private const uint MenuLength = 0x18;
    private const uint ListLength = 0x30;
    private const uint OptionsLength = 0x1000;
    private const uint BgConfigLength = 0x1000;
    private const uint TrainerLength = 0x20;

    // The shop's states (docs/implementation/shop-menu.md).
    private const byte BuyingState = 5;
    private const byte ClerkMenuState = 1;
    private const byte ToListState = 3;
    private const byte ListState = 4;
    private const byte LeavingListState = 12;

    private const uint LeaveValue = 0xFFFFFFFE;

    private const int TextsFile = 379;
    private const int DescriptionsBank = 391;
    private const int ItemDataFile = 377;
    private const int ItemDataLength = 34;
    private const int FirstTm = 328;
    private const int FirstItem = 16;

    private static readonly string[] ClerkOptions = { "Comprar", "Vender", "Salir" };

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private readonly uint _overworldAddress;
    private readonly uint _taskAddress;
    private readonly uint _shopAddress;
    private readonly uint _menuAddress;
    private readonly uint _listAddress;
    private readonly uint _clerkOptionsAddress;
    private readonly uint _itemOptionsAddress;
    private readonly uint _bgConfigAddress;
    private readonly uint _trainerAddress;
    private readonly List<Item> _items = new();
    private string _leaveText = "Salir";
    private int _money;
    private int _clerkSelected;
    private int _selected;
    private byte _state;

    public ShopGame(FakeMemory memory, FakeRom rom, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _rom = rom;
        _game = game;
        _frames = frames;
        _overworldAddress = memory.Allocate(ScreenLength);
        _taskAddress = memory.Allocate(TaskLength);
        _shopAddress = memory.Allocate(ShopMenuLength);
        _menuAddress = memory.Allocate(MenuLength);
        _listAddress = memory.Allocate(ListLength);
        _clerkOptionsAddress = memory.Allocate(OptionsLength);
        _itemOptionsAddress = memory.Allocate(OptionsLength);
        _bgConfigAddress = memory.Allocate(BgConfigLength);
        _trainerAddress = memory.Allocate(TrainerLength);
    }

    /// <summary>Changes the game's memory after each frame is written, for a test of what the game may hold that the scenarios don't show.</summary>
    public Action<FakeMemory>? Tamper { get; set; }

    internal uint ShopAddress => _shopAddress;

    internal uint ListAddress => _listAddress;

    public bool IsOnScreen => _state is ClerkMenuState or ListState;

    public string? Selected => _state == ClerkMenuState ? ClerkOptions[_clerkSelected] : null;

    public int Money
    {
        set => _money = value;
    }

    public void ClearItems() => _items.Clear();

    public void AddItem(string name, int price, string description) =>
        _items.Add(new Item(name, FirstItem + _items.Count, price, description));

    /// <summary>An item under a number of the game's, for those the data has a gap at.</summary>
    public void AddItemNumbered(int number, string name, int price) =>
        _items.Add(new Item(name, number, price, string.Empty));

    public void AddTm(int number, string move, int price) =>
        _items.Add(new Item(move, FirstTm + number - 1, price, string.Empty));

    public void Appear(string? selected, bool keepPage)
    {
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        _clerkSelected = ClerkIndex(MenuAppearance.RequireOption(selected, keepPage, "clerk's menu"));
        _frames.ReleaseButtons();
        Show(ClerkMenuState);
    }

    public void Press(ushort button, string selected)
    {
        _frames.ReleaseButtons();
        _clerkSelected = ClerkIndex(selected);
        Write(ClerkMenuState);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    public void Close(ushort button) => Leave(button, ToListState);

    public void ShowList(string selected) => ShowList(IndexOfItem(selected));

    public void ShowListOnTheTm() => ShowList(_items.FindIndex(item => item.Number >= FirstTm));

    public void PressInList(ushort button, string selected) => PressInList(button, IndexOfItem(selected));

    public void PressInListAndStay(ushort button) => PressInList(button, _selected);

    public void PressToTheLeaveEntry(ushort button, string text)
    {
        _leaveText = text;
        PressInList(button, _items.Count);
    }

    public void CloseList() => Leave(Pad.B, LeavingListState);

    /// <summary>The player takes an item of the list: the game asks how many.</summary>
    public void ChooseToBuy() => Leave(Pad.A, BuyingState);

    private void ShowList(int selected)
    {
        _selected = selected;
        _frames.ReleaseButtons();
        Show(ListState);
    }

    private void PressInList(ushort button, int selected)
    {
        _frames.ReleaseButtons();
        _selected = selected;
        Write(ListState);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    private void Leave(ushort button, byte state)
    {
        _frames.ReleaseButtons();
        Write(state);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    private void Show(byte state)
    {
        Write(state);
        _frames.Frame();
    }

    private int ClerkIndex(string option) =>
        Array.IndexOf(ClerkOptions, option) is var index and >= 0 ? index : throw new ArgumentException($"The clerk's menu has no \"{option}\"");

    private int IndexOfItem(string name) =>
        _items.FindIndex(item => item.Name == name) is var index and >= 0 ? index : throw new ArgumentException($"The shop doesn't sell \"{name}\"");

    private void WriteRom()
    {
        var members = Enumerable.Range(0, _items.Max(item => MemberOf(item.Number)) + 1).Select(_ => new byte[ItemDataLength]).ToArray();
        foreach (var item in _items)
        {
            members[MemberOf(item.Number)][0] = (byte)(item.Price & 0xFF);
            members[MemberOf(item.Number)][1] = (byte)(item.Price >> 8);
            _rom.AddText(TextsFile, DescriptionsBank, item.Number, item.Description);
        }

        _rom.SetFile(ItemDataFile, FakeRom.Archive(members));
    }

    // Items 113 to 134 have no data: the members after them are 22 behind their item.
    private static int MemberOf(int item) => item <= 112 ? item : item - 22;

    private void Write(byte state)
    {
        _state = state;
        WriteRom();

        _memory.Fill(_overworldAddress, ScreenLength);
        _memory.WriteUInt32(_overworldAddress + 0x08, _bgConfigAddress);
        _memory.WriteUInt32(_overworldAddress + 0x10, _taskAddress);
        _memory.Fill(_taskAddress, TaskLength);
        _memory.WriteUInt32(_taskAddress + 0x0C, _shopAddress);
        _memory.WriteUInt32(_taskAddress + 0x18, _overworldAddress);

        FakeOptions.Write(_memory, _clerkOptionsAddress, ClerkOptions);
        WriteItemList();
        WriteMenu();

        var window = _shopAddress + 0x08;
        _memory.Fill(_shopAddress, ShopMenuLength);
        _memory.WriteUInt32(_shopAddress + 0x000, _bgConfigAddress);
        _memory.WriteUInt32(window, _bgConfigAddress);
        _memory.WriteUInt32(_shopAddress + 0x078, _listAddress);
        _memory.WriteUInt32(_shopAddress + 0x080, _menuAddress);
        _memory.WriteUInt32(_shopAddress + 0x20C, _trainerAddress);
        _memory.Write(_shopAddress + 0x230, (byte)_items.Count);
        _memory.Write(_shopAddress + 0x233, _state);
        _memory.Write(_shopAddress + 0x245, 0);

        _memory.Fill(_trainerAddress, TrainerLength);
        _memory.WriteUInt32(_trainerAddress + 0x14, (uint)_money);
        RunningScreen.Show(_memory, _overworldAddress);
        Tamper?.Invoke(_memory);
    }

    private void WriteMenu()
    {
        _memory.Fill(_menuAddress, MenuLength);
        _memory.WriteUInt32(_menuAddress + 0x00, _clerkOptionsAddress);
        _memory.WriteUInt32(_menuAddress + 0x04, _shopAddress + 0x08);
        _memory.Write(_menuAddress + 0x09, 1);
        _memory.Write(_menuAddress + 0x0A, (byte)ClerkOptions.Length);
        _memory.Write(_menuAddress + 0x15, (byte)_clerkSelected);
    }

    // The items and the entry that leaves; each option's value is its item.
    private void WriteItemList()
    {
        FakeOptions.Write(_memory, _itemOptionsAddress, _items.Select(item => item.Name).Append(_leaveText).ToList());
        for (var i = 0; i <= _items.Count; i++)
        {
            _memory.WriteUInt32(_itemOptionsAddress + (8 * (uint)i) + 4, i < _items.Count ? (uint)_items[i].Number : LeaveValue);
        }

        _memory.Fill(_listAddress, ListLength);
        _memory.WriteUInt32(_listAddress + 0x00, _itemOptionsAddress);
        _memory.WriteUInt32(_listAddress + 0x0C, _shopAddress + 0x08);
        _memory.WriteUInt16(_listAddress + 0x10, (ushort)(_items.Count + 1));
        _memory.WriteUInt16(_listAddress + 0x2C, 0);
        _memory.WriteUInt16(_listAddress + 0x2E, (ushort)_selected);
    }

    private sealed record Item(string Name, int Number, int Price, string Description);
}
