using System.Collections.Generic;
using System.Text.RegularExpressions;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class MapItemSteps
{
    // The looks of the Poké Ball on the ground: generated/object_events_gfx.txt, line 88 (plan core/st-36).
    internal const int PokeBall = 87;

    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly Dictionary<(int Dx, int Dz), int> _byPlace = new();

    public MapItemSteps(PlacesGame places, PlacesSteps placesSteps)
    {
        _places = places;
        _placesSteps = placesSteps;
    }

    /// <summary>
    /// Puts the Poké Balls a list names, relative to where the player stands: "a Poké Ball 2 steps up and another 5 steps up".
    /// A hidden item adds nothing: the tool doesn't read what isn't a map object (plan core/st-36, D2).
    /// </summary>
    internal void AddPokeBalls(string list)
    {
        foreach (Match each in Regex.Matches(list, "Poké Ball (" + PlacesSteps.Where + ")(?: and another (" + PlacesSteps.Where + "))?"))
        {
            AddOne(each.Groups[1].Value);
            if (each.Groups[2].Success)
            {
                AddOne(each.Groups[2].Value);
            }
        }
    }

    [Given(@"^the player has pressed ((?:Shift\+)?[JKLG])$")]
    public void GivenThePlayerHasPressed(string key) => _placesSteps.Press(key, held: false);

    [When(@"^the player picks up the Poké Ball (" + PlacesSteps.Where + ")$")]
    public void WhenThePlayerPicksUpAPokeBall(string where) => _places.PickUpObject(_byPlace[PlacesSteps.Offset(where)]);

    private void AddOne(string where)
    {
        var offset = PlacesSteps.Offset(where);
        _byPlace[offset] = _places.AddObject(PokeBall, _places.X + offset.Dx, _places.Z + offset.Dz, 1);
    }
}
