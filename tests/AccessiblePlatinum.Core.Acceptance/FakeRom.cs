using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A synthetic cartridge: its file table, the files a test puts in it, and nothing
/// else. The layouts are the DS cartridge's (GBATEK), the NARC archive's and the
/// text banks' (pret/pokeplatinum, src/message.c), as plain numbers, as in every fake.
/// </summary>
public sealed class FakeRom : IRom
{
    private const int FileTableAddress = 0x200;
    private const int FileTableOffset = 0x48;
    private const ushort BankSeed = 0x6A3B;

    private readonly SortedDictionary<int, byte[]> _files = new();
    private readonly SortedDictionary<int, SortedDictionary<int, SortedDictionary<int, string>>> _texts = new();
    private byte[]? _image;

    public bool Readable { get; set; } = true;

    /// <summary>How many bytes of the cartridge can be read; the rest is cut off.</summary>
    public int? CutAt { get; set; }

    /// <summary>A file written whole; it can't also be made of texts.</summary>
    public void SetFile(int file, byte[] bytes)
    {
        if (_texts.ContainsKey(file))
        {
            throw new InvalidOperationException($"File {file} is made of texts: it can't be set whole too");
        }

        _files[file] = bytes;
        _image = null;
    }

    /// <summary>Adds one text to a file made of texts, beside the others': a bank with none reads as one other text, an entry with none as empty.</summary>
    public void AddText(int file, int bank, int entry, string text)
    {
        if (_files.ContainsKey(file))
        {
            throw new InvalidOperationException($"File {file} was set whole: it can't take texts too");
        }

        if (!_texts.TryGetValue(file, out var banks))
        {
            _texts[file] = banks = new SortedDictionary<int, SortedDictionary<int, string>>();
        }

        if (!banks.TryGetValue(bank, out var entries))
        {
            banks[bank] = entries = new SortedDictionary<int, string>();
        }

        entries[entry] = text;
        _image = null;
    }

    public bool TryReadBytes(uint offset, byte[] bytes)
    {
        var image = _image ??= Build();
        var end = Math.Min(image.Length, CutAt ?? image.Length);
        if (!Readable || offset + (ulong)bytes.Length > (ulong)end)
        {
            return false;
        }

        Array.Copy(image, offset, bytes, 0, bytes.Length);
        return true;
    }

    /// <summary>A NARC archive holding the members in order.</summary>
    public static byte[] Archive(IReadOnlyList<byte[]> members)
    {
        var table = new List<byte>();
        var data = new List<byte>();
        foreach (var member in members)
        {
            table.AddRange(UInt32(data.Count));
            data.AddRange(member);
            table.AddRange(UInt32(data.Count));
        }

        var archive = new List<byte>();
        archive.AddRange(Encoding.ASCII.GetBytes("NARC"));
        archive.AddRange(new byte[] { 0xFE, 0xFF, 0x00, 0x01 });
        archive.AddRange(UInt32(0));
        archive.AddRange(UInt16(0x10));
        archive.AddRange(UInt16(3));

        archive.AddRange(Encoding.ASCII.GetBytes("BTAF"));
        archive.AddRange(UInt32(12 + table.Count));
        archive.AddRange(UInt16(members.Count));
        archive.AddRange(UInt16(0));
        archive.AddRange(table);

        archive.AddRange(Encoding.ASCII.GetBytes("BTNF"));
        archive.AddRange(UInt32(16));
        archive.AddRange(UInt32(4));
        archive.AddRange(UInt16(0));
        archive.AddRange(UInt16(1));

        archive.AddRange(Encoding.ASCII.GetBytes("GMIF"));
        archive.AddRange(UInt32(8 + data.Count));
        archive.AddRange(data);

        var bytes = archive.ToArray();
        Array.Copy(UInt32(bytes.Length), 0, bytes, 8, 4);
        return bytes;
    }

    /// <summary>A text bank with these entries, encrypted as the game's; a null entry is empty.</summary>
    public static byte[] Bank(IReadOnlyList<string?> entries)
    {
        var table = new List<byte>();
        var characters = new List<byte>();
        var first = 4 + (8 * entries.Count);
        for (var i = 0; i < entries.Count; i++)
        {
            var text = TextBoxGame.Page(entries[i] ?? string.Empty).Append((ushort)0xFFFF).ToList();
            var entrySeed = (uint)((BankSeed * 765 * (i + 1)) & 0xFFFF);
            entrySeed |= entrySeed << 16;
            table.AddRange(UInt32((first + characters.Count) ^ (int)entrySeed));
            table.AddRange(UInt32(text.Count ^ (int)entrySeed));
            var seed = (ushort)((i + 1) * 596947);
            foreach (var character in text)
            {
                characters.AddRange(UInt16(character ^ seed));
                seed += 18749;
            }
        }

        return UInt16(entries.Count).Concat(UInt16(BankSeed)).Concat(table).Concat(characters).ToArray();
    }

    private byte[] Build()
    {
        var files = new SortedDictionary<int, byte[]>(_files);
        foreach (var (file, banks) in _texts)
        {
            files[file] = TextArchive(banks);
        }

        var count = files.Count == 0 ? 0 : files.Keys.Max() + 1;
        var starts = new Dictionary<int, int>();
        var length = FileTableAddress + (8 * count);
        foreach (var (file, contents) in files)
        {
            length = (length + 3) / 4 * 4;
            starts[file] = length;
            length += contents.Length;
        }

        var image = new byte[length];
        WriteUInt32(image, FileTableOffset, FileTableAddress);
        WriteUInt32(image, FileTableOffset + 4, 8 * count);
        foreach (var (file, contents) in files)
        {
            contents.CopyTo(image, starts[file]);
            WriteUInt32(image, FileTableAddress + (8 * file), starts[file]);
            WriteUInt32(image, FileTableAddress + (8 * file) + 4, starts[file] + contents.Length);
        }

        return image;
    }

    private static byte[] TextArchive(SortedDictionary<int, SortedDictionary<int, string>> banks)
    {
        var members = new byte[banks.Keys.Max() + 1][];
        for (var bank = 0; bank < members.Length; bank++)
        {
            members[bank] = banks.TryGetValue(bank, out var entries)
                ? Bank(Enumerable.Range(0, entries.Keys.Max() + 1).Select(entry => entries.GetValueOrDefault(entry)).ToList())
                : Bank(new string?[] { "Otro texto" });
        }

        return Archive(members);
    }

    private static void WriteUInt32(byte[] bytes, int offset, int value) => Array.Copy(UInt32(value), 0, bytes, offset, 4);

    private static byte[] UInt16(int value) => new[] { (byte)(value & 0xFF), (byte)((value >> 8) & 0xFF) };

    private static byte[] UInt32(int value) => UInt16(value & 0xFFFF).Concat(UInt16((value >> 16) & 0xFFFF)).ToArray();
}
