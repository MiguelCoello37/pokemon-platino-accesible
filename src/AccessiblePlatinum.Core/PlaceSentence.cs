using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How a place is said (ST-19, ST-25): its name, numbered when the map repeats it or a
/// connection has several accesses, and the steps from the player to its nearest tile,
/// sideways first.
/// </summary>
internal sealed class PlaceSentence
{
    private readonly string _language;

    public PlaceSentence(string language)
    {
        _language = language;
    }

    /// <summary>The whole sentence; null when the saved game a mailbox's name needs can't be read.</summary>
    public string? Of(Place place, Tile tile, OverworldView view) =>
        Name(place, view.SavedGame) is { } name
            ? Messages.Text(MessageId.Joined, _language, name, Directions(tile, view.Player))
            : null;

    // The mailboxes' names come from the saved game.
    private string? Name(Place place, SavedGame savedGame)
    {
        string? name = place.Name switch
        {
            PlaceNameId.RivalsHouse => savedGame.ReadRivalName() is { } rival
                ? PlaceNames.Text(place.Name, _language, GameText.Speech(rival, 0, rival.Length))
                : null,
            PlaceNameId.AssistantsHouse => savedGame.ReadPlayerIsGirl() is { } isGirl
                ? PlaceNames.Text(isGirl ? PlaceNameId.LucasHouse : PlaceNameId.DawnsHouse, _language)
                : null,
            _ => PlaceNames.Text(place.Name, _language),
        };
        var numbered = place.Key.Kind == PlaceKind.Connection ? MessageId.AccessNumbered : MessageId.PlaceNumbered;
        return name is not null && place.Number is { } number ? Messages.Text(numbered, _language, name, number) : name;
    }

    // A direction with no steps isn't said, and none at all is "here".
    private string Directions(Tile tile, Tile player)
    {
        var parts = new List<string>();
        var sideways = tile.X - player.X;
        var ahead = tile.Z - player.Z;
        if (sideways != 0)
        {
            parts.Add(Messages.Text(sideways < 0 ? MessageId.StepsLeft : MessageId.StepsRight, _language, Math.Abs(sideways)));
        }

        if (ahead != 0)
        {
            parts.Add(Messages.Text(ahead < 0 ? MessageId.StepsUp : MessageId.StepsDown, _language, Math.Abs(ahead)));
        }

        return parts.Count == 0
            ? Messages.Text(MessageId.Here, _language)
            : parts.Aggregate((first, second) => Messages.Text(MessageId.Joined, _language, first, second));
    }
}
