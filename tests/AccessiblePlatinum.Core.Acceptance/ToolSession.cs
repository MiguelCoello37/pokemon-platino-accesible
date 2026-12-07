namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The tool's run in a scenario: the session it started, shared by the steps.</summary>
public sealed class ToolSession
{
    public GameSession? Game { get; set; }

    public string WindowText { get; set; } = string.Empty;

    /// <summary>How many things the player had heard when the tool finished starting.</summary>
    public int MessagesAtStart { get; set; }
}
