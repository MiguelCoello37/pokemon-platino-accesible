namespace AccessiblePlatinum.Core;

/// <summary>What a walk may do in a frame that isn't only its own.</summary>
internal enum WalkAction
{
    /// <summary>The pad stays as the last push left it.</summary>
    KeepPushing,

    /// <summary>The D-pad is held empty.</summary>
    HoldNothing,

    PressA,

    /// <summary>The D-pad is held empty while the game takes the character along: the walk follows where they are.</summary>
    Carried,

    /// <summary>The walk goes on, and looks for its way again.</summary>
    LookAgain,

    /// <summary>The walk has gone through its goal: the pad is the player's again.</summary>
    GoThrough,

    /// <summary>The walk ends, silent.</summary>
    End,

    /// <summary>The walk ends saying that the memory can't be read.</summary>
    Unreadable,
}

/// <summary>What a walk does with a frame, and what it says first, if anything.</summary>
internal readonly record struct WalkFrame(WalkAction Action, string? Says = null)
{
    public static implicit operator WalkFrame(WalkAction action) => new(action);
}
