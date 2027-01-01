using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How a page of a Pokémon's data is said (ST-54): its title, the data shown beside every page and the page's own,
/// each as a list, so they can also be gone through one by one. A page no story covers yet has no data.
/// </summary>
internal sealed class PokemonDataSentence
{
    private const int LastLevel = 100;
    private const int ShownIdRange = 0x10000;
    private const int HpStat = 0;

    private static readonly MessageId[] Marks =
    {
        MessageId.MarkCircle, MessageId.MarkTriangle, MessageId.MarkSquare,
        MessageId.MarkHeart, MessageId.MarkStar, MessageId.MarkDiamond,
    };

    private readonly PokemonDataWords _words;
    private readonly MetWords _met;
    private readonly MovesPageSentence _moves;
    private readonly string _language;

    public PokemonDataSentence(PokemonDataWords words, MetWords met, MovesPageSentence moves, string language)
    {
        _words = words;
        _met = met;
        _moves = moves;
        _language = language;
    }

    /// <summary>The whole page; the title alone when it has no data.</summary>
    public string Page(PokemonDataView view)
    {
        if (_words.Title(view.Page) is not { } title)
        {
            return Unreadable;
        }

        if (view.Page == PokemonDataPage.Moves)
        {
            return _moves.Whole(view, title, () => Beside(view.Pokemon)) ?? Unreadable;
        }

        if (!HasOwnData(view))
        {
            return title;
        }

        return Beside(view.Pokemon) is { } beside && Own(view) is { } own
            ? Say(MessageId.DataPage, title, Join(beside), view.Page == PokemonDataPage.TrainerNotes ? Stop(own) : Join(own))
            : Unreadable;
    }

    /// <summary>The page's data one by one; empty when it has none, and null when they can't be read.</summary>
    public IReadOnlyList<string>? Data(PokemonDataView view)
    {
        if (view.Page == PokemonDataPage.Moves)
        {
            return _moves.Data(view, () => Beside(view.Pokemon));
        }

        if (!HasOwnData(view))
        {
            return new string[0];
        }

        return Beside(view.Pokemon) is { } beside && Own(view) is { } own ? beside.Concat(own).ToList() : null;
    }

    // An egg's pages after the information are another story's (ST-66): until then, the title alone; so is a page no story covers yet.
    private static bool HasOwnData(PokemonDataView view) =>
        view.Page == PokemonDataPage.Information
        || (view.Page is PokemonDataPage.TrainerNotes or PokemonDataPage.Stats && !view.Pokemon.IsEgg);

    private List<string>? Own(PokemonDataView view) => view.Page switch
    {
        PokemonDataPage.Information => Information(view),
        PokemonDataPage.TrainerNotes => Notes(view),
        _ => Stats(view),
    };

    private string Unreadable => Say(MessageId.MemoryUnreadable);

    private List<string>? Beside(PokemonDataFields pokemon)
    {
        if (pokemon.Nickname is not { } name
            || PokemonHeading.Parts(name, pokemon.Level, pokemon.Gender, _language) is not { } data
            || _words.Item(pokemon.Ball) is not { } ball
            || (pokemon.HeldItem == 0 ? _words.NoItem() : _words.Item(pokemon.HeldItem)) is not { } item)
        {
            return null;
        }

        var beside = data.ToList();
        if (TeamSentence.Condition(pokemon.Condition) is { } condition)
        {
            beside.Add(Say(condition));
        }

        beside.Add(ball);
        beside.Add(Say(MessageId.Item, item));
        if (pokemon.IsShiny)
        {
            beside.Add(Say(MessageId.Shiny));
        }

        if (pokemon.Pokerus != PokerusState.None)
        {
            beside.Add(Say(pokemon.Pokerus == PokerusState.Cured ? MessageId.PokerusCured : MessageId.Pokerus));
        }

        var marks = Marks.Where((_, bit) => (pokemon.Markings & (1 << bit)) != 0).Select(mark => Say(mark)).ToList();
        if (marks.Count > 0)
        {
            beside.Add(Say(MessageId.Markings, Join(marks)));
        }

        return beside;
    }

    // The game's order: the nature, when and where it was met, the characteristic and the favourite flavour, which a Pokémon
    // of a special egg doesn't have.
    private List<string>? Notes(PokemonDataView view)
    {
        var pokemon = view.Pokemon;
        if (view.Blocks is not { } blocks)
        {
            return null;
        }

        var notes = new List<string>();
        if (PokemonDataWords.HasNature(pokemon.Nature))
        {
            if (_words.Nature(pokemon.Nature) is not { } nature)
            {
                return null;
            }

            notes.Add(nature);
        }

        // Only this sentence says it can't be read when it can't: the player asked to still hear the rest of the notes.
        notes.Add(view.Player is { } player && _met.Sentence(blocks, player) is { } met ? met : Unreadable);
        var (stat, remainder) = Characteristic.Of(blocks.Personality, blocks.Ivs);
        if (_words.CharacteristicSentence(stat, remainder) is not { } characteristic)
        {
            return null;
        }

        notes.Add(characteristic);
        if (!blocks.HasFavouriteFlavour)
        {
            return notes;
        }

        if (_words.Flavour(pokemon.FavouriteFlavour) is not { } flavour)
        {
            return null;
        }

        notes.Add(flavour);
        return notes;
    }

    // As the screen shows them: the HP with its maximum, each stat, and the ability with its description as one datum.
    private List<string>? Stats(PokemonDataView view)
    {
        var pokemon = view.Pokemon;
        var numbers = new[] { pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed };
        if (_words.StatLabel(HpStat) is not { } hpLabel
            || _words.AbilityLabel() is not { } abilityLabel
            || _words.AbilityName(pokemon.Ability) is not { } ability
            || _words.AbilityDescription(pokemon.Ability) is not { } description)
        {
            return null;
        }

        var stats = new List<string> { Say(MessageId.HpValue, hpLabel, pokemon.Hp, pokemon.MaximumHp) };
        for (var at = 0; at < numbers.Length; at++)
        {
            if (_words.StatLabel(HpStat + 1 + at) is not { } label)
            {
                return null;
            }

            stats.Add(Say(MessageId.StatValue, label, numbers[at]));
        }

        stats.Add(Say(MessageId.AbilityValue, abilityLabel, ability, description));
        return stats;
    }

    private List<string>? Information(PokemonDataView view)
    {
        var pokemon = view.Pokemon;
        if (Number(pokemon.Species, view.NationalPokedex) is not { } number
            || pokemon.SpeciesName is not { } speciesName
            || PokemonHeading.NameOf(speciesName) is not { } species
            || _words.Type(pokemon.TypeOne) is not { } first
            || pokemon.TrainerName is not { } trainerName
            || PokemonHeading.NameOf(trainerName) is not { } trainer)
        {
            return null;
        }

        string type;
        if (pokemon.TypeTwo == pokemon.TypeOne)
        {
            type = Say(MessageId.TypeOne, first);
        }
        else if (_words.Type(pokemon.TypeTwo) is { } second)
        {
            type = Say(MessageId.TypeTwo, first, second);
        }
        else
        {
            return null;
        }

        var toNext = pokemon.Level >= LastLevel ? 0 : pokemon.NextLevelExperience - pokemon.Experience;
        return new List<string>
        {
            number,
            Say(MessageId.Species, species),
            type,
            Say(MessageId.OriginalTrainer, trainer),
            Say(MessageId.TrainerId, (pokemon.TrainerId % ShownIdRange).ToString("D5")),
            Say(MessageId.ExperiencePoints, pokemon.Experience),
            Say(MessageId.ToNextLevel, toNext),
        };
    }

    // As the screen shows it: 3 digits, or the game's word for a species without a number.
    private string? Number(int species, bool nationalPokedex)
    {
        var number = nationalPokedex ? species : _words.SinnohNumber(species);
        return number switch
        {
            null => null,
            0 => _words.UnknownNumber() is { } unknown ? Say(MessageId.DexNumber, unknown) : null,
            { } known => Say(MessageId.DexNumber, known.ToString("D3")),
        };
    }

    private string Say(MessageId id, params object[] arguments) => Messages.Text(id, _language, arguments);

    private string Stop(IEnumerable<string> sentences) => sentences.Aggregate((first, second) => Say(MessageId.StoppedSentences, first, second));

    private string Join(IEnumerable<string> data) => data.Aggregate((first, second) => Say(MessageId.Joined, first, second));
}
