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
            ? Messages.Text(MessageId.Joined, _language, name, Steps.To(tile, view.Player, _language))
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
        return name is not null && place.Number is { } number ? Messages.Text(place.Numbered, _language, name, number) : name;
    }

}
