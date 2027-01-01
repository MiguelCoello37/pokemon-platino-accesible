using System.Collections.Generic;
using System.Text.RegularExpressions;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ObstacleSteps
{
    // The looks of the obstacles: generated/object_events_gfx.txt, lines 85 to 87 (plan core/st-37).
    internal const int RockToPush = 84;
    internal const int RockToBreak = 85;
    internal const int TreeToCut = 86;

    private const string KindPattern = "tree to cut|rock to break|rock to push";

    private readonly PlacesGame _places;
    private readonly Dictionary<(int Dx, int Dz), int> _byPlace = new();

    public ObstacleSteps(PlacesGame places) => _places = places;

    /// <summary>
    /// Puts the obstacles a list names, relative to where the player stands: "a tree to cut 2 steps up, another 5 steps up".
    /// "another" is one more of the kind named before it.
    /// </summary>
    internal void AddObstacles(string list)
    {
        var kind = string.Empty;
        foreach (Match each in Regex.Matches(list, "(?:a (" + KindPattern + ")|another) (" + PlacesSteps.Where + ")"))
        {
            if (each.Groups[1].Success)
            {
                kind = each.Groups[1].Value;
            }

            // The "another" of a list of Poké Balls is theirs.
            if (kind.Length == 0)
            {
                continue;
            }

            var offset = PlacesSteps.Offset(each.Groups[2].Value);
            var looks = kind switch { "tree to cut" => TreeToCut, "rock to break" => RockToBreak, _ => RockToPush };
            _byPlace[offset] = _places.AddObject(looks, _places.X + offset.Dx, _places.Z + offset.Dz, 1);
        }
    }

    [When(@"^the player (?:cuts the tree|breaks the rock) (" + PlacesSteps.Where + ")$")]
    public void WhenThePlayerRemovesAnObstacle(string where) => _places.PickUpObject(_byPlace[PlacesSteps.Offset(where)]);

    [When(@"^the player pushes the rock (" + PlacesSteps.Where + @") (\d+) steps? further up, walking behind it$")]
    public void WhenThePlayerPushesARock(string where, int steps)
    {
        var rock = _byPlace[PlacesSteps.Offset(where)];
        for (var i = 0; i < steps; i++)
        {
            _places.WalkObject(rock, 0, -1);
            _places.Step(0, -1);
        }
    }
}
