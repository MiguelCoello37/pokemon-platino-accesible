using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A walk's A facing a tree or a rock until it is gone (ST-45; frames traced, docs/implementation/breaking-obstacles.md):
/// one script all along, which frees the object before it ends.
/// </summary>
internal sealed class ClearingTheWay : UsingAMove
{
    private readonly int _obstacleScript;

    public ClearingTheWay(IMemory memory, AddressTable addresses, ObstacleMove obstacle, Tile tile)
        : base(memory, addresses, obstacle.Script, obstacle.Kind, tile) => _obstacleScript = obstacle.Script;

    public override bool? Worked(OverworldView view) =>
        view.ReadMapObjects() is { } objects
            ? !objects.Any(each => each.InUse && each.Tile == Target && each.Script == _obstacleScript)
            : null;
}
