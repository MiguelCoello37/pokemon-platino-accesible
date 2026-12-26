using System;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The DS pad's buttons, as the bits the game keeps (include/system.h), written once for every fake and step.
/// Plain numbers here on purpose, not the core's enum: a wrong one in the core must not hide behind a shared constant.
/// </summary>
public static class Pad
{
    public const ushort A = 0x01;
    public const ushort B = 0x02;
    public const ushort Select = 0x04;
    public const ushort Start = 0x08;
    public const ushort Right = 0x10;
    public const ushort Left = 0x20;
    public const ushort Up = 0x40;
    public const ushort Down = 0x80;
    public const ushort X = 0x400;

    /// <summary>The button a feature file names by its key.</summary>
    public static ushort Button(string key) => key switch
    {
        "A" => A,
        "B" => B,
        "X" => X,
        "up" => Up,
        "down" => Down,
        "left" => Left,
        "right" => Right,
        _ => throw new ArgumentException($"The test has no button \"{key}\""),
    };
}
