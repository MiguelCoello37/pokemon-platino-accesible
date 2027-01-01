namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's FieldSystem, one structure that the places and the start menu fakes both keep: each building its own would
/// put a second one in memory. A fake of another screen takes it from here too.
/// </summary>
public sealed class FieldSystem
{
    private const uint Length = 0x48;

    public FieldSystem(FakeMemory memory) => Address = memory.Allocate(Length);

    public uint Address { get; }
}
