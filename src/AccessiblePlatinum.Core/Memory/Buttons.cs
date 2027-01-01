namespace AccessiblePlatinum.Core;

/// <summary>The game's buttons the project listens to, as bits of `gSystem.pressedKeys` (pret/pokeplatinum: include/system.h, the PAD_ masks).</summary>
[System.Flags]
internal enum Buttons : ushort
{
    None = 0,
    A = 0x01,
    B = 0x02,
    Right = 0x10,
    Left = 0x20,
    Up = 0x40,
    Down = 0x80,
}
