namespace AccessiblePlatinum.Core;

/// <summary>Something the core wants the player to hear.</summary>
public sealed class SpeechEvent
{
    public SpeechEvent(MessageId message)
    {
        Message = message;
    }

    public MessageId Message { get; }
}
