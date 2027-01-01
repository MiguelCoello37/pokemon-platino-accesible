using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A walk's A facing a tree or a rock until it is gone (ST-45; frames traced, docs/implementation/breaking-obstacles.md):
/// one script all along, which frees the object before it ends.
/// </summary>
internal sealed class ClearingTheWay : UsingAMove
{
    public ClearingTheWay(IMemory memory, AddressTable addresses)
        : base(memory, addresses)
    {
    }

    protected override int? ScriptFor(MoveKind kind) => ObstacleMove.Of(kind)?.Script;

    protected override bool? Worked(OverworldView view, Tile target, int script) =>
        view.ReadMapObjects() is { } objects
            ? !objects.Any(each => each.InUse && each.Tile == target && each.Script == script)
            : null;
}
