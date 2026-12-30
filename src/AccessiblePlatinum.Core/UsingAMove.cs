using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>What the walk does with a frame of the game's in which it may be using a move on the way.</summary>
internal enum MoveFrame
{
    PressA,
    HoldNothing,

    /// <summary>The walk ends, silent: the task isn't the move's, or the player answered No.</summary>
    Over,
}

/// <summary>
/// A walk's A facing what a move of the team's gets it past, and what the game does with it until the move has worked
/// (plan core/st-84, section 2): the move's script, its Yes/No and the message that waits.
/// </summary>
internal abstract class UsingAMove
{
    // A is held and let go in turns, so that each one is a new press for the game.
    private const int HeldFrames = 4;
    private const int PressCycle = 2 * HeldFrames;

    private const int YesAnswer = 0;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private int _frame;

    protected UsingAMove(IMemory memory, AddressTable addresses, int script, MoveKind kind, Tile target)
    {
        _memory = memory;
        _addresses = addresses;
        Script = script;
        Kind = kind;
        Target = target;
    }

    public MoveKind Kind { get; }

    protected int Script { get; }

    /// <summary>The tile A faces.</summary>
    public Tile Target { get; }

    /// <summary>Whether the game has run the move's script.</summary>
    public bool Started { get; private set; }

    /// <summary>Whether a task that isn't a script may follow the script's, as the move's own.</summary>
    protected virtual bool OwnTaskFollows => false;

    /// <summary>Whether the move was used, asked once the character is the player's again; null when it can't be read.</summary>
    public abstract bool? Worked(OverworldView view);

    /// <summary>A frame facing the target, with the character free: whether A is held in it.</summary>
    public MoveFrame BeforeIt() => Press();

    /// <summary>A frame with the overworld busy.</summary>
    public MoveFrame OnBusy()
    {
        var running = RunningScript.Read(_memory, _addresses);
        if (running == Script)
        {
            if (!Started)
            {
                Started = true;
                _frame = 0;
            }

            return AnswerTheQuestion();
        }

        _frame = 0;
        return Started && OwnTaskFollows && running is null ? MoveFrame.HoldNothing : MoveFrame.Over;
    }

    // A goes only where the game asks for it (plan core/st-84, D4): an A too many would reach whatever it shows next.
    private MoveFrame AnswerTheQuestion()
    {
        if (OverworldYesNo.Find(_memory, _addresses) is { } yesNo)
        {
            if (yesNo.Selected != YesAnswer)
            {
                return MoveFrame.Over;
            }

            return Press();
        }

        var waits = Enumerable.Range(0, TextPrinters.SlotCount).Any(slot => TextPrinters.Read(_memory, _addresses, slot) is { Waiting: true });
        if (waits)
        {
            return Press();
        }

        _frame = 0;
        return MoveFrame.HoldNothing;
    }

    private MoveFrame Press() => _frame++ % PressCycle < HeldFrames ? MoveFrame.PressA : MoveFrame.HoldNothing;
}
