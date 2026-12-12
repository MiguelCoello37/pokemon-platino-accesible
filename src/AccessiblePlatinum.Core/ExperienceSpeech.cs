namespace AccessiblePlatinum.Core;

/// <summary>
/// What Shift+E says (ST-51): the name of the player's Pokémon in battle and how full its
/// experience bar is, the player's own where there is a partner's. Keeps nothing between presses.
/// </summary>
internal sealed class ExperienceSpeech
{
    // At this level the game draws the bar empty, whatever the experience (`DrawGauge`).
    private const int LastLevel = 100;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly BattlePokemonSentence _sentence;

    public ExperienceSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _sentence = new BattlePokemonSentence(language);
    }

    /// <summary>The player pressed the key: says the bar, interrupting. False when it couldn't be spoken.</summary>
    public bool Press()
    {
        if (!BattlePokemon.TryRead(_memory, _addresses, BattleSide.Player, out var pokemon))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        // A double battle shows no bar.
        if (pokemon.Count == 0 || pokemon[0].ExperienceSteps is not { } steps)
        {
            return Say(Messages.Text(MessageId.NotNow, _language));
        }

        if (_sentence.NameOf(pokemon[0]) is not { } name)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        var bar = pokemon[0].Level >= LastLevel
            ? Messages.Text(MessageId.MaximumLevel, _language)
            : Messages.Text(MessageId.ExperiencePercent, _language, Gauge.Percent(steps, ExperienceBar.Steps));
        return Say(Messages.Text(MessageId.Joined, _language, name, bar));
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);
}
