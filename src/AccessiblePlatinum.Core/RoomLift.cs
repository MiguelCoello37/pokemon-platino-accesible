namespace AccessiblePlatinum.Core;

/// <summary>A lift that joins the high part of a room of Iron Island's cave to its low one (glossary: room lift).</summary>
/// <param name="Map">The room it is in.</param>
/// <param name="SavedNumber">Which lift the saved game says it is.</param>
/// <param name="Lift">Both its ends on the one tile that rides it, at the low part's height and the high one's.</param>
/// <param name="FirstTile">The first of the 3 by 2 tiles its plate covers.</param>
internal sealed record RoomLift(uint Map, int SavedNumber, Lift Lift, Tile FirstTile)
{
    private const int Width = 3;
    private const int Depth = 2;

    public bool Covers(Tile tile) =>
        tile.X >= FirstTile.X && tile.X < FirstTile.X + Width && tile.Z >= FirstTile.Z && tile.Z < FirstTile.Z + Depth;
}
