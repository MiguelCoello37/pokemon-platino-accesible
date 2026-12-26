using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The region map as the game keeps it: the process manager and the child that runs it, its arguments, its application,
/// its graphics manager with the cursor, the name it writes and the fly destinations. Plain numbers, as in every fake
/// (docs/implementation/region-map.md). A move takes the frames traced there.
/// </summary>
public sealed class RegionMapGame
{
    public const byte BagMap = 0;
    public const byte FlyMap = 1;
    public const byte WallMap = 2;

    public const uint FadingIn = 3;
    public const uint MainLoop = 4;

    public const int PokemonLeagueColumn = 26;

    private const uint FieldSystemPointerAddress = 0x021C09DC;
    private const int TextsFile = 379;
    private const int QuestionBank = 615;

    private const uint ProcessManagerLength = 0x08;
    private const uint ManagerLength = 0x20;
    private const uint ArgumentsLength = 0x20;
    private const uint ApplicationLength = 0x100;
    private const uint GraphicsLength = 0xB0;
    private const uint BlockLength = 24;
    private const uint DestinationsHeaderLength = 0x0C;
    private const uint DestinationLength = 0x1C;
    private const int DestinationCount = 20;

    private const uint FirstClosingState = 6;
    private const ushort PalPark = 1;
    private const ushort VictoryRoad = 2;
    private const ushort League = 3;
    private const uint UnusedHeader = 0x300;

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly FieldSystem _field;
    private readonly uint _processManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _argumentsAddress;
    private readonly uint _applicationAddress;
    private readonly uint _graphicsAddress;
    private readonly uint _blockAddress;
    private readonly uint _destinationsAddress;
    private readonly uint _entriesAddress;
    private readonly Dictionary<(int Column, int Row), Square> _squares = new();
    private readonly Dictionary<string, uint> _names = new();
    private readonly List<string> _headers = new();

    public RegionMapGame(FakeMemory memory, FakeRom rom, GameFrames frames, FieldSystem field)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _field = field;
        _processManagerAddress = memory.Allocate(ProcessManagerLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _argumentsAddress = memory.Allocate(ArgumentsLength);
        _applicationAddress = memory.Allocate(ApplicationLength);
        _graphicsAddress = memory.Allocate(GraphicsLength);
        _blockAddress = memory.Allocate(BlockLength);
        _destinationsAddress = memory.Allocate(DestinationsHeaderLength);
        _entriesAddress = memory.Allocate(DestinationCount * DestinationLength);
    }

    public sealed record Square(string Name, string Kind, bool CanFly, bool Revealed = true);

    public (int Column, int Row) Player { get; set; }

    public (int Column, int Row) Cursor { get; private set; }

    public byte Mode { get; private set; }

    /// <summary>Changes the game's memory after each frame is written, given where the application is.</summary>
    public Action<FakeMemory, uint>? Tamper { get; set; }

    public void SetSquare(int column, int row, Square square) => _squares[(column, row)] = square;

    public void SetQuestion(string question) => _rom.AddText(TextsFile, QuestionBank, 0, question);

    /// <summary>The map fades in with the cursor on the player's square and everything written.</summary>
    public void Appear(byte mode)
    {
        _frames.ReleaseButtons();
        Mode = mode;
        Cursor = Player;
        WriteStructures();
        Write(FadingIn, stage: 0, nameWritten: true);
        _frames.Frame();
        Write(MainLoop, stage: 0, nameWritten: true);
        _frames.Frame();
    }

    /// <summary>A frame with the map as it is, at the given stage of the cursor's movement.</summary>
    public void Stay(byte stage = 0)
    {
        Write(MainLoop, stage, nameWritten: true);
        _frames.Frame();
    }

    public void Move(int column, int row, ushort button = Pad.Left)
    {
        _frames.ReleaseButtons();
        Step((column, row), () => _frames.Press(button));
        Release();
    }

    /// <summary>An arrow held: the squares follow one another with no release between them.</summary>
    public void Hold(ushort button, params (int Column, int Row)[] squares)
    {
        _frames.ReleaseButtons();
        var pressed = false;
        foreach (var square in squares)
        {
            Step(square, () =>
            {
                if (pressed)
                {
                    _frames.Frame();
                }
                else
                {
                    _frames.Press(button);
                    pressed = true;
                }
            });
        }

        Release();
    }

    /// <summary>A press at the edge of the map: the cursor stays.</summary>
    public void PressWithoutMoving(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.Press(button);
        _frames.Frame();
        Release();
    }

    /// <summary>The map closes over the frames traced, with its data still in place, and then its child goes.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.Press(button);
        _frames.ReleaseButtons();
        foreach (var state in new[] { FirstClosingState, FirstClosingState + 2, FirstClosingState + 1 })
        {
            Write(state, stage: 0, nameWritten: true);
            _frames.Frame();
        }

        _memory.WriteUInt32(_processManagerAddress + 0x04, 0);
        _frames.Frame();
    }

    // The cursor, the header and the block change in one frame with the name empty, written in the next; then the
    // stages 1 and 0, two frames each.
    private void Step((int Column, int Row) square, Action firstFrame)
    {
        Cursor = square;
        Write(MainLoop, stage: 2, nameWritten: false);
        firstFrame();
        Write(MainLoop, stage: 2, nameWritten: true);
        _frames.Frame();
        foreach (var stage in new byte[] { 1, 1, 0, 0 })
        {
            Write(MainLoop, stage, nameWritten: true);
            _frames.Frame();
        }
    }

    // On release the name is emptied for a frame and written again.
    private void Release()
    {
        Write(MainLoop, stage: 0, nameWritten: false);
        _frames.ReleaseButtons();
        Write(MainLoop, stage: 0, nameWritten: true);
        _frames.Frame();
    }

    private Square? Shown((int Column, int Row) at) =>
        _squares.TryGetValue(at, out var square) && square.Revealed ? square : null;

    private uint Header(string name)
    {
        if (!_headers.Contains(name))
        {
            _headers.Add(name);
        }

        return (uint)_headers.IndexOf(name) + 1;
    }

    private uint Name(string name)
    {
        if (!_names.TryGetValue(name, out var address))
        {
            _names[name] = address = FakeStrings.Write(_memory, name);
        }

        return address;
    }

    private void Write(uint state, byte stage, bool nameWritten)
    {
        var square = Shown(Cursor);
        _memory.Write(_applicationAddress + 0x00, Mode);
        _memory.WriteUInt32(_applicationAddress + 0x08, state);
        _memory.WriteUInt32(_applicationAddress + 0x20, (uint)Player.Column);
        _memory.WriteUInt32(_applicationAddress + 0x24, (uint)Player.Row);
        _memory.WriteUInt32(_applicationAddress + 0x2C, _argumentsAddress);
        _memory.WriteUInt32(_applicationAddress + 0x34, _graphicsAddress);
        _memory.WriteUInt32(_applicationAddress + 0x88, Name(nameWritten && square is not null ? square.Name : string.Empty));
        _memory.Write(_graphicsAddress + 0x13, stage);
        _memory.WriteUInt32(_graphicsAddress + 0x18, (uint)Cursor.Column);
        _memory.WriteUInt32(_graphicsAddress + 0x1C, (uint)Cursor.Row);
        _memory.WriteUInt32(_graphicsAddress + 0x20, square is null ? 0 : Header(square.Name));
        _memory.WriteUInt32(_graphicsAddress + 0x9C, _destinationsAddress);
        _memory.WriteUInt32(_graphicsAddress + 0xA0, square is null ? 0 : _blockAddress);
        Tamper?.Invoke(_memory, _applicationAddress);
    }

    private void WriteStructures()
    {
        _memory.WriteUInt32(FieldSystemPointerAddress, _field.Address);
        _memory.WriteUInt32(_field.Address + 0x00, _processManagerAddress);
        _memory.Fill(_processManagerAddress, ProcessManagerLength);
        _memory.WriteUInt32(_processManagerAddress + 0x04, _managerAddress);
        _memory.Fill(_managerAddress, ManagerLength);
        _memory.WriteUInt32(_managerAddress + 0x10, 2);
        _memory.WriteUInt32(_managerAddress + 0x14, 0);
        _memory.WriteUInt32(_managerAddress + 0x18, _argumentsAddress);
        _memory.WriteUInt32(_managerAddress + 0x1C, _applicationAddress);
        RunningScreen.Show(_memory, _applicationAddress);
        _memory.Fill(_argumentsAddress, ArgumentsLength);
        _memory.Fill(_applicationAddress, ApplicationLength);
        _memory.Fill(_graphicsAddress, GraphicsLength);
        WriteDestinations();
    }

    // The towns by their header, then Pal Park's square and the two of the Pokémon League, the rest of the twenty unused.
    private void WriteDestinations()
    {
        var destinations = new List<(uint Header, ushort Special, bool Unlocked)>();
        foreach (var town in _squares.Values.Where(square => square.Kind == "city").GroupBy(square => square.Name))
        {
            if (town.Key != "Liga Pokémon")
            {
                destinations.Add((Header(town.Key), 0, town.Any(square => square.CanFly)));
            }
        }

        foreach (var (at, square) in _squares)
        {
            if (at == (9, 28))
            {
                destinations.Add((Header(square.Name), PalPark, square.CanFly));
            }
            else if (at == (PokemonLeagueColumn, 18) && square.Name == "Liga Pokémon")
            {
                destinations.Add((Header(square.Name), VictoryRoad, square.CanFly));
            }
            else if (at == (PokemonLeagueColumn, 17) && square.Name == "Liga Pokémon")
            {
                destinations.Add((Header(square.Name), League, square.CanFly));
            }
        }

        _memory.Fill(_destinationsAddress, DestinationsHeaderLength);
        _memory.WriteUInt16(_destinationsAddress, DestinationCount);
        _memory.WriteUInt32(_destinationsAddress + 0x08, _entriesAddress);
        _memory.Fill(_entriesAddress, DestinationCount * DestinationLength);
        for (var i = 0; i < DestinationCount; i++)
        {
            var (header, special, unlocked) = i < destinations.Count ? destinations[i] : (UnusedHeader + (uint)i, (ushort)0, true);
            var entry = _entriesAddress + ((uint)i * DestinationLength);
            _memory.WriteUInt32(entry + 0x00, header);
            _memory.WriteUInt16(entry + 0x0A, special);
            _memory.WriteUInt32(entry + 0x14, unlocked ? 1u : 0u);
        }
    }
}
