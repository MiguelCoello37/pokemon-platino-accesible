using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>How a way is said (ST-43): its stretches in order, only directions and steps.</summary>
internal static class WaySentence
{
    public static string Of(FoundWay way, string language)
    {
        if (way.Stretches is not { } stretches)
        {
            return NoWay(way.Missing, language);
        }

        if (stretches.Count == 0)
        {
            return Messages.Text(MessageId.WayHere, language);
        }

        var facing = way.Facing;
        var said = new List<string>();
        foreach (var stretch in stretches)
        {
            said.Add(stretch.Ride is { } ride
                ? Messages.Text(Riding(ride), language)
                : Messages.Text(Wording(stretch, facing), language, stretch.Steps));
            // Where a stretch leaves the player looking, for the obstacle after it.
            facing = stretch.Heading.Facing();
        }

        return said.Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));
    }

    private static string NoWay(IReadOnlyList<MessageId> missing, string language)
    {
        if (missing.Count == 0)
        {
            return Messages.Text(MessageId.NoWay, language);
        }

        var names = missing.Select(each => Messages.Text(each, language)).ToList();
        if (names.Count == 1)
        {
            return Messages.Text(MessageId.NoWayNeeds, language, names[0]);
        }

        var allButLast = names.Take(names.Count - 1).Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));
        return Messages.Text(MessageId.NoWayNeedsAll, language, Messages.Text(MessageId.And, language, allButLast, names[names.Count - 1]));
    }

    /// <summary>What a walk says as a lift starts to carry the character: the way's own words, as a sentence.</summary>
    public static string Announcing(Ride ride, string language)
    {
        var words = Messages.Text(Riding(ride), language);
        return char.ToUpperInvariant(words[0]) + words.Substring(1);
    }

    private static MessageId Riding(Ride ride) => ride switch
    {
        Ride.LiftUp => MessageId.LiftGoesUp,
        Ride.LiftDown => MessageId.LiftGoesDown,
        Ride.PlatformLeft => MessageId.PlatformLeft,
        Ride.PlatformRight => MessageId.PlatformRight,
        Ride.PlatformUp => MessageId.PlatformUp,
        _ => MessageId.PlatformDown,
    };

    private static MessageId Wording(Stretch stretch, int facing) => stretch.Kind switch
    {
        MoveKind.Cut => Cutting(stretch.Heading, facing),
        MoveKind.Break => Breaking(stretch.Heading, facing),
        MoveKind.Jump => Jumping(stretch.Heading),
        MoveKind.Ashore => GoingAshore(stretch.Heading),
        MoveKind.Surf => StartingToSurf(stretch.Heading),
        MoveKind.Slide => stretch.Steps == 1 ? Sliding(stretch.Heading) : SlidingTimes(stretch.Heading),
        _ => Stepping(stretch.Heading),
    };

    // Where the obstacle is, is said only when the player has to turn to it (plan core/st-45, D2).
    private static MessageId Cutting(Heading heading, int facing) => facing == heading.Facing() ? MessageId.CutTree : heading switch
    {
        Heading.Left => MessageId.CutTreeLeft,
        Heading.Right => MessageId.CutTreeRight,
        Heading.Up => MessageId.CutTreeAbove,
        _ => MessageId.CutTreeBelow,
    };

    private static MessageId Breaking(Heading heading, int facing) => facing == heading.Facing() ? MessageId.BreakRock : heading switch
    {
        Heading.Left => MessageId.BreakRockLeft,
        Heading.Right => MessageId.BreakRockRight,
        Heading.Up => MessageId.BreakRockAbove,
        _ => MessageId.BreakRockBelow,
    };

    private static MessageId Jumping(Heading heading) => heading switch
    {
        Heading.Left => MessageId.JumpLeft,
        Heading.Right => MessageId.JumpRight,
        Heading.Up => MessageId.JumpUp,
        _ => MessageId.JumpDown,
    };

    private static MessageId GoingAshore(Heading heading) => heading switch
    {
        Heading.Left => MessageId.AshoreLeft,
        Heading.Right => MessageId.AshoreRight,
        Heading.Up => MessageId.AshoreUp,
        _ => MessageId.AshoreDown,
    };

    private static MessageId StartingToSurf(Heading heading) => heading switch
    {
        Heading.Left => MessageId.SurfLeft,
        Heading.Right => MessageId.SurfRight,
        Heading.Up => MessageId.SurfUp,
        _ => MessageId.SurfDown,
    };

    private static MessageId Sliding(Heading heading) => heading switch
    {
        Heading.Left => MessageId.SlideLeft,
        Heading.Right => MessageId.SlideRight,
        Heading.Up => MessageId.SlideUp,
        _ => MessageId.SlideDown,
    };

    private static MessageId SlidingTimes(Heading heading) => heading switch
    {
        Heading.Left => MessageId.SlideLeftTimes,
        Heading.Right => MessageId.SlideRightTimes,
        Heading.Up => MessageId.SlideUpTimes,
        _ => MessageId.SlideDownTimes,
    };

    private static MessageId Stepping(Heading heading) => heading switch
    {
        Heading.Left => MessageId.StepsLeft,
        Heading.Right => MessageId.StepsRight,
        Heading.Up => MessageId.StepsUp,
        _ => MessageId.StepsDown,
    };
}
