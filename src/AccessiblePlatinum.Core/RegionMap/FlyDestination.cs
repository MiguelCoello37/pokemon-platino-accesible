namespace AccessiblePlatinum.Core;

/// <summary>A place Fly can take the player to.</summary>
internal sealed class FlyDestination
{
    public FlyDestination(bool canFly, bool isSquareOfARoute)
    {
        CanFly = canFly;
        IsSquareOfARoute = isSquareOfARoute;
    }

    public bool CanFly { get; }

    /// <summary>One square of a route, as Pal Park's; otherwise a city, a town or the Pokémon League.</summary>
    public bool IsSquareOfARoute { get; }
}
