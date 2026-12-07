namespace AccessiblePlatinum.Core;

/// <summary>
/// The running game's memory, addressed on the DS ARM9 bus. Implemented by
/// the emulator adapter; the core knows no emulator.
/// </summary>
public interface IMemory
{
    /// <summary>
    /// Reads one byte. Returns false when the memory can't be read, which is
    /// an expected outcome, not an error.
    /// </summary>
    bool TryReadByte(uint address, out byte value);

    /// <summary>
    /// Fills `bytes` from `address` on. Returns false when any of it can't be
    /// read, which is an expected outcome, not an error.
    /// </summary>
    bool TryReadBytes(uint address, byte[] bytes);
}
