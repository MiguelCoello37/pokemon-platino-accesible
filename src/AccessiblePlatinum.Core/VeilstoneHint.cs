using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// What V says in the Veilstone Gym (ST-74): the punching bag to hit next and which way, worked out at each press from the
/// gym as it is. It keeps nothing between presses and never changes what is selected.
/// </summary>
internal sealed class VeilstoneHint : IGymHint
{
    private readonly WayOfMap _ways;
    private readonly string _language;
    private readonly VisitNumbers _numbers;

    public VeilstoneHint(WayOfMap ways, string language, VisitNumbers numbers)
    {
        _ways = ways;
        _language = language;
        _numbers = numbers;
    }

    public uint Map => VeilstoneGym.Map;

    public string Sentence(OverworldView view)
    {
        if (!VeilstoneGym.TryReadHit(view, out var underWay) || view.ReadMapObjects() is not { } objects)
        {
            return Text(MessageId.MemoryUnreadable);
        }

        var tyres = VeilstoneGym.TyresOf(objects);
        // A hit that leaves the bag where it is changes nothing, so it doesn't silence the hint (plan core/st-74, D3).
        if (underWay is { } hit && VeilstoneGym.MovesItsBag(hit, tyres))
        {
            return Text(MessageId.NotNow);
        }

        if (!_ways.TryReadFloor(view, VeilstoneGym.Stands, out var floor))
        {
            return Text(MessageId.MemoryUnreadable);
        }

        var bags = objects.Where(VeilstoneGym.IsBag).ToList();
        var found = VeilstoneWay.FirstHit(floor, bags.Select(each => each.Tile).ToList(), tyres, view.Player);
        if (found.Open)
        {
            return Text(MessageId.FemaleLeaderInReach);
        }

        if (found.Hit is not { } next)
        {
            return Text(MessageId.NotNow);
        }

        VeilstoneGym.Number(objects, _numbers);
        var name = VeilstoneGym.Named(bags.First(each => each.Tile == next.Bag), _numbers, _language);
        return Messages.Text(MessageId.BagHint, _language, name, Text(Towards(next.Heading)));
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
