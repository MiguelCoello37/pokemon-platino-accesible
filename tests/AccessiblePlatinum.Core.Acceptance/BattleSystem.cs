namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's one BattleSystem, as `FieldSystem` is the field's: the structure the running screen points to, with its
/// context, its touch-screen subscreen and its four battlers. The Pokémon's fake, the touch screen's and the two menus'
/// each write their own range into these blocks, so a scenario can set up all of them on one consistent battle.
/// It writes only what no part owns: the battle's type and the pointers that tie the blocks together.
/// </summary>
public sealed class BattleSystem
{
    // BattleSystem.battleType: against a trainer, a double battle, each battler with its own party (a partner), the Safari Zone.
    public const uint Trainer = 0x01;
    public const uint Double = 0x02;
    public const uint Partner = 0x08;
    public const uint Safari = 0x20;

    public const uint SubscreenLength = 0x6E4;

    // The context holds the turn and, from 0x2D40, a BattleMon of 0xC0 bytes for each of the four battlers.
    public const uint BattleMonsOffset = 0x2D40;
    public const uint BattleMonLength = 0xC0;
    public const uint BattlerLength = 0x100;
    public const int Battlers = 4;

    // Long enough for the seed at +0x244C, the last field a fake writes.
    private const uint Length = 0x2450;
    private const uint ContextLength = BattleMonsOffset + (Battlers * BattleMonLength);

    private readonly FakeMemory _memory;
    private readonly uint _battlers;

    public BattleSystem(FakeMemory memory)
    {
        _memory = memory;
        Address = memory.Allocate(Length);
        ContextAddress = memory.Allocate(ContextLength);
        SubscreenAddress = memory.Allocate(SubscreenLength);
        _battlers = memory.Allocate(Battlers * BattlerLength);
        BackgroundAddress = memory.Allocate(0x10);
    }

    public uint Address { get; }

    public uint ContextAddress { get; }

    public uint SubscreenAddress { get; }

    /// <summary>The background settings (`BgConfig`) every screen of the battle draws with.</summary>
    public uint BackgroundAddress { get; }

    /// <summary>The battle's type; none until whoever knows it says so.</summary>
    public uint Type { get; set; }

    /// <summary>The menu shows the Safari Zone's words: the battle is one, whoever sets the rest of its type.</summary>
    public bool SafariZoneWords { get; set; }

    public uint BattlerAddress(int battler) => _battlers + ((uint)battler * BattlerLength);

    /// <summary>The battle runs: the only way it comes on screen, and the same each time.</summary>
    public void Show()
    {
        _memory.WriteUInt32(Address + 0x04, BackgroundAddress);
        _memory.WriteUInt32(Address + 0x2C, SafariZoneWords ? Type | Safari : Type);
        _memory.WriteUInt32(Address + 0x30, ContextAddress);
        _memory.WriteUInt32(Address + 0x19C, SubscreenAddress);
        LinkSubscreen();
        RunningScreen.Show(_memory, Address);
    }

    /// <summary>The subscreen points back to the battle, as the game's does until another screen lets it go.</summary>
    public void LinkSubscreen() => _memory.WriteUInt32(SubscreenAddress, Address);
}
