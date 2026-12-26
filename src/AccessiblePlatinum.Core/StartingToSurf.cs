using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What the walk does with a frame of the game's that may be starting to surf.</summary>
internal enum SurfFrame
{
    PressA,
    HoldNothing,

    /// <summary>The walk ends, silent: the task isn't its own, or the player answered No.</summary>
    Over,
}

/// <summary>
/// A walk's A at the shore and what the game does with it until the character surfs (plan core/st-84, section 2; frames
/// traced, docs/implementation/starting-to-surf.md): the script of the question, its Yes/No, the message that waits, the
/// surf's own task and the script again.
/// </summary>
internal sealed class StartingToSurf
{
    // The question of Surf and no other script (D2).
    private const int Question = 10004;

    // A is held and let go in turns, so that each one is a new press for the game.
    private const int HeldFrames = 4;
    private const int PressCycle = 2 * HeldFrames;

    private const int YesAnswer = 0;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private int _frame;

    public StartingToSurf(IMemory memory, AddressTable addresses)
    {
        _memory = memory;
        _addresses = addresses;
    }

    /// <summary>Whether the game has run the question's script.</summary>
    public bool Started { get; private set; }

    /// <summary>A frame at the shore, facing the water, with the character free: whether A is held in it.</summary>
    public SurfFrame AtShore() => Press();

    /// <summary>A frame with the overworld busy.</summary>
    public SurfFrame OnBusy()
    {
        var script = RunningScript.Read(_memory, _addresses);
        if (script == Question)
        {
            if (!Started)
            {
                Started = true;
                _frame = 0;
            }

            return AnswerTheQuestion();
        }

        _frame = 0;
        // A task that isn't a script after the question's is the surf itself.
        return Started && script is null ? SurfFrame.HoldNothing : SurfFrame.Over;
    }

    // A goes only where the game asks for it (D4): an A too many would reach whatever it shows next.
    private SurfFrame AnswerTheQuestion()
    {
        if (OverworldYesNo.Find(_memory, _addresses) is { } yesNo)
        {
            if (yesNo.Selected != YesAnswer)
            {
                return SurfFrame.Over;
            }

            return Press();
        }

        var waits = Enumerable.Range(0, TextPrinters.SlotCount).Any(slot => TextPrinters.Read(_memory, _addresses, slot) is { Waiting: true });
        if (waits)
        {
            return Press();
        }

        _frame = 0;
        return SurfFrame.HoldNothing;
    }

    private SurfFrame Press() => _frame++ % PressCycle < HeldFrames ? SurfFrame.PressA : SurfFrame.HoldNothing;
}
