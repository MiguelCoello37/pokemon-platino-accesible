using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Which datum of a list the player is on, moved with J, K and L, going round. Before any press K or L say the
/// first and J the last.
/// </summary>
internal sealed class DataCursor
{
    private int? _position;

    public void Reset() => _position = null;

    public string Move(Direction direction, IReadOnlyList<string> data)
    {
        var position = _position is { } current
            ? direction switch
            {
                Direction.Next => current + 1,
                Direction.Previous => current - 1,
                _ => current,
            }
            : direction == Direction.Previous ? -1 : 0;
        _position = (position + data.Count) % data.Count;
        return data[_position.Value];
    }
}
