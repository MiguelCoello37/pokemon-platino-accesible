using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>How a way is said (ST-43): its stretches in order, only directions and steps.</summary>
internal static class WaySentence
{
    public static string Of(IReadOnlyList<Stretch>? way, string language)
    {
        if (way is null)
        {
            return Messages.Text(MessageId.NoWay, language);
        }

        return way.Count == 0
            ? Messages.Text(MessageId.WayHere, language)
            : way
                .Select(stretch => stretch.Ride is { } ride
                    ? Messages.Text(Riding(ride), language)
                    : Messages.Text(Wording(stretch.Kind, stretch.Heading), language, stretch.Steps))
                .Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));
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

    private static MessageId Wording(MoveKind kind, Heading heading) => kind switch
    {
        MoveKind.Jump => Jumping(heading),
        MoveKind.Ashore => GoingAshore(heading),
        MoveKind.Surf => StartingToSurf(heading),
        _ => Stepping(heading),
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

    private static MessageId Stepping(Heading heading) => heading switch
    {
        Heading.Left => MessageId.StepsLeft,
        Heading.Right => MessageId.StepsRight,
        Heading.Up => MessageId.StepsUp,
        _ => MessageId.StepsDown,
    };
}
