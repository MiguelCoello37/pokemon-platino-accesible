using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What H and Shift+H say (ST-24, ST-23): the Pokémon of one side in battle, one after the
/// other. One class for both keys, so their "can't read", "Not now" and joining rules don't
/// drift apart (plan core/st-23, D3). Keeps nothing between presses.
/// </summary>
internal sealed class BattlePokemonSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly BattleSide _side;
    private readonly BattlePokemonSentence _sentence;

    public BattlePokemonSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language, BattleSide side)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _side = side;
        _sentence = new BattlePokemonSentence(language);
    }

    /// <summary>The player pressed the side's key: says its Pokémon, interrupting. False when it couldn't be spoken.</summary>
    public bool Press()
    {
        if (!BattlePokemon.TryRead(_memory, _addresses, _side, out var pokemon))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        if (pokemon.Count == 0)
        {
            return Say(Messages.Text(MessageId.NotNow, _language));
        }

        var sentences = pokemon.Select(_sentence.Of).ToList();

        // A name that says nothing is memory that can't be read, as the user chose in ST-20 (plan core/st-24, D3).
        if (sentences.Any(sentence => sentence is null))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        return Say(sentences.Aggregate((first, second) => Messages.Text(MessageId.Sentences, _language, first!, second!))!);
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);
}
