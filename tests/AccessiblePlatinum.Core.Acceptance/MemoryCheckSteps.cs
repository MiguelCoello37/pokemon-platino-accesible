using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class MemoryCheckSteps
{
    private readonly FakeMemory _memory;
    private SpeechEvent? _spoken;

    public MemoryCheckSteps(FakeMemory memory) => _memory = memory;

    [Given("the game's memory holds the ROM header")]
    public void GivenTheMemoryHoldsTheRomHeader() => _memory.Write(MemoryCheck.HeaderAddress, (byte)'P');

    [Given("the game's memory can't be read")]
    public void GivenTheMemoryCantBeRead() => _memory.Readable = false;

    [When("the memory check runs")]
    public void WhenTheMemoryCheckRuns() => _spoken = MemoryCheck.Run(_memory);

    [Then("the check finds the memory readable")]
    public void ThenTheMemoryIsReadable() => Assert.That(_spoken?.Message, Is.EqualTo(MessageId.Ready));

    [Then("the check finds the memory unreadable")]
    public void ThenTheMemoryIsUnreadable() => Assert.That(_spoken?.Message, Is.EqualTo(MessageId.MemoryUnreadable));
}
