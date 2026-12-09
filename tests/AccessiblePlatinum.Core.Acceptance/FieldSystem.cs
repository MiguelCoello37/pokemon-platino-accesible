namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's FieldSystem, one structure that the fakes of the overworld, the places and the start menu,
/// both keep: whoever builds a fake of its own would otherwise put a second one in memory.
/// </summary>
public sealed class FieldSystem
{
    private const uint Length = 0x48;

    public FieldSystem(FakeMemory memory) => Address = memory.Allocate(Length);

    public uint Address { get; }
}
