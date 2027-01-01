namespace AccessiblePlatinum.Core;

/// <summary>The running game's memory, which tells <see cref="Why"/> what is read while it listens.</summary>
public sealed class WatchedMemory : IMemory
{
    private readonly IMemory _memory;

    public WatchedMemory(IMemory memory) => _memory = memory;

    public bool TryReadByte(uint address, out byte value)
    {
        var read = _memory.TryReadByte(address, out value);
        Why.Note(address, read ? new[] { value } : null);
        return read;
    }

    public bool TryReadBytes(uint address, byte[] bytes)
    {
        var read = _memory.TryReadBytes(address, bytes);
        Why.Note(address, read ? bytes : null);
        return read;
    }
}
