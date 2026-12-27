namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The D-pad the project holds, and the directions the player holds on it.</summary>
public sealed class FakePad : IPad
{
    public bool Holding { get; private set; }

    public Heading? Wanted { get; private set; }

    public Heading? PlayerDirection { get; set; }

    public bool PlayerHoldsDirection => PlayerDirection is not null;

    public bool AHeld { get; private set; }

    /// <summary>Whether the project holds B.</summary>
    public bool BHeld { get; private set; }

    /// <summary>How many times the project has pressed B.</summary>
    public int BPresses { get; private set; }

    /// <summary>How many times the project has pressed A.</summary>
    public int APresses { get; private set; }

    /// <summary>The direction the game gets: the project's while it holds the D-pad, the player's otherwise.</summary>
    public Heading? GameDirection => Holding ? Wanted : PlayerDirection;

    public void HoldA()
    {
        APresses += AHeld ? 0 : 1;
        BHeld = false;
        Holding = true;
        Wanted = null;
        AHeld = true;
    }

    public void Hold(Heading? direction, bool run = false)
    {
        BPresses += run && !BHeld ? 1 : 0;
        BHeld = run;
        AHeld = false;
        Holding = true;
        Wanted = direction;
    }

    public void Release()
    {
        BHeld = false;
        AHeld = false;
        Holding = false;
        Wanted = null;
    }
}
