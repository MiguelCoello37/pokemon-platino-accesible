namespace AccessiblePlatinum.Core;

/// <summary>
/// A walk's A at the shore until the character surfs (plan core/st-84, section 2; frames traced,
/// docs/implementation/starting-to-surf.md): after the script of the question come the surf's own task and the script
/// again.
/// </summary>
internal sealed class StartingToSurf : UsingAMove
{
    // The question of Surf and no other script (plan core/st-84, D2).
    private const int Question = 10004;

    public StartingToSurf(IMemory memory, AddressTable addresses)
        : base(memory, addresses)
    {
    }

    protected override bool OwnTaskFollows => true;

    protected override int? ScriptFor(MoveKind kind) => kind == MoveKind.Surf ? Question : null;

    protected override bool? Worked(OverworldView view, Tile target, int script) =>
        view.ReadAvatarState() is { } avatar ? avatar == AvatarState.Surfing : null;
}
