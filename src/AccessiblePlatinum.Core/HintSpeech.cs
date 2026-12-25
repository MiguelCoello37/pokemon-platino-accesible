using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What V says in the Veilstone Gym (ST-74): the punching bag to hit next and which way, worked out at each press from the
/// gym as it is. It keeps nothing between presses and never changes what is selected. Interrupts, as every key.
/// </summary>
internal sealed class HintSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly WayOfMap _ways;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly VisitNumbers _numbers;

    public HintSpeech(IMemory memory, AddressTable addresses, WayOfMap ways, ISpeech speech, string language, VisitNumbers numbers)
    {
        _memory = memory;
        _addresses = addresses;
        _ways = ways;
        _speech = speech;
        _language = language;
        _numbers = numbers;
    }

    /// <summary>False when it couldn't be spoken.</summary>
    public bool Press() => _speech.Speak(Sentence(), interrupt: true);

    private string Sentence()
    {
        if (!Overworld.TryRead(_memory, _addresses, out var view))
        {
            return Text(MessageId.MemoryUnreadable);
        }

        if (view is null || view.Map != VeilstoneGym.Map)
        {
            return Text(MessageId.NotNow);
        }

        if (!VeilstoneGym.TryReadHit(view, out var underWay) || view.ReadMapObjects() is not { } objects)
        {
            return Text(MessageId.MemoryUnreadable);
        }

        var tyres = VeilstoneGym.TyresOf(objects);
        // A hit that leaves the bag where it is changes nothing, so it doesn't silence the hint (plan core/st-74, D3).
        if (underWay is { } hit && VeilstoneGym.Reach(hit.Bag, hit.Heading, tyres).Tiles > 0)
        {
            return Text(MessageId.NotNow);
        }

        if (!_ways.TryReadFloor(view, out var floor))
        {
            return Text(MessageId.MemoryUnreadable);
        }

        var bags = objects.Where(VeilstoneGym.IsBag).ToList();
        var found = GymWay.FirstHit(floor, bags.Select(each => each.Tile).ToList(), tyres, view.Player);
        if (found.Open)
        {
            return Text(MessageId.LeaderInReach);
        }

        if (found.Hit is not { } next)
        {
            return Text(MessageId.NotNow);
        }

        _numbers.Remember(objects.Where(VeilstoneGym.Stands).Select(VeilstoneGym.Thing));
        var thing = VeilstoneGym.Thing(bags.First(each => each.Tile == next.Bag));
        var name = NumberedThing.Named(thing.Name, _numbers.Of(thing), _language);
        return Messages.Text(MessageId.GymHint, _language, name, Text(Towards(next.Heading)));
    }

    private static MessageId Towards(Heading heading) => heading switch
    {
        Heading.Left => MessageId.TowardsLeft,
        Heading.Right => MessageId.TowardsRight,
        Heading.Up => MessageId.TowardsUp,
        _ => MessageId.TowardsDown,
    };

    private string Text(MessageId message) => Messages.Text(message, _language);
}
