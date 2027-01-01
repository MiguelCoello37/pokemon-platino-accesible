using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The move that removes an obstacle from a way (ST-45), with what the game asks for it (pret/pokeplatinum, commit 79f40c4:
/// res/field/scripts/field_moves.s; docs/implementation/breaking-obstacles.md). An obstacle is told by the script A runs
/// on it: a rock of Stark Mountain has the looks of one to break and none (plan core/st-45, D1).
/// </summary>
internal sealed class ObstacleMove
{
    private const int CoalBadge = 0;
    private const int ForestBadge = 1;
    private const int CutMove = 15;
    private const int RockSmashMove = 249;

    private static readonly ObstacleMove[] All =
    {
        new(10000, ForestBadge, CutMove, MoveKind.Cut, MessageId.HmCut, MessageId.ForestBadge),
        new(10001, CoalBadge, RockSmashMove, MoveKind.Break, MessageId.HmRockSmash, MessageId.CoalBadge),
    };

    private readonly int _badge;
    private readonly int _move;
    private readonly MessageId _moveName;
    private readonly MessageId _badgeName;

    private ObstacleMove(int script, int badge, int move, MoveKind kind, MessageId moveName, MessageId badgeName)
    {
        Script = script;
        _badge = badge;
        _move = move;
        Kind = kind;
        _moveName = moveName;
        _badgeName = badgeName;
    }

    public int Script { get; }

    public MoveKind Kind { get; }

    /// <summary>The one that removes the object that runs this script; null for any other.</summary>
    public static ObstacleMove? Of(int script) => All.FirstOrDefault(move => move.Script == script);

    /// <summary>The one a move of a way is; null for a move that removes nothing.</summary>
    public static ObstacleMove? Of(MoveKind kind) => All.FirstOrDefault(move => move.Kind == kind);

    /// <summary>
    /// The names of what the player lacks to use it, the move and then the badge; empty when they can, null when the saved
    /// game can't be read.
    /// </summary>
    public IReadOnlyList<MessageId>? ReadMissing(SavedGame save)
    {
        if (save.ReadTeamKnows(_move) is not { } knows || save.ReadHasBadge(_badge) is not { } badge)
        {
            return null;
        }

        var missing = new List<MessageId>();
        if (!knows)
        {
            missing.Add(_moveName);
        }

        if (!badge)
        {
            missing.Add(_badgeName);
        }

        return missing;
    }
}
