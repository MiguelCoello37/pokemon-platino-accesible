namespace AccessiblePlatinum.Core;

/// <summary>
/// The cartridge the player loaded, read only, from its first byte. Implemented
/// by the emulator adapter; the core knows no emulator (decision 0003).
/// </summary>
public interface IRom
{
    /// <summary>
    /// Fills `bytes` from `offset` on. Returns false when any of it can't be
    /// read, which is an expected outcome, not an error.
    /// </summary>
    bool TryReadBytes(uint offset, byte[] bytes);
}
