namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What a gym with a puzzle on its floor does while the character walks over it.</summary>
internal interface IWalkingGym
{
    /// <summary>Whether a hit holds the character; `Tick` moves it on.</summary>
    bool Hitting { get; }

    void Tick();

    /// <summary>Walking into the tile hits what stands there.</summary>
    bool TryHit(int x, int z, Heading heading);

    /// <summary>Whether the character can take this step; null where the floor's own rule decides.</summary>
    bool? CanStep((int X, int Z) from, (int X, int Z) to);

    /// <summary>A frame of the walk has passed.</summary>
    void FramePassed();
}
