namespace AccessiblePlatinum.Core;

/// <summary>Numbers as the DS keeps them in memory: the low byte first.</summary>
internal static class LittleEndian
{
    public static ushort UInt16(byte[] bytes, int offset) => (ushort)(bytes[offset] | (bytes[offset + 1] << 8));

    public static uint UInt32(byte[] bytes, int offset) => UInt16(bytes, offset) | ((uint)UInt16(bytes, offset + 2) << 16);
}
