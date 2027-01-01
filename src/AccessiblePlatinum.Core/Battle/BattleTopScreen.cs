namespace AccessiblePlatinum.Core;

/// <summary>
/// What a battle's `BattleSystem` shows on the top screen: the string of the last battle text, the
/// text box's window and the level-up window, and the count of the turn (pret/pokeplatinum, commit
/// 79f40c4: include/struct_defs/battle_system.h, include/battle/battle_context.h). The offsets are the
/// ones a trace of the Spanish Platinum found (plan core/st-22, section 1); the seed's is 4 bytes
/// further than the decompilation suggests. The question, the seed and the turn are read when asked
/// for: the windows alone are read every frame.
/// </summary>
internal sealed class BattleTopScreen
{
    // BattleSystem: its windows (a pointer to 3, of 0x10 bytes each), the string of the last text (a
    // pointer), its BattleContext (a pointer), and the seed set when the battle starts, never changed.
    private const uint WindowsOffset = 0x08;
    private const uint MessageOffset = 0x18;
    private const uint ContextOffset = 0x30;
    private const uint SeedOffset = 0x244C;

    // BattleContext: the turns so far.
    private const uint TotalTurnsOffset = 0x150;

    // Window: the first one is the text box, the second the level-up window; the BgConfig is 0 when it isn't there.
    private const uint WindowSize = 0x10;
    private const uint LevelUpWindowOffset = WindowSize;
    private const int IntSize = 4;

    private readonly IMemory _memory;
    private readonly uint _battle;

    private BattleTopScreen(IMemory memory, uint battle, uint textBoxWindow, bool hasTextBox, bool hasLevelUpWindow)
    {
        _memory = memory;
        _battle = battle;
        TextBoxWindow = textBoxWindow;
        HasTextBox = hasTextBox;
        HasLevelUpWindow = hasLevelUpWindow;
    }

    public uint TextBoxWindow { get; }

    public bool HasTextBox { get; }

    public bool HasLevelUpWindow { get; }

    /// <summary>The characters of the battle's last text; null when they can't be read.</summary>
    public ushort[]? Question =>
        MainRam.TryReadPointer(_memory, _battle + MessageOffset, out var message) ? GameString.Read(_memory, message) : null;

    /// <summary>The seed set when the battle started; 0 when it can't be read.</summary>
    public uint Seed => ReadInt(_battle + SeedOffset) ?? 0;

    /// <summary>The turns so far; 0 when they can't be read.</summary>
    public uint Turn =>
        MainRam.TryReadPointer(_memory, _battle + ContextOffset, out var context) ? ReadInt(context + TotalTurnsOffset) ?? 0 : 0;

    /// <summary>
    /// The top screen of the battle the subscreen belongs to. Windows that can't be read count as a text
    /// box that is there and no level-up window.
    /// </summary>
    public static BattleTopScreen Find(IMemory memory, BattleSubscreen subscreen)
    {
        var windows = MainRam.TryReadPointer(memory, subscreen.Battle + WindowsOffset, out var address) ? address : 0;
        var hasTextBox = windows == 0 || ReadInt(memory, windows) is not 0;
        var hasLevelUp = windows != 0 && ReadInt(memory, windows + LevelUpWindowOffset) is not (null or 0);
        return new BattleTopScreen(memory, subscreen.Battle, windows, hasTextBox, hasLevelUp);
    }

    private uint? ReadInt(uint address) => ReadInt(_memory, address);

    private static uint? ReadInt(IMemory memory, uint address)
    {
        var bytes = new byte[IntSize];
        return memory.TryReadBytes(address, bytes) ? LittleEndian.UInt32(bytes, 0) : null;
    }
}
