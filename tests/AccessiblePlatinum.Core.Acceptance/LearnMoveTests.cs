using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the page to choose a move to forget may hold that the scenarios don't show.</summary>
public sealed class LearnMoveTests
{
    private const string Warning = "Eso no se olvida.";

    private ToolSession _tool = null!;
    private GameFrames _frames = null!;
    private LearnMoveGame _page = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _frames = new GameFrames(_tool.Memory, _tool);
        _page = new LearnMoveGame(_tool.Memory, _tool.Rom, _frames);
        _page.SetMove(0, new FakeSheetMove("Soplido", "viento", "especial", 40, 100, 35, 35, "Sopla muy fuerte."));
        _page.SetMove(LearnMoveGame.NewEntry, new FakeSheetMove("Chispa", "trueno", "físico", 55, 95, 25, 25, "Suelta chispas."));
        _tool.Start();
    }

    [Test]
    public void TheWarningIsSaidOnTheContestMovesPageToo()
    {
        _page.Appear(evolved: true, wantsToLearn: true, cursor: 0);
        _page.ChangePage(Pad.Right, LearnMoveGame.ContestMovesPage);

        _page.Warn(Warning);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo((Warning, true)));
    }

    [Test]
    public void RightUnderTheWarningSaysNothing()
    {
        _page.Appear(evolved: true, wantsToLearn: true, cursor: 0);
        _page.Warn(Warning);
        var said = _tool.Speech.Said.Count;

        _frames.Press(Pad.Right);
        _frames.Press(Pad.Left);

        Assert.That(_tool.Speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void JOnTheContestMovesPageSaysThePp()
    {
        _page.Appear(evolved: true, wantsToLearn: true, cursor: 0);
        _page.ChangePage(Pad.Right, LearnMoveGame.ContestMovesPage);

        _tool.Press(Shortcut.PreviousPlace, held: false);

        Assert.That(_tool.Speech.Said.Last(), Is.EqualTo(("35 de 35 PP", true)));
    }

    [Test]
    public void ADataWordThatCantBeReadIsSaidAsUnreadableMemoryOnce()
    {
        // The cartridge has no words for the move to learn.
        _page.SetMove(LearnMoveGame.NewEntry, null);

        _page.Appear(evolved: true, wantsToLearn: true, cursor: LearnMoveGame.NewEntry);
        _frames.Frame();

        Assert.That(_tool.Speech.Said.Skip(_tool.MessagesAtStart), Is.EqualTo(new[] { (Messages.Text(MessageId.MemoryUnreadable, "es"), true) }));
    }

    // gSystem.vblankCallback, the function that draws the running screen.
    private const uint DrawingAddress = 0x021BF87C;

    [TestCase(0x0207C5C1u)]
    [TestCase(0u)]
    public void ThePageIsntHeardWhenItsFunctionIsntTheOneDrawing(uint drawing)
    {
        _page.Appear(evolved: true, wantsToLearn: true, cursor: 0);
        _tool.Memory.WriteUInt32(DrawingAddress, drawing);
        _frames.Frame();
        var said = _tool.Speech.Said.Count;

        _tool.Press(Shortcut.SelectedPlace, held: false);

        Assert.That(_tool.Speech.Said.Skip(said).Any(each => each.Text.Contains("Soplido")), Is.False);
    }

    [Test]
    public void ThePageIsntHeardWhenTheDrawingFunctionCantBeRead()
    {
        _page.Appear(evolved: true, wantsToLearn: true, cursor: 0);
        _tool.Memory.Forget(DrawingAddress);
        _frames.Frame();
        var said = _tool.Speech.Said.Count;

        _tool.Press(Shortcut.SelectedPlace, held: false);

        Assert.That(_tool.Speech.Said.Skip(said).Any(each => each.Text.Contains("Soplido")), Is.False);
    }
}
