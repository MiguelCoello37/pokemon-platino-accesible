using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// A walk's A facing what a move of the team's gets it past, and what the game does with it until the move has worked
/// (plan core/st-84, section 2): the move's script, its Yes/No and the message that waits.
/// </summary>
internal abstract class UsingAMove : Takeover
{
    // A is held and let go in turns, so that each one is a new press for the game.
    private const int HeldFrames = 4;
    private const int PressCycle = 2 * HeldFrames;

    private const int YesAnswer = 0;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private (MoveKind Kind, Tile Target, int Script)? _expected;
    private bool _started;
    private int _frame;

    protected UsingAMove(IMemory memory, AddressTable addresses)
    {
        _memory = memory;
        _addresses = addresses;
    }

    /// <summary>Whether a task that isn't a script may follow the script's, as the move's own.</summary>
    protected virtual bool OwnTaskFollows => false;

    /// <summary>The script the game runs on an A for this kind of push; null when the move isn't this one.</summary>
    protected abstract int? ScriptFor(MoveKind kind);

    /// <summary>
    /// Whether the move was used on the tile A faced, asked once the character is the player's again; null when it can't be
    /// read.
    /// </summary>
    protected abstract bool? Worked(OverworldView view, Tile target, int script);

    public override WalkFrame? OnPush(WalkPush push)
    {
        (MoveKind, Tile, int)? expected = ScriptFor(push.Kind) is { } script ? (push.Kind, push.Target, script) : null;

        // The same one is kept while the push still asks for it: anew, the turns of A would start again in each frame.
        if (expected != _expected)
        {
            _expected = expected;
            _started = false;
            _frame = 0;
        }

        // Pushed towards the water or an obstacle the character only turns to it; facing it, A asks for the move.
        return _expected is not null && push.FacesTheTarget ? Press() : null;
    }

    public override WalkFrame? OnTaken(OverworldView? view)
    {
        if (_expected is not { } expected || view is null)
        {
            return null;
        }

        var running = RunningScript.Read(_memory, _addresses);
        if (running == expected.Script)
        {
            if (!_started)
            {
                _started = true;
                _frame = 0;
            }

            return AnswerTheQuestion();
        }

        _frame = 0;
        return _started && OwnTaskFollows && running is null ? WalkAction.HoldNothing : WalkAction.End;
    }

    public override WalkFrame? OnGivenBack(OverworldView view)
    {
        if (_expected is not { } expected)
        {
            return null;
        }

        _expected = null;
        return Worked(view, expected.Target, expected.Script) switch
        {
            null => WalkAction.Unreadable,
            // The player answered No, and isn't asked again.
            false => WalkAction.End,
            // What the move got the character past opens another way.
            true => WalkAction.LookAgain,
        };
    }

    // A goes only where the game asks for it (plan core/st-84, D4): an A too many would reach whatever it shows next.
    private WalkFrame AnswerTheQuestion()
    {
        if (OverworldYesNo.Find(_memory, _addresses) is { } yesNo)
        {
            return yesNo.Selected == YesAnswer ? Press() : WalkAction.End;
        }

        var waits = Enumerable.Range(0, TextPrinters.SlotCount).Any(slot => TextPrinters.Read(_memory, _addresses, slot) is { Waiting: true });
        if (waits)
        {
            return Press();
        }

        _frame = 0;
        return WalkAction.HoldNothing;
    }

    private WalkFrame Press() => _frame++ % PressCycle < HeldFrames ? WalkAction.PressA : WalkAction.HoldNothing;
}
