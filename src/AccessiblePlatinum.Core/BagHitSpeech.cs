using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says what a hit on a punching bag did (ST-73): at once when the bag doesn't move, and otherwise when it has stopped
/// and the tyres it ran into are gone. A hit cut short is forgotten unsaid. Never interrupts (plan core/st-63, D7).
/// </summary>
internal sealed class BagHitSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly VisitNumbers _numbers;
    private BagHit? _seen;
    private Travel? _travel;

    public BagHitSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language, VisitNumbers numbers)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _numbers = numbers;
    }

    /// <summary>False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        // A frame that can't be read is let go.
        if (!Overworld.TryRead(_memory, _addresses, out var view))
        {
            return true;
        }

        BagHit? read = null;
        if (view is not null && !VeilstoneGym.TryReadHit(view, out read))
        {
            return true;
        }

        if (view is null || read is not { } hit)
        {
            _seen = null;
            _travel = null;
            return true;
        }

        if (view.ReadMapObjects() is not { } objects)
        {
            return true;
        }

        if (hit == _seen)
        {
            return _travel is null || Arrive(view, objects, _travel);
        }

        _seen = hit;
        return Start(view, objects, hit);
    }

    private bool Start(OverworldView view, IReadOnlyList<MapObjectRecord> objects, BagHit hit)
    {
        _travel = null;
        if (objects.Where(each => VeilstoneGym.IsBag(each) && each.Tile == hit.Bag).Cast<MapObjectRecord?>().FirstOrDefault() is not { } bag)
        {
            return true;
        }

        var reach = VeilstoneGym.Reach(hit.Bag, hit.Heading, VeilstoneGym.TyresOf(objects));
        if (reach.Tiles == 0)
        {
            return Say(Messages.Text(MessageId.DoesntMove, _language));
        }

        var thing = VeilstoneGym.Thing(bag);
        var name = NumberedThing.Named(thing.Name, _numbers.Of(thing), _language);
        var target = hit.Bag.Step(hit.Heading, reach.Tiles);
        _travel = new Travel(thing.Id, name, hit.Bag, target, reach.UpToTyres ? target.Step(hit.Heading) : null);
        return true;
    }

    private bool Arrive(OverworldView view, IReadOnlyList<MapObjectRecord> objects, Travel travel)
    {
        if (!objects.Any(each => VeilstoneGym.IsBag(each) && VeilstoneGym.Thing(each).Id == travel.Bag && each.Tile == travel.To)
            || (travel.Tyres is { } tyres && VeilstoneGym.TyresOf(objects).Contains(tyres)))
        {
            return true;
        }

        _travel = null;
        var said = Messages.Text(MessageId.Joined, _language, travel.Name, Steps.To(travel.To, travel.From, _language));
        return Say(travel.Tyres is null ? said : Messages.Text(MessageId.TyresKnockedDown, _language, said));
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: false);

    private sealed record Travel(int Bag, string Name, Tile From, Tile To, Tile? Tyres);
}
