using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the walk does while the game has the character that no scenario shows (plan core/st-101, section 5).</summary>
public sealed partial class WalkTests
{
    [Test]
    public void TheDPadStaysHeldTowardsTheShoreWhileGoingAshore()
    {
        Surf("D\n.\n~\n@");

        PressShiftG();
        _walking.WalkUntilBusy();
        while (_places.Busy)
        {
            Assert.That((_tool.Pad.Wanted, _tool.Pad.BHeld), Is.EqualTo(((Heading?)Heading.Up, true)));
            _walking.Frame();
        }
    }

    [Test]
    public void ObjectsThatCantBeReadWhileGoingAshoreEndTheWalkSayingSo()
    {
        Surf("D\n.\n~\n@");

        PressShiftG();
        _walking.WalkUntilBusy();
        _places.SetObjectsReadable(false);

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo(Unreadable));
    }

    [Test]
    public void NotKnowingWhetherTheCharacterSurfsEndsTheWalkSayingSo()
    {
        CanSurf(Water);

        PressShiftG();
        WalkUntil("the surf itself");
        _frames.BeforeTheToolLooks = _places.ForgetTheAvatarState;
        _walking.WaitUntil(() => !_places.Busy, "the game keeps the character");

        Assert.That(_tool.Pad.Holding, Is.False);
        Assert.That(Heard.Last(), Is.EqualTo(Unreadable));
    }

    [Test]
    public void ADirectionAsAnotherScriptAnswersStopsTheWalk()
    {
        CanSurf(Water);
        _shore.Script = 10005;
        _frames.BeforeTheToolLooks = () => _tool.Pad.PlayerDirection = _places.Busy ? Heading.Left : null;

        PressShiftG();
        _walking.WalkUntilBusy();

        Assert.That(Heard, Does.Contain("Parado"));
    }

    [Test]
    public void ADirectionOnceANoHasFreedTheCharacterSaysNothing()
    {
        CanSurf(Water);

        PressShiftG();
        WalkUntil("the question");
        _shore.PlayerAnswersNo();
        _frames.BeforeTheToolLooks = () => _tool.Pad.PlayerDirection = _places.Busy ? null : Heading.Left;
        _walking.WaitUntil(() => !_places.Busy, "the game keeps the character");

        AssertEndedInSilence();
    }

    [Test]
    public void ADoorThatTakesTheOverworldAwayAtOnceIsWalkedInto()
    {
        Show("D\n.\n@");
        _frames.BeforeTheToolLooks = () =>
        {
            if (_places.Busy)
            {
                RunningScreen.None(_tool.Memory);
            }
        };

        PressShiftG();
        _walking.WalkToTheEnd();

        Assert.That(_places.Map, Is.EqualTo(_inside));
        Assert.That(Heard.Last(), Is.EqualTo("Has llegado"));
    }

    [Test]
    public void MemoryThatCantBeReadWhileADoorOpensIsSaid()
    {
        Show("D\n.\n@");

        PressShiftG();
        _walking.WalkUntilBusy();
        _walking.Frames(3);
        _tool.Memory.Readable = false;
        _walking.Frame();

        Assert.That(Heard.Last(), Is.EqualTo(Unreadable));
    }

    [Test]
    public void ASecondWalkPressesATheFirstTime()
    {
        CanSurf(Water);
        _shore.Deaf = true;
        PressShiftG();
        _walking.WaitUntil(() => _tool.Pad.AHeld, "the walk never presses A");
        _walking.WaitUntil(() => !_tool.Pad.AHeld, "the walk never lets A go");

        PressShiftG();
        PressShiftG();
        _walking.Frame();

        Assert.That(_tool.Pad.AHeld, Is.True, "the turns of A start anew with the walk");
    }

    [Test]
    public void ASecondWalkFromTheSameTileRestsAsLongBeforeTurning()
    {
        Show("b\n@");

        var first = FramesBeforeTurning();
        _walking.WalkToTheEnd();
        _places.TurnPlayer(1);
        _walking.Frames(1);

        Assert.That(FramesBeforeTurning(), Is.EqualTo(first));
    }

    private int FramesBeforeTurning()
    {
        PressShiftG();
        var frames = 0;
        _walking.WaitUntil(() => ++frames > 0 && _tool.Pad.Wanted == Heading.Up, "the character never turns to the bookshelf");
        return frames;
    }
}
