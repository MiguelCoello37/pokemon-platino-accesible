using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What H says (ST-24): the opposing Pokémon in battle, from left to right. Keeps nothing between presses.</summary>
internal sealed class OpposingPokemonSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly BattlePokemonSentence _sentence;

    public OpposingPokemonSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _sentence = new BattlePokemonSentence(language);
    }

    /// <summary>The player pressed H: says the opposing Pokémon, interrupting. False when it couldn't be spoken.</summary>
    public bool Press()
    {
        if (!BattlePokemon.TryReadOpposing(_memory, _addresses, out var opposing))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        if (opposing.Count == 0)
        {
            return Say(Messages.Text(MessageId.NotNow, _language));
        }

        var sentences = opposing.Select(_sentence.Of).ToList();

        // A name that says nothing is memory that can't be read, as the user chose in ST-20 (plan core/st-24, D3).
        if (sentences.Any(sentence => sentence is null))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        return Say(sentences.Aggregate((first, second) => Messages.Text(MessageId.Sentences, _language, first!, second!))!);
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);
}
