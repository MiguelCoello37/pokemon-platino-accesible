namespace AccessiblePlatinum.Core;

/// <summary>
/// The terrain of one land, a cell of 32 by 32 tiles, as the cartridge keeps it: a member of
/// `fielddata/land_data/land_data.narc` with 2 bytes per tile, by rows (pret/pokeplatinum, commit
/// 79f40c4: include/constants/field/map.h; plan core/st-43, section 1).
/// </summary>
internal static class LandData
{
    public const int TilesPerSide = 32;
    private const uint TerrainOffset = 0x10;
    private const int TileSize = 2;

    /// <summary>The tiles of a land, by rows; null when the cartridge doesn't give them.</summary>
    public static ushort[]? Read(IRom rom, int file, int land)
    {
        var bytes = new byte[TilesPerSide * TilesPerSide * TileSize];
        if (!RomArchive.TryFindMember(rom, file, land, out var offset, out var length)
            || length < TerrainOffset + bytes.Length
            || !rom.TryReadBytes(offset + TerrainOffset, bytes))
        {
            return null;
        }

        var tiles = new ushort[TilesPerSide * TilesPerSide];
        for (var i = 0; i < tiles.Length; i++)
        {
            tiles[i] = LittleEndian.UInt16(bytes, i * TileSize);
        }

        return tiles;
    }
}
