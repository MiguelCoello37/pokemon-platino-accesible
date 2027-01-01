namespace AccessiblePlatinum.Core;

/// <summary>
/// Where a battle keeps its party gauges: the `BattleSystem` points to one per side, null when the side shows none,
/// and each gauge holds an arrow and six balls, each a sprite whose animation says what it shows (pret/pokeplatinum,
/// commit 79f40c4: include/battle/party_gauge.h, src/battle/party_gauge.c; plan core/st-41, section 1).
/// </summary>
internal static class PartyGauges
{
    private const uint PointersOffset = 0x1A0;
    private const int Sides = 2;
    private const int OurSide = 0;
    private const int TheirSide = 1;

    // PartyGauge: the arrow, then the balls.
    private const int BallsOffset = 0x1C;
    private const int BallLength = 0x30;
    private const int Balls = 6;
    private const int GaugeLength = BallsOffset + (Balls * BallLength);

    // PartyGaugePokeballs: its sprite (a pointer), the side and the place in the row.
    private const int ManagedSpriteOffset = 0x00;
    private const int SideOffset = 0x08;
    private const int SlotOffset = 0x2D;

    // ManagedSprite starts with its Sprite (a pointer); Sprite keeps the animation it is on.
    private const uint AnimationOffset = 0xF0;

    // The animations: healthy, with a status condition and fainted as the opposing side draws them, the same three
    // as the player's side does, and the empty slot.
    private const int States = 3;
    private const int WithConditionState = 1;
    private const int FaintedState = 2;
    private const int EmptySlot = 6;

    /// <summary>The gauges on screen; a side that shows none is null. False when the memory can't be read.</summary>
    public static bool TryRead(IMemory memory, AddressTable addresses, out PartyGaugeView? ours, out PartyGaugeView? theirs)
    {
        ours = null;
        theirs = null;
        var screen = new byte[MainRam.PointerSize];
        if (!memory.TryReadBytes(addresses.ScreenData, screen))
        {
            return false;
        }

        // Another screen's structure may end too near the end of main RAM to be a battle: it has no gauges.
        var battle = LittleEndian.UInt32(screen, 0);
        var pointers = battle + PointersOffset;
        var length = Sides * MainRam.PointerSize;
        if (!MainRam.Contains(battle) || !MainRam.Contains(pointers + (uint)length - 1))
        {
            return true;
        }

        var gauges = new byte[length];
        return memory.TryReadBytes(pointers, gauges)
            && TryReadGauge(memory, LittleEndian.UInt32(gauges, OurSide * MainRam.PointerSize), OurSide, out ours)
            && TryReadGauge(memory, LittleEndian.UInt32(gauges, TheirSide * MainRam.PointerSize), TheirSide, out theirs);
    }

    // A structure of another screen at the same place is told apart by what each ball says of itself: its side, its
    // place and a sprite on one of the gauge's animations.
    private static bool TryReadGauge(IMemory memory, uint address, int side, out PartyGaugeView? view)
    {
        view = null;
        if (!MainRam.Contains(address) || !MainRam.Contains(address + GaugeLength - 1))
        {
            return true;
        }

        var gauge = new byte[GaugeLength];
        if (!memory.TryReadBytes(address, gauge))
        {
            return false;
        }

        var pokemon = 0;
        var standing = 0;
        var withCondition = 0;
        for (var slot = 0; slot < Balls; slot++)
        {
            var ball = BallsOffset + (slot * BallLength);
            if (LittleEndian.UInt32(gauge, ball + SideOffset) != side || gauge[ball + SlotOffset] != slot)
            {
                return true;
            }

            if (!TryReadAnimation(memory, LittleEndian.UInt32(gauge, ball + ManagedSpriteOffset), out var animation))
            {
                return false;
            }

            if (animation is not { } shown || shown > EmptySlot)
            {
                return true;
            }

            if (shown == EmptySlot)
            {
                continue;
            }

            pokemon++;
            standing += shown % States == FaintedState ? 0 : 1;
            withCondition += shown % States == WithConditionState ? 1 : 0;
        }

        view = new PartyGaugeView(address, pokemon, standing, withCondition);
        return true;
    }

    // Null when a pointer leads nowhere in main RAM. False when the memory can't be read.
    private static bool TryReadAnimation(IMemory memory, uint managedSprite, out int? animation)
    {
        animation = null;
        var pointer = new byte[MainRam.PointerSize];
        if (!MainRam.Contains(managedSprite))
        {
            return true;
        }

        if (!memory.TryReadBytes(managedSprite, pointer))
        {
            return false;
        }

        var sprite = LittleEndian.UInt32(pointer, 0);
        var bytes = new byte[sizeof(ushort)];
        if (!MainRam.Contains(sprite) || !MainRam.Contains(sprite + AnimationOffset + (uint)bytes.Length - 1))
        {
            return true;
        }

        if (!memory.TryReadBytes(sprite + AnimationOffset, bytes))
        {
            return false;
        }

        animation = LittleEndian.UInt16(bytes, 0);
        return true;
    }
}
