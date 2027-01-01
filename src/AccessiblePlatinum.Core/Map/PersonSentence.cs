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
    public string? Of(PersonCall call, int? number, Tile tile, int facing, SavedGame savedGame, Tile player, string language)
    {
        if (NameOf(call, number, savedGame, language) is not { } numbered)
        {
            return null;
        }

        var steps = Steps.To(tile, player, language);
        var way = Looking(facing, language);
        return Messages.Text(MessageId.Joined, language, numbered, way is null ? steps : Messages.Text(MessageId.Joined, language, steps, way));
    }

    /// <summary>The name, numbered when the map repeats it; null when what it needs can't be read.</summary>
    public string? NameOf(PersonCall call, int? number, SavedGame savedGame, string language)
    {
        var name = Called(call, savedGame, language);
        return name is not null && number is { } n ? Messages.Text(MessageId.PlaceNumbered, language, name, n) : name;
    }

    private string? Called(PersonCall call, SavedGame savedGame, string language) => call.Kind switch
    {
        LooksKind.Pokemon => _species.Name(call.Species),
        LooksKind.Rival => savedGame.ReadRivalName() is { } rival ? GameText.Speech(rival, 0, rival.Length) : null,
        _ => PersonNames.Text(call.Name, language),
    };

    // 0 north, 1 south, 2 west, 3 east (include/constants/map_object.h); a way the game doesn't have isn't said.
    private static string? Looking(int facing, string language) => facing switch
    {
        0 => Messages.Text(MessageId.LookingUp, language),
        1 => Messages.Text(MessageId.LookingDown, language),
        2 => Messages.Text(MessageId.LookingLeft, language),
        3 => Messages.Text(MessageId.LookingRight, language),
        _ => null,
    };
}
