namespace AccessiblePlatinum.Core;

/// <summary>What a battle's box shows of a Pokémon on the top screen.</summary>
internal sealed class BattlePokemonView
{
    public BattlePokemonView(
        BattleSide side,
        ushort[] name,
        int level,
        BoxGender gender,
        int filledPixels,
        int hp,
        int maximumHp,
        BoxCondition condition,
        bool caught,
        int? experienceSteps)
    {
        Side = side;
        Name = name;
        Level = level;
        Gender = gender;
        FilledPixels = filledPixels;
        Hp = hp;
        MaximumHp = maximumHp;
        Condition = condition;
        Caught = caught;
        ExperienceSteps = experienceSteps;
    }

    public BattleSide Side { get; }

    /// <summary>The name, in the game's characters.</summary>
    public ushort[] Name { get; }

    public int Level { get; }

    public BoxGender Gender { get; }

    /// <summary>The HP bar's filled pixels, from 0 to <see cref="HpBar.Pixels"/>.</summary>
    public int FilledPixels { get; }

    /// <summary>The HP as the player's box draws them in numbers, from 0 to <see cref="MaximumHp"/>.</summary>
    public int Hp { get; }

    public int MaximumHp { get; }

    public BoxCondition Condition { get; }

    /// <summary>Whether the box shows the small Poké Ball of a species already caught.</summary>
    public bool Caught { get; }

    /// <summary>The experience bar's filled steps, from 0 to <see cref="ExperienceBar.Steps"/>; null where the game shows no bar.</summary>
    public int? ExperienceSteps { get; }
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
