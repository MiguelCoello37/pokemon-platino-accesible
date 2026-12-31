namespace AccessiblePlatinum.Core;

/// <summary>The screens in the order they are heard, which whoever builds it decides; it knows none by name.</summary>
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
}
