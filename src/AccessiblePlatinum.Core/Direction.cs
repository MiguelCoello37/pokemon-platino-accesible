namespace AccessiblePlatinum.Core;

/// <summary>
/// Which way J, K and L, with or without Shift, go through what they go through: the places of the map or
/// their categories. Not a shortcut, so no other key's shortcut can reach the places (plan core/st-29, D1).
/// </summary>
public enum Direction
{
    Previous,
    Current,
    Next,
}
