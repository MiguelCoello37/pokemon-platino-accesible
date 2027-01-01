using System;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>The screens, and what is said among them, in the order they are heard, which whoever builds it decides; it knows none by name.</summary>
internal sealed class ScreensInOrder
{
    private readonly IHeardAfterFrame[] _inOrder;

    public ScreensInOrder(params IHeardAfterFrame[] inOrder) => _inOrder = inOrder;

    /// <summary>Each says what started in the frame, whatever the ones before return. False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var spoken = true;
        foreach (var each in _inOrder)
        {
            spoken &= each.AfterFrame();
        }

        return spoken;
    }

    /// <summary>
    /// The answer of the first screen that has the key, is on screen and has something for it at that moment;
    /// null when there is none, and the key is for what isn't a screen.
    /// </summary>
    public bool? Ask<T>(Func<T, bool?> key)
        where T : class, IScreenSpeech
    {
        foreach (var screen in _inOrder.OfType<T>())
        {
            if (screen.OnScreen && key(screen) is { } answer)
            {
                return answer;
            }
        }

        return null;
    }
}
