using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game writing text boxes, as far as the tool can tell from its memory: a
/// text printer in the first slot, the text it is writing, and the pressed buttons.
/// Addresses, offsets and character codes are plain numbers here on purpose, as
/// for the header: a wrong one in the core must not hide behind a shared constant.
/// Every change calls the tool once, as one emulated frame.
/// </summary>
public sealed class TextBoxGame
{
    // The Spanish Platinum's addresses (plan core/st-07, section 1).
    private const uint SlotsAddress = 0x021C06E0;
    private const uint PressedButtonsAddress = 0x021BF8C4;

    // Where this fake puts its structures, inside main RAM.
    private const uint TaskAddress = 0x02100000;
    private const uint PrinterAddress = 0x02101000;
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

    private readonly FakeMemory _memory;
    private readonly ToolSession _tool;
    private readonly List<ushort> _text = new();
    private bool _open;
    private uint _textAddress = SecondTextAddress;
    private int _stopIndex;
    private int _pointer;
    private byte _state;
    private ushort _buttons;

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

    public void CloseTextBox()
    {
        _open = false;
        Changed();
    }

    public void OpenNewTextBox(IReadOnlyList<ushort> page, int written)
    {
        OpenTextBox();
        StartPage(page, written);
    }

    public void PressA() => Press(ButtonA);

    public void PressB() => Press(ButtonB);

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

    private void Press(ushort button)
    {
        if (_buttons != 0)
        {
            _buttons = 0;
            Changed();
        }

        _buttons = button;
        Changed();
    }

    private void OpenTextBox()
    {
        _open = true;
        _text.Clear();
        _textAddress = _textAddress == FirstTextAddress ? SecondTextAddress : FirstTextAddress;
    }

    private void Changed()
    {
        Write();
        _tool.Game!.AfterFrame();
    }

    private void Write()
    {
        WriteUInt16(PressedButtonsAddress, _buttons);
        for (uint slot = 0; slot < 8; slot++)
        {
            WriteUInt32(SlotsAddress + 4 * slot, slot == 0 && _open ? TaskAddress : 0);
        }

        if (!_open)
        {
            return;
        }

        WriteUInt32(TaskAddress + 0x10, PrinterAddress);
        WriteUInt32(PrinterAddress + 0x00, _textAddress + 8 + 2 * (uint)_pointer);
        _memory.Write(PrinterAddress + 0x28, _state);
        _memory.Write(PrinterAddress + 0x2C, 0);

        for (uint offset = 1; offset <= ZerosBeforeText; offset++)
        {
            _memory.Write(_textAddress - offset, 0);
        }

        WriteUInt16(_textAddress + 0, 1024);
        WriteUInt16(_textAddress + 2, (ushort)_text.Count);
        WriteUInt16(_textAddress + 4, Integrity1);
        WriteUInt16(_textAddress + 6, Integrity2);
        for (var i = 0; i < _text.Count; i++)
        {
            WriteUInt16(_textAddress + 8 + 2 * (uint)i, _text[i]);
        }

        WriteUInt16(_textAddress + 8 + 2 * (uint)_text.Count, Terminator);
    }

    private void WriteUInt16(uint address, ushort value)
    {
        _memory.Write(address, (byte)(value & 0xFF));
        _memory.Write(address + 1, (byte)(value >> 8));
    }

    private void WriteUInt32(uint address, uint value)
    {
        WriteUInt16(address, (ushort)(value & 0xFFFF));
        WriteUInt16(address + 2, (ushort)(value >> 16));
    }
}
