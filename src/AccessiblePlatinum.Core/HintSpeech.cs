using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What V says: the hint of the gym the player is in, and "Ahora no" anywhere else. Interrupts, as every key.
/// </summary>
internal sealed class HintSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly IReadOnlyList<IGymHint> _gyms;

    public HintSpeech(IMemory memory, AddressTable addresses, WayOfMap ways, ISpeech speech, string language, VisitNumbers numbers)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _gyms = new IGymHint[] { new VeilstoneHint(ways, language, numbers) };
    }

    /// <summary>False when it couldn't be spoken.</summary>
    public bool Press() => _speech.Speak(Sentence(), interrupt: true);

    private string Sentence()
    {
        if (!Overworld.TryRead(_memory, _addresses, out var view))
        {
            return Text(MessageId.MemoryUnreadable);
        }

        var gym = view is null ? null : _gyms.FirstOrDefault(each => each.Map == view.Map);
        return gym is null ? Text(MessageId.NotNow) : gym.Say(view!);
    }

    private string Text(MessageId message) => Messages.Text(message, _language);
}
