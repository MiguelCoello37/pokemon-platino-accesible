namespace AccessiblePlatinum.Core;

/// <summary>
/// Where a text box is drawn: its first row of cells in its layer's tilemap. The
/// game's layout of windows and layers, the same in every ROM version
/// (pret/pokeplatinum: include/bg_window.h, src/bg_window.c, src/render_window.c).
/// </summary>
internal sealed class TextBoxPlace
{
    // Window: the BgConfig (a pointer), the layer, the left column, the top row,
    // the width, the palette and the first tile (the low 15 bits).
    private const int WindowBgConfigOffset = 0x00;
    private const int WindowLayerOffset = 0x04;
    private const int WindowLeftOffset = 0x05;
    private const int WindowTopOffset = 0x06;
    private const int WindowWidthOffset = 0x07;
    private const int WindowPaletteOffset = 0x09;
    private const int WindowBaseTileOffset = 0x0A;
    private const int WindowLength = 0x0C;
    private const ushort BaseTileMask = 0x7FFF;

    // BgConfig: the 8 layers, one after another.
    private const uint BgConfigLayersOffset = 0x08;
    private const uint LayerSize = 0x2C;
    private const byte LastLayer = 7;

    // A layer: its tilemap (a pointer, 0 once freed) and its type (0 is a plain layer).
    private const int LayerTilemapOffset = 0x00;
    private const int LayerTypeOffset = 0x14;
    private const int LayerLength = 0x15;
    private const byte PlainLayer = 0;

    // A tilemap: 32 by 32 cells, 2 bytes each, row by row: tile + (palette << 12).
    private const int TilemapSide = 32;
    private const int CellSize = 2;
    private const int PaletteShift = 12;

    private readonly uint _layerAddress;
    private readonly uint _firstCellOffset;
    private readonly ushort _firstCell;
    private readonly int _width;

    private TextBoxPlace(uint layerAddress, uint firstCellOffset, ushort firstCell, int width)
    {
        _layerAddress = layerAddress;
        _firstCellOffset = firstCellOffset;
        _firstCell = firstCell;
        _width = width;
    }

    /// <summary>
    /// Where the window's text box is drawn; null when a pointer is outside main
    /// RAM, the layer doesn't exist, or the first row doesn't fit in the tilemap.
    /// </summary>
    public static TextBoxPlace? Read(IMemory memory, uint windowAddress)
    {
        var window = new byte[WindowLength];
        if (!MainRam.Contains(windowAddress) || !memory.TryReadBytes(windowAddress, window))
        {
            return null;
        }

        var bgConfig = ReadUInt32(window, WindowBgConfigOffset);
        var layer = window[WindowLayerOffset];
        var left = window[WindowLeftOffset];
        var top = window[WindowTopOffset];
        var width = window[WindowWidthOffset];
        if (!MainRam.Contains(bgConfig) || layer > LastLayer || width == 0 || left + width > TilemapSide || top >= TilemapSide)
        {
            return null;
        }

        var baseTile = ReadUInt16(window, WindowBaseTileOffset) & BaseTileMask;
        var firstCell = (ushort)(baseTile + (window[WindowPaletteOffset] << PaletteShift));
        return new TextBoxPlace(
            bgConfig + BgConfigLayersOffset + (LayerSize * layer),
            (uint)(CellSize * ((TilemapSide * top) + left)),
            firstCell,
            width);
    }

    /// <summary>
    /// True when the layer is still a plain layer with its tilemap, and the first
    /// row holds the text box's cells. Memory that can't be read is "not on screen".
    /// </summary>
    public bool IsOnScreen(IMemory memory)
    {
        var layer = new byte[LayerLength];
        if (!memory.TryReadBytes(_layerAddress, layer) || layer[LayerTypeOffset] != PlainLayer)
        {
            return false;
        }

        var tilemap = ReadUInt32(layer, LayerTilemapOffset);
        var row = new byte[CellSize * _width];
        if (!MainRam.Contains(tilemap) || !memory.TryReadBytes(tilemap + _firstCellOffset, row))
        {
            return false;
        }

        for (var i = 0; i < _width; i++)
        {
            if (ReadUInt16(row, CellSize * i) != (ushort)(_firstCell + i))
            {
                return false;
            }
        }

        return true;
    }

    private static ushort ReadUInt16(byte[] bytes, int offset) => (ushort)(bytes[offset] | (bytes[offset + 1] << 8));

    private static uint ReadUInt32(byte[] bytes, int offset) =>
        ReadUInt16(bytes, offset) | ((uint)ReadUInt16(bytes, offset + 2) << 16);
}
