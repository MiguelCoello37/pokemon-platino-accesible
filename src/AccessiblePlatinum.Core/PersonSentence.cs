namespace AccessiblePlatinum.Core;

/// <summary>
/// How a person is said (ST-35): their name, numbered when the map repeats it, the steps to the tile they stand on and the
/// way they look.
/// </summary>
internal sealed class PersonSentence
{
    private readonly SpeciesWords _species;

    public PersonSentence(SpeciesWords species)
    {
        _species = species;
    }

    /// <summary>The whole sentence; null when what the name needs, the rival's name or the species', can't be read.</summary>
    public string? Of(PersonCall call, int? number, Tile tile, int facing, OverworldView view, string language)
    {
        if (Name(call, view.SavedGame, language) is not { } name)
        {
            return null;
        }

        var numbered = number is { } n ? Messages.Text(MessageId.PlaceNumbered, language, name, n) : name;
        var steps = Steps.To(tile, view.Player, language);
        return Messages.Text(MessageId.Joined, language, numbered, Messages.Text(MessageId.Joined, language, steps, Looking(facing, language)));
    }

    private string? Name(PersonCall call, SavedGame savedGame, string language) => call.Kind switch
    {
        LooksKind.Pokemon => _species.Name(call.Species),
        LooksKind.Rival => savedGame.ReadRivalName() is { } rival ? GameText.Speech(rival, 0, rival.Length) : null,
        _ => PersonNames.Text(call.Name, language),
    };

    // 0 north, 1 south, 2 west, 3 east (include/constants/map_object.h).
    private static string Looking(int facing, string language) => Messages.Text(
        facing switch
        {
            0 => MessageId.LookingUp,
            1 => MessageId.LookingDown,
            2 => MessageId.LookingLeft,
            _ => MessageId.LookingRight,
        },
        language);
}
