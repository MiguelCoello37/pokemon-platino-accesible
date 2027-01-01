namespace AccessiblePlatinum.Core;

/// <summary>
/// One side's party gauge as its balls show it (ST-41): where the game keeps it, which tells a new gauge from the
/// same one; the Pokémon; those standing, with a status condition or not; and those with one.
/// </summary>
internal sealed record PartyGaugeView(uint Address, int Pokemon, int Standing, int WithCondition);
