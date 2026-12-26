namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The D-pad the project holds, and the directions the player holds on it.</summary>
public sealed class FakePad : IPad
{
    public bool Holding { get; private set; }

    public Heading? Wanted { get; private set; }

    public Heading? PlayerDirection { get; set; }

    public bool PlayerHoldsDirection => PlayerDirection is not null;

    public bool AHeld { get; private set; }

    /// <summary>B goes with every direction the project holds.</summary>
    public bool BHeld => Holding && Wanted is not null;

    /// <summary>How many times the project has pressed A.</summary>
    public int APresses { get; private set; }

    /// <summary>The direction the game gets: the project's while it holds the D-pad, the player's otherwise.</summary>
    public Heading? GameDirection => Holding ? Wanted : PlayerDirection;

    public void HoldA()
    {
        APresses += AHeld ? 0 : 1;
        Holding = true;
        Wanted = null;
        AHeld = true;
    }

    public void Hold(Heading? direction)
    {
        AHeld = false;
        Holding = true;
        Wanted = direction;
    }

    public void Release()
    {
        AHeld = false;
        Holding = false;
        Wanted = null;
    }
}
