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
                .Select(stretch => Messages.Text(stretch.Jump ? Jumping(stretch.Heading) : Wording(stretch.Heading), language, stretch.Steps))
                .Aggregate((first, second) => Messages.Text(MessageId.Joined, language, first, second));
    }

    private static MessageId Jumping(Heading heading) => heading switch
    {
        Heading.Left => MessageId.JumpLeft,
        Heading.Right => MessageId.JumpRight,
        Heading.Up => MessageId.JumpUp,
        _ => MessageId.JumpDown,
    };

    private static MessageId Wording(Heading heading) => heading switch
    {
        Heading.Left => MessageId.StepsLeft,
        Heading.Right => MessageId.StepsRight,
        Heading.Up => MessageId.StepsUp,
        _ => MessageId.StepsDown,
    };
}
