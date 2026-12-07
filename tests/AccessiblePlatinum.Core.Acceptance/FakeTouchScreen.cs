using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Records each point the tool touched on the bottom screen.</summary>
public sealed class FakeTouchScreen : ITouchScreen
{
    public List<(byte X, byte Y)> Touches { get; } = new();

    public void Touch(byte x, byte y) => Touches.Add((x, y));
}
