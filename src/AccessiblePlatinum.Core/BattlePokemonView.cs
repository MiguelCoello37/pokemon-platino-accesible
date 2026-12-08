namespace AccessiblePlatinum.Core;

/// <summary>What a battle's box shows of a Pokémon on the top screen.</summary>
internal sealed class BattlePokemonView
{
    public BattlePokemonView(ushort[] name, int level, BoxGender gender, int filledPixels, BoxCondition condition, bool caught)
    {
        Name = name;
        Level = level;
        Gender = gender;
        FilledPixels = filledPixels;
        Condition = condition;
        Caught = caught;
    }

    /// <summary>The name, in the game's characters.</summary>
    public ushort[] Name { get; }

    public int Level { get; }

    public BoxGender Gender { get; }

    /// <summary>The HP bar's filled pixels, from 0 to <see cref="HpBar.Pixels"/>.</summary>
    public int FilledPixels { get; }

    public BoxCondition Condition { get; }

    /// <summary>Whether the box shows the small Poké Ball of a species already caught.</summary>
    public bool Caught { get; }
}

/// <summary>The gender a box shows, numbered as the game keeps it.</summary>
internal enum BoxGender
{
    Male = 0,
    Female = 1,
    None = 2,
}

/// <summary>The status condition a box shows, numbered as the game keeps it; badly poisoned is poisoned.</summary>
internal enum BoxCondition
{
    None = 0,
    Asleep = 1,
    Poisoned = 2,
    Burned = 3,
    Frozen = 4,
    Paralyzed = 5,
}
