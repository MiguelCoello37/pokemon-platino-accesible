namespace AccessiblePlatinum.Core;

/// <summary>
/// The running screen's own structure, read with the layout of Rowan's (`RowanIntro`,
/// pret/pokeplatinum: src/applications/rowan_intro/rowan_intro_app.c), which the
/// system holds as the running screen's data while he speaks. The layout is the
/// decompilation's; only the Spanish Platinum has been traced (plans core/st-09 and
/// core/st-10, section 1). Whether the screen is really his is for each reader to tell.
/// </summary>
internal sealed class RowanScreen
{
    // RowanIntro: heapID and state (4 bytes each); choiceBoxState (4 bytes), the list's window
    // inside the structure, the list (a pointer) and its options (a pointer).
    private const int HeapIdOffset = 0x00;
    private const int StateOffset = 0x0C;
    private const int ChoiceBoxStateOffset = 0x2C;
    private const uint ChoiceBoxWindowOffset = 0x30;
    private const int ListMenuOffset = 0x40;
    private const int ChoicesOffset = 0x44;
    private const int Length = 0x48;

    private RowanScreen(uint address, byte[] bytes)
    {
        Address = address;
        Heap = LittleEndian.UInt32(bytes, HeapIdOffset);
        State = LittleEndian.UInt32(bytes, StateOffset);
        ChoiceBoxState = LittleEndian.UInt32(bytes, ChoiceBoxStateOffset);
        ListMenu = LittleEndian.UInt32(bytes, ListMenuOffset);
        Choices = LittleEndian.UInt32(bytes, ChoicesOffset);
    }

    public uint Address { get; }

    public uint Heap { get; }

    public uint State { get; }

    public uint ChoiceBoxState { get; }

    public uint ChoiceBoxWindow => Address + ChoiceBoxWindowOffset;

    public uint ListMenu { get; }

    public uint Choices { get; }

    /// <summary>
    /// False when the memory can't be read. With it read, `screen` is null when the
    /// running screen's data doesn't point into main RAM: no screen has a structure.
    /// </summary>
    public static bool TryRead(IMemory memory, AddressTable addresses, out RowanScreen? screen)
    {
        screen = null;
        var pointer = new byte[MainRam.PointerSize];
        if (!memory.TryReadBytes(addresses.ScreenData, pointer))
        {
            return false;
        }

        var address = LittleEndian.UInt32(pointer, 0);
        if (!MainRam.Contains(address))
        {
            return true;
        }

        var bytes = new byte[Length];
        if (!memory.TryReadBytes(address, bytes))
        {
            return false;
        }

        screen = new RowanScreen(address, bytes);
        return true;
    }
}
