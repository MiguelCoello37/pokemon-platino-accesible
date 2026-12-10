namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The party gauges as the game keeps them: a block for each gauge, with its arrow and six balls, a sprite for each
/// ball, and the two pointers in the scenarios' BattleSystem (plan core/st-41, section 1). The numbers are plain on
/// purpose: a wrong one in the core must not hide behind a shared constant. What a scenario doesn't give is filler
/// and not 0, so none can pass by reading another field.
/// </summary>
public sealed class PartyGaugeGame
{
    public const int Player = 0;
    public const int Trainer = 1;

    private const uint PointersOffset = 0x1A0;
    private const uint GaugeLength = 0x13C;
    private const uint ArrowLength = 0x1C;
    private const uint BallLength = 0x30;
    private const int Balls = 6;
    private const uint ManagedSpriteLength = 0x10;
    private const uint SpriteLength = 0x100;
    private const uint AnimationOffset = 0xF0;

    // The player's balls end mirrored, as traced; the trainer's are the ones the game gives at the start.
    private const ushort Mirrored = 3;
    private const ushort EmptySlot = 6;

    private readonly FakeMemory _memory;
    private readonly BattleSystem _battle;
    private readonly GameFrames _frames;
    private readonly bool[] _shown = new bool[2];

    public PartyGaugeGame(FakeMemory memory, BattleSystem battle, GameFrames frames)
    {
        _memory = memory;
        _battle = battle;
        _frames = frames;
    }

    public sealed record Gauge(int Side, int Healthy, int WithCondition, int Fainted, int Empty);

    /// <summary>A battle against a trainer is on screen, with no gauge yet.</summary>
    public void StartABattleAgainstATrainer()
    {
        _battle.Type = BattleSystem.Trainer;
        _battle.Show();
        Point(Player, 0);
        Point(Trainer, 0);
    }

    /// <summary>
    /// The game shows the gauges, all in one frame. A side that had one loses it first, with a frame with none, and
    /// gets another at another address, as between two gauges of the game.
    /// </summary>
    public void Show(params Gauge[] gauges)
    {
        var freed = false;
        foreach (var gauge in gauges)
        {
            if (_shown[gauge.Side])
            {
                Point(gauge.Side, 0);
                freed = true;
            }
        }

        if (freed)
        {
            _frames.Frame();
        }

        foreach (var gauge in gauges)
        {
            Point(gauge.Side, Make(gauge));
            _shown[gauge.Side] = true;
        }

        _frames.Frame();
    }

    /// <summary>The gauge made for a side, for a test to spoil part of it.</summary>
    public uint AddressOf(int side)
    {
        var bytes = new byte[4];
        _memory.TryReadBytes(PointerAddress(side), bytes);
        return (uint)(bytes[0] | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24));
    }

    public void SetSideOfABall(int side, int ball, uint value) =>
        _memory.WriteUInt32(BallAddress(AddressOf(side), ball) + 0x08, value);

    public void SetSlotOfABall(int side, int ball, byte value) =>
        _memory.Write(BallAddress(AddressOf(side), ball) + 0x2D, value);

    public void SetAnimationOfABall(int side, int ball, ushort animation) =>
        _memory.WriteUInt16(SpriteOf(BallAddress(AddressOf(side), ball)) + AnimationOffset, animation);

    private static uint BallAddress(uint gauge, int ball) => gauge + ArrowLength + ((uint)ball * BallLength);

    private uint SpriteOf(uint ball) => Pointer(Pointer(ball));

    private uint Pointer(uint address)
    {
        var bytes = new byte[4];
        _memory.TryReadBytes(address, bytes);
        return (uint)(bytes[0] | (bytes[1] << 8) | (bytes[2] << 16) | (bytes[3] << 24));
    }

    private uint PointerAddress(int side) => _battle.Address + PointersOffset + ((uint)side * 4);

    private void Point(int side, uint gauge)
    {
        _memory.WriteUInt32(PointerAddress(side), gauge);
        if (gauge == 0)
        {
            _shown[side] = false;
        }
    }

    private uint Make(Gauge gauge)
    {
        var address = _memory.Allocate(GaugeLength);
        _memory.Fill(address, GaugeLength);

        var ball = 0;
        foreach (var (count, state) in new[] { (gauge.Healthy, 0), (gauge.WithCondition, 1), (gauge.Fainted, 2), (gauge.Empty, EmptySlot) })
        {
            for (var i = 0; i < count; i++, ball++)
            {
                var animation = state == EmptySlot ? EmptySlot : (ushort)(state + (gauge.Side == Player ? Mirrored : 0));
                MakeBall(BallAddress(address, ball), gauge.Side, ball, animation);
            }
        }

        if (ball != Balls)
        {
            throw new System.ArgumentException($"a party gauge has {Balls} balls, not {ball}");
        }

        return address;
    }

    private void MakeBall(uint address, int side, int slot, ushort animation)
    {
        var sprite = _memory.Allocate(SpriteLength);
        _memory.Fill(sprite, SpriteLength);
        _memory.WriteUInt16(sprite + AnimationOffset, animation);

        var managed = _memory.Allocate(ManagedSpriteLength);
        _memory.Fill(managed, ManagedSpriteLength);
        _memory.WriteUInt32(managed, sprite);

        _memory.WriteUInt32(address, managed);
        _memory.WriteUInt32(address + 0x08, (uint)side);
        _memory.Write(address + 0x2D, (byte)slot);
    }
}
