using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The game runs before the tool starts, and the tool sees nothing of it (plan core/st-32, D5).</summary>
public sealed class GameFramesTests
{
    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private TextBoxGame _textBox = null!;

    [SetUp]
    public void BuildTheGame()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        _textBox = new TextBoxGame(_tool.Memory, _frames);
    }

    [Test]
    public void AFrameBeforeTheToolStartsDoesntThrow() => Assert.That((System.Action)_frames.Frame, Throws.Nothing);

    [Test]
    public void TheToolStartedAfterwardsHearsTheFrameThatFollows()
    {
        _frames.Frame();
        _tool.Start();
        _tool.Speech.EndSpeech();

        _textBox.StartPage(TextBoxGame.Page("Hoy hace sol"), written: 1);

        Assert.That(_tool.Speech.Said.Select(said => said.Text), Does.Contain("Hoy hace sol"));
    }
}
