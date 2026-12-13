namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The D-pad the project holds, and the directions the player holds on it.</summary>
public sealed class FakePad : IPad
{
    public bool Holding { get; private set; }

    public Heading? Wanted { get; private set; }

    public Heading? PlayerDirection { get; set; }

    public bool PlayerHoldsDirection => PlayerDirection is not null;

    /// <summary>The direction the game gets: the project's while it holds the D-pad, the player's otherwise.</summary>
    public Heading? GameDirection => Holding ? Wanted : PlayerDirection;

    public void Hold(Heading? direction)
    {
        Holding = true;
        Wanted = direction;
    }

    public void Release()
    {
        Holding = false;
        Wanted = null;
    }
}
