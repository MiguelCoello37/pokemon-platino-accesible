namespace AccessiblePlatinum.Core;

/// <summary>A tile of one of the Canalave Gym's floors: the tile and the floor's height, or the height a lift is carrying someone at.</summary>
internal readonly record struct FloorTile(Tile Tile, int Height)
{
    public static FloorTile Of(MapObjectRecord someone) => new(someone.Tile, someone.Height);

    /// <summary>The ride of a lift that goes from here to the other.</summary>
    public Ride RideTo(FloorTile other)
    {
        if (other.Height != Height)
        {
            return other.Height > Height ? Ride.LiftUp : Ride.LiftDown;
        }

        if (other.Tile.X != Tile.X)
        {
            return other.Tile.X > Tile.X ? Ride.PlatformRight : Ride.PlatformLeft;
        }

        return other.Tile.Z > Tile.Z ? Ride.PlatformDown : Ride.PlatformUp;
    }
}
