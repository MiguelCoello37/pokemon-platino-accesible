namespace AccessiblePlatinum.Core;

/// <summary>A move's class, as the moves' data numbers them (`CLASS_PHYSICAL` and the two after it in pret/pokeplatinum).</summary>
internal enum MoveClass
{
    Physical,
    Special,
    Status,
}

/// <summary>What the moves' data says of a move.</summary>
internal sealed class MoveData
{
    public MoveData(MoveClass @class, int power, int accuracy, int pp)
    {
        Class = @class;
        Power = power;
        Accuracy = accuracy;
        Pp = pp;
    }

    public MoveClass Class { get; }

    public int Power { get; }

    public int Accuracy { get; }

    public int Pp { get; }
}
