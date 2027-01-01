namespace AccessiblePlatinum.Core;

/// <summary>
/// The game having the character for a while during a walk, or being about to (glossary: takeover). Each kind is made anew
/// for each walk, so nothing of one is left for the next (plan core/st-101, section 2).
/// </summary>
internal abstract class Takeover
{
    /// <summary>
    /// The walk is about to push: what was expected of the last push is let go. What to do instead of pushing; null, push.
    /// </summary>
    public virtual WalkFrame? OnPush(WalkPush push) => null;

    /// <summary>A free frame of the walk, before it looks for its way; null, nothing to say of it.</summary>
    public virtual WalkFrame? OnFree(OverworldView view) => null;

    /// <summary>
    /// The game has the character; `view` is null with no overworld. Null when the frame isn't, or can no longer be, this
    /// one's.
    /// </summary>
    public abstract WalkFrame? OnTaken(OverworldView? view);

    /// <summary>
    /// The character is the player's again, and this one had them in the last frame; null, the walk goes on as it was.
    /// </summary>
    public virtual WalkFrame? OnGivenBack(OverworldView view) => null;
}
