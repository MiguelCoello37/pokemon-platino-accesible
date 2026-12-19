namespace AccessiblePlatinum.Core;

/// <summary>A move the Pokémon knows, in its place on the page, with its own PP.</summary>
internal sealed record KnownMove(int Place, int Number, int Left, int Maximum);
