using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>Whether the Pastoria Gym's Leader can already be reached and, when not, the button to step on next: null with no way.</summary>
internal readonly record struct NextButton(bool Open, GymButton? Button);

/// <summary>
/// The first button of a shortest way, counted in buttons, to the Pastoria Gym's Leader (ST-79): breadth first over the
/// level of the water and where the player stands. After the first one that is the button stepped on, whose colour is
/// the level, so there are no more states than buttons and the start.
/// </summary>
internal static class PastoriaWay
{
    private readonly record struct State(Spot At, WaterLevel Level, GymButton First);

    /// <returns>Null when something of the floor couldn't be read.</returns>
    public static NextButton? Next(PoolFloor pool, WaterLevel level)
    {
        var found = Search(pool, level);
        return pool.Unreadable ? null : found;
    }

    private static NextButton Search(PoolFloor pool, WaterLevel level)
    {
        var part = pool.PartFrom(pool.Player(level), level);
        if (part.LeaderInReach)
        {
            return new NextButton(true, null);
        }

        var seen = new HashSet<GymButton>();
        var pending = new Queue<State>();
        foreach (var step in part.Steps)
        {
            seen.Add(step.Button);
            pending.Enqueue(new State(step.At, step.Button.Colour, step.Button));
        }

        while (pending.Count > 0)
        {
            var state = pending.Dequeue();
            part = pool.PartFrom(state.At, state.Level);
            if (part.LeaderInReach)
            {
                return new NextButton(false, state.First);
            }

            foreach (var step in part.Steps)
            {
                if (seen.Add(step.Button))
                {
                    pending.Enqueue(new State(step.At, step.Button.Colour, state.First));
                }
            }
        }

        return new NextButton(false, null);
    }
}
