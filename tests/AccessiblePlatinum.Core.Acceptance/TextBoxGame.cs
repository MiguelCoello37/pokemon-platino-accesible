using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game writing text boxes, as far as the tool can tell from its memory: a
/// text printer in the first slot, the text it is writing, the pressed buttons,
/// and the text box's cells on its layer's tilemap.
/// Addresses, offsets and character codes are plain numbers here on purpose, as
/// for the header: a wrong one in the core must not hide behind a shared constant.
/// Every change calls the tool once, as one emulated frame.
/// </summary>
public sealed class TextBoxGame
{
    // The Spanish Platinum's addresses (plan core/st-07, section 1). gSystem is at
    // 0x021BF87C: its held, pressed and repeated buttons are at 0x44, 0x48 and 0x4C (plan core/st-09).
    private const uint SlotsAddress = 0x021C06E0;
    private const uint HeldButtonsAddress = 0x021BF8C0;
    private const uint PressedButtonsAddress = 0x021BF8C4;
    private const uint RepeatedButtonsAddress = 0x021BF8C8;

    // Where this fake puts its structures, inside main RAM.
    private const uint TaskAddress = 0x02100000;
    private const uint PrinterAddress = 0x02101000;
    private const uint WindowAddress = 0x02102000;
    private const uint BgConfigAddress = 0x02103000;
    private const uint TilemapAddress = 0x02104000;
    private const uint FirstTextAddress = 0x02200000;
    private const uint SecondTextAddress = 0x02300000;
    private const int ZerosBeforeText = 4096;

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
    private const ushort ButtonA = 1;
    private const ushort ButtonB = 2;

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
    private readonly ToolSession _tool;
    private readonly List<ushort> _text = new();
    private bool _open;
    private bool _windowWiped;
    private bool _boxDrawn;
    private bool _everDrawn;
    private bool _tilemapFreed;
    private uint _textAddress = SecondTextAddress;
    private int _stopIndex;
    private int _pointer;
    private byte _state;
    private ushort _buttons;
    private ushort _heldButtons;
    private ushort _repeatedButtons;

    public TextBoxGame(FakeMemory memory, ToolSession tool)
    {
        _memory = memory;
        _tool = tool;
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

    /// <summary>Called in the frame a button goes down, before the tool looks at it: the game reacts in that same frame.</summary>
    public event System.Action? ButtonGoesDown;

    public void PressA() => Press(ButtonA);

    public void PressB() => Press(ButtonB);

    /// <summary>Whether a text printer is writing, or waiting, in the text box.</summary>
    public bool IsWriting => _open;

    /// <summary>Whether any button is down in the last frame.</summary>
    public bool AnyButtonDown => (_buttons | _heldButtons | _repeatedButtons) != 0;

    /// <summary>
    /// The buttons of the next frame: those that went down in it, those held, and
    /// those the game repeats while held. No frame passes.
    /// </summary>
    public void SetButtons(ushort pressed, ushort held, ushort repeated)
    {
        _buttons = pressed;
        _heldButtons = held;
        _repeatedButtons = repeated;
    }

    /// <summary>One emulated frame, with whatever else the test wrote in the memory.</summary>
    public void Frame() => Changed();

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
        _ => throw new ArgumentException($"The test has no code for '{letter}'"),
    };

    /// <summary>A button goes down, in a frame of its own; a frame with every button up goes first, if one was down.</summary>
    public void Press(ushort button)
    {
        if (AnyButtonDown)
        {
            SetButtons(0, 0, 0);
            Changed();
        }

        SetButtons(button, button, button);
        ButtonGoesDown?.Invoke();
        Changed();
    }

    private void OpenTextBox()
    {
        _open = true;
        _windowWiped = false;
        DrawTextBox();
        _text.Clear();
        _textAddress = _textAddress == FirstTextAddress ? SecondTextAddress : FirstTextAddress;
    }

    private void DrawTextBox()
    {
        _boxDrawn = true;
        _everDrawn = true;
        _tilemapFreed = false;
    }

    private void Changed()
    {
        Write();
        _tool.Game!.AfterFrame();
    }

    private void Write()
    {
        _memory.WriteUInt32(HeldButtonsAddress, _heldButtons);
        _memory.WriteUInt32(PressedButtonsAddress, _buttons);
        _memory.WriteUInt32(RepeatedButtonsAddress, _repeatedButtons);
        for (uint slot = 0; slot < 8; slot++)
        {
            _memory.WriteUInt32(SlotsAddress + 4 * slot, slot == 0 && _open ? TaskAddress : 0);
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

        _memory.WriteUInt32(TaskAddress + 0x10, PrinterAddress);
        _memory.WriteUInt32(PrinterAddress + 0x00, _textAddress + 8 + 2 * (uint)_pointer);
        _memory.WriteUInt32(PrinterAddress + 0x04, WindowAddress);
        _memory.Write(PrinterAddress + 0x28, _state);
        _memory.Write(PrinterAddress + 0x2C, 0);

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
        _memory.WriteUInt32(WindowAddress + 0x00, _windowWiped ? 0 : BgConfigAddress);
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
        var layer = BgConfigAddress + 0x08 + 0x2Cu * Layer;
        // The other fields aren't zero, so a wrong offset for the type doesn't read a plain layer by chance.
        for (uint offset = 0; offset < 0x2C; offset++)
        {
            _memory.Write(layer + offset, LayerFiller);
        }

        _memory.Write(layer + 0x14, 0);
        _memory.WriteUInt32(layer + 0x00, _tilemapFreed ? 0 : TilemapAddress);
        if (_tilemapFreed)
        {
            return;
        }

        for (uint row = 0; row < Height; row++)
        {
            for (uint column = 0; column < Width; column++)
            {
                var cell = _boxDrawn ? (ushort)((BaseTile + row * Width + column) | (Palette << 12)) : (ushort)0;
                _memory.WriteUInt16(TilemapAddress + 2 * (32 * (Top + row) + Left + column), cell);
            }
        }
    }
}
