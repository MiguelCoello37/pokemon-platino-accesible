using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class RomVersionSteps
{
    private readonly FakeMemory _memory;

    public RomVersionSteps(FakeMemory memory) => _memory = memory;

    [Given("the game's memory holds a ROM header with game code {string} and revision {int}")]
    public void GivenTheMemoryHoldsARomHeader(string gameCode, int revision) =>
        _memory.WriteRomHeader(gameCode, (byte)revision);

    // Readable memory where the header isn't: all zeros, as before the game has copied it there.
    [Given("the game's memory holds no ROM header")]
    public void GivenTheMemoryHoldsNoRomHeader() => _memory.WriteRomHeader(string.Empty, 0);
}
