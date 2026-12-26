namespace AccessiblePlatinum.Core;

/// <summary>What V says in one gym: its puzzle's next move.</summary>
internal interface IGymHint
{
    uint Map { get; }

    /// <summary>The sentence for the gym as it is.</summary>
    string Sentence(OverworldView view);
}
