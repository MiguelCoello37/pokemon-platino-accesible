namespace AccessiblePlatinum.Core;

/// <summary>
/// Stops the speech when what was there the last time no longer is. What "there" means is each screen's own rule:
/// shown, for most; for those that only stop what they said themselves, something of theirs said.
/// </summary>
internal sealed class StopWhenGone
{
    private readonly ISpeech _speech;

    public StopWhenGone(ISpeech speech) => _speech = speech;

    /// <summary>Whether it was there the last time.</summary>
    public bool WasThere { get; private set; }

    public void See(bool there)
    {
        if (WasThere && !there)
        {
            _speech.Silence();
        }

        WasThere = there;
    }
}
