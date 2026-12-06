namespace AccessiblePlatinum.Core;

/// <summary>Checks that the game's memory can be read, and says so.</summary>
public static class MemoryCheck
{
    /// <summary>Where the DS keeps its RAM copy of the ROM header.</summary>
    public const uint HeaderAddress = 0x027FFE00;

    public static SpeechEvent Run(IMemory memory)
    {
        return memory.TryReadByte(HeaderAddress, out _)
            ? new SpeechEvent(MessageId.Ready)
            : new SpeechEvent(MessageId.MemoryUnreadable);
    }
}
