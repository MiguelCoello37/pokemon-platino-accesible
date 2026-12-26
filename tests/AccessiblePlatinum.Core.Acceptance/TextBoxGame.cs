using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game writing text boxes, as far as the tool can tell from its memory: a
/// text printer in the first slot, the text it is writing, and the text box's
/// cells on its layer's tilemap.
/// Addresses, offsets and character codes are plain numbers here on purpose, as
/// for the header: a wrong one in the core must not hide behind a shared constant.
/// Every change is one emulated frame of the game's frames, with the buttons.
/// </summary>
public sealed class TextBoxGame
{
    // The Spanish Platinum's address (plan core/st-07, section 1).
    private const uint SlotsAddress = 0x021C06E0;

    private const int ZerosBeforeText = 4096;
    private const uint StructureLength = 0x1000;
    private const uint TextRoom = ZerosBeforeText + 0x1000;

    private const ushort Integrity1 = 0xD2EC;
    private const ushort Integrity2 = 0xB6F8;
    private const ushort WaitClear = 0x25BC;
    private const ushort NewLine = 0xE000;
    private const ushort Terminator = 0xFFFF;
    private const ushort FormatMarker = 0xFFFE;
    private const ushort PauseType = 0x0201;
    private const ushort SymbolSpeechCantSay = 0x01D1;

    private const byte StateWriting = 0;
    private const byte StateWaiting = 1;

    // Rowan's text box in the user's ROM (plan core/st-08, section 1): left 2, top 19,
    // 27 cells wide, 4 high, palette 6, first tile 0x36D. Its layer is 0 there; 3
    // here, so a wrong layer size can't read the right bytes by chance.
    private const byte Layer = 3;
    private const byte LayerFiller = 0xFF;
    private const byte Left = 2;
    private const byte Top = 19;
    private const byte Width = 27;
    private const byte Height = 4;
    private const byte Palette = 6;
    private const ushort BaseTile = 0x36D;

    private readonly FakeMemory _memory;
    private readonly GameFrames _frames;
    private readonly uint _taskAddress;
    private readonly uint _printerAddress;
    private readonly uint _bgConfigAddress;
    private readonly uint _tilemapAddress;
    private readonly List<ushort> _text = new();
    private bool _open;
    private bool _windowWiped;
    private bool _boxDrawn;
    private bool _everDrawn;
    private bool _tilemapFreed;
    private uint _textAddress;
    private uint _otherTextAddress;
    private int _stopIndex;
    private int _pointer;
    private byte _state;

    /// <summary>The game's window the text prints into, for the fakes of other screens that share it.</summary>
    internal uint WindowAddress { get; }

    public TextBoxGame(FakeMemory memory, GameFrames frames)
    {
        _memory = memory;
        _frames = frames;

        _taskAddress = memory.Allocate(StructureLength);
        _printerAddress = memory.Allocate(StructureLength);
        WindowAddress = memory.Allocate(StructureLength);
        _bgConfigAddress = memory.Allocate(StructureLength);
        _tilemapAddress = memory.Allocate(StructureLength);
        _textAddress = memory.Allocate(TextRoom) + ZerosBeforeText;
        _otherTextAddress = memory.Allocate(TextRoom) + ZerosBeforeText;
        _frames.Writing += Write;
    }

    /// <summary>The characters of a page: the lines joined by line breaks.</summary>
    public static IReadOnlyList<ushort> Page(params string[] lines)
    {
        var characters = new List<ushort>();
        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0)
            {
                characters.Add(NewLine);
            }

            characters.AddRange(lines[i].Select(Code));
        }

        return characters;
    }

    /// <summary>A page with a symbol that speech can't say after the first `before` characters of the text.</summary>
    public static IReadOnlyList<ushort> PageWithSymbol(string text, string before)
    {
        var characters = Page(text).ToList();
        characters.Insert(before.Length, SymbolSpeechCantSay);
        return characters;
    }

    public static IReadOnlyList<ushort> OnlyASymbol() => new[] { SymbolSpeechCantSay };

    /// <summary>A page with a timed pause (a format code whose parameter looks like a letter) after `before`.</summary>
    public static IReadOnlyList<ushort> PageWithPause(string text, string before)
    {
        var characters = Page(text).ToList();
        characters.InsertRange(before.Length, new[] { FormatMarker, PauseType, (ushort)1, Code('a') });
        return characters;
    }

    /// <summary>The game starts writing a page, with `written` of its characters on screen.</summary>
    public void StartPage(IReadOnlyList<ushort> page, int written)
    {
        if (!_open)
        {
            OpenTextBox();
        }

        var start = _text.Count;
        _text.AddRange(page);
        _stopIndex = _text.Count;
        _text.Add(WaitClear);
        _pointer = start + written;
        _state = StateWriting;
        Changed();
    }

    public void FinishWriting()
    {
        _pointer = _stopIndex;
        _state = StateWriting;
        Changed();
    }

    /// <summary>The game waits for A: its pointer is already past the stop.</summary>
    public void WaitForA()
    {
        _pointer = _stopIndex + 1;
        _state = StateWaiting;
        Changed();
    }

    /// <summary>The text printer ends and the text box stays drawn, as in a battle between a text and the next one.</summary>
    public void EndPrinterKeepingTheBox()
    {
        _open = false;
        Changed();
    }

    /// <summary>The text printer ends and the text box is erased: its cells are filled with 0.</summary>
    public void CloseTextBox()
    {
        _open = false;
        _boxDrawn = false;
        Changed();
    }

    public void OpenNewTextBox(IReadOnlyList<ushort> page, int written)
    {
        OpenTextBox();
        StartPage(page, written);
    }

    /// <summary>
    /// After a "wait, clear", the page stays on screen under a menu:
    /// one frame with the pointer at the text's end, still writing; then the text
    /// printer ends, its window is wiped and the cells stay.
    /// </summary>
    public void KeepPageOnScreenUnderAMenu()
    {
        _pointer = _text.Count;
        _state = StateWriting;
        Changed();

        _open = false;
        _windowWiped = true;
        Changed();
    }

    /// <summary>The game leaves for another screen: the layer's tilemap is freed, its old cells left where they were.</summary>
    public void GoToAnotherScreen()
    {
        _tilemapFreed = true;
        Changed();
    }

    /// <summary>A text box is drawn in the same place with no text printer.</summary>
    public void OpenEmptyTextBox()
    {
        DrawTextBox();
        Changed();
    }

    public void PressA() => _frames.Press(Pad.A);

    public void PressB() => _frames.Press(Pad.B);

    /// <summary>Whether a text printer is writing, or waiting, in the text box.</summary>
    public bool IsWriting => _open;

    private static ushort Code(char letter) => letter switch
    {
        >= '0' and <= '9' => (ushort)(0x0121 + letter - '0'),
        >= 'A' and <= 'Z' => (ushort)(0x012B + letter - 'A'),
        >= 'a' and <= 'z' => (ushort)(0x0145 + letter - 'a'),
        >= 'À' and <= 'ÿ' => (ushort)(0x015F + letter - 'À'),
        ' ' => 0x01DE,
        '¡' => 0x01A9,
        '¿' => 0x01AA,
        '!' => 0x01AB,
        '?' => 0x01AC,
        ',' => 0x01AD,
        '.' => 0x01AE,
        '…' => 0x01AF,
        '♂' => 0x01BB,
        '♀' => 0x01BC,
        '-' => 0x01BE,
        '+' => 0x01BD,
        ':' => 0x01C4,
        _ => throw new ArgumentException($"The test has no code for '{letter}'"),
    };

    private void OpenTextBox()
    {
        _open = true;
        _windowWiped = false;
        DrawTextBox();
        _text.Clear();
        (_textAddress, _otherTextAddress) = (_otherTextAddress, _textAddress);
    }

    private void DrawTextBox()
    {
        _boxDrawn = true;
        _everDrawn = true;
        _tilemapFreed = false;
    }

    private void Changed() => _frames.Frame();

    private void Write()
    {
        for (uint slot = 0; slot < 8; slot++)
        {
            _memory.WriteUInt32(SlotsAddress + 4 * slot, slot == 0 && _open ? _taskAddress : 0);
        }

        if (_everDrawn)
        {
            WriteWindow();
            WriteLayer();
        }

        if (!_open)
        {
            return;
        }

        _memory.WriteUInt32(_taskAddress + 0x10, _printerAddress);
        _memory.WriteUInt32(_printerAddress + 0x00, _textAddress + 8 + 2 * (uint)_pointer);
        _memory.WriteUInt32(_printerAddress + 0x04, WindowAddress);
        _memory.Write(_printerAddress + 0x28, _state);
        _memory.Write(_printerAddress + 0x2C, 0);

        for (uint offset = 1; offset <= ZerosBeforeText; offset++)
        {
            _memory.Write(_textAddress - offset, 0);
        }

        _memory.WriteUInt16(_textAddress + 0, 1024);
        _memory.WriteUInt16(_textAddress + 2, (ushort)_text.Count);
        _memory.WriteUInt16(_textAddress + 4, Integrity1);
        _memory.WriteUInt16(_textAddress + 6, Integrity2);
        for (var i = 0; i < _text.Count; i++)
        {
            _memory.WriteUInt16(_textAddress + 8 + 2 * (uint)i, _text[i]);
        }

        _memory.WriteUInt16(_textAddress + 8 + 2 * (uint)_text.Count, Terminator);
    }

    // Window: the BgConfig pointer, the layer, left, top, width, height, palette, then the first tile.
    private void WriteWindow()
    {
        var fields = new byte[] { Layer, Left, Top, Width, Height, Palette };
        _memory.WriteUInt32(WindowAddress + 0x00, _windowWiped ? 0 : _bgConfigAddress);
        for (uint i = 0; i < fields.Length; i++)
        {
            _memory.Write(WindowAddress + 0x04 + i, _windowWiped ? (byte)0 : fields[i]);
        }

        _memory.WriteUInt16(WindowAddress + 0x0A, _windowWiped ? (ushort)0 : BaseTile);
    }

    // BgConfig: 8 layers from 0x08, 0x2C bytes each: the tilemap pointer, and the type (0, plain) at 0x14.
    // A cell of the tilemap: tile + (palette << 12), 2 bytes, at 2 * (32 * top + left). A freed tilemap keeps its old bytes.
    private void WriteLayer()
    {
        var layer = _bgConfigAddress + 0x08 + 0x2Cu * Layer;
        // The other fields aren't zero, so a wrong offset for the type doesn't read a plain layer by chance.
        for (uint offset = 0; offset < 0x2C; offset++)
        {
            _memory.Write(layer + offset, LayerFiller);
        }

        _memory.Write(layer + 0x14, 0);
        _memory.WriteUInt32(layer + 0x00, _tilemapFreed ? 0 : _tilemapAddress);
        if (_tilemapFreed)
        {
            return;
        }

        for (uint row = 0; row < Height; row++)
        {
            for (uint column = 0; column < Width; column++)
            {
                var cell = _boxDrawn ? (ushort)((BaseTile + row * Width + column) | (Palette << 12)) : (ushort)0;
                _memory.WriteUInt16(_tilemapAddress + 2 * (32 * (Top + row) + Left + column), cell);
            }
        }
    }
}
