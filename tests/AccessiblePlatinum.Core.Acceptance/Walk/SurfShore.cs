namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The shore as the game answers an A on it (docs/implementation/starting-to-surf.md), with shorter waits: the question's
/// script, the surf's own task and the script again, and then the character one tile into the water.
/// </summary>
public sealed class SurfShore
{
    // Plain numbers on purpose, as for the start menu: a wrong one in the core doesn't hide.
    private const ushort SurfQuestion = 10004;
    private const uint StructureLength = 0x1000;
    private const int Surfing = 2;
    private const int WaterHeight = 8;

    // Frames from the start of each phase.
    private const int PictureStarts = 3;
    private const int PictureShows = 20;
    private const int ObjectOnTheWater = 2;
    private const int LocationOnTheWater = 1;
    private const int ScriptEnds = 8;
    private const int FramesAfterNo = 2;

    private enum Phase { None, Asking, Picture, Surfing, Refused }

    private readonly PlacesGame _places;
    private readonly DrawnMap _map;
    private readonly FakePad _pad;
    private readonly GameFrames _frames;
    private readonly FieldQuestion _question;
    private readonly uint _pictureTask;
    private Phase _phase;
    private int _frame;
    private bool _aDown;
    private (int X, int Z) _water;

    public SurfShore(FakeMemory memory, PlacesGame places, DrawnMap map, FakePad pad, TextBoxGame textBox, FieldSystem field, GameFrames frames)
    {
        _places = places;
        _map = map;
        _pad = pad;
        _frames = frames;
        _question = new FieldQuestion(memory, places, textBox, field);
        _pictureTask = memory.Allocate(StructureLength);
    }

    /// <summary>How many times the character has started surfing.</summary>
    public int Started { get; private set; }

    /// <summary>The map the connection drawn with "C" leads to; surfing onto it crosses.</summary>
    public int? BeyondTheConnection { get; set; }

    /// <summary>A game that doesn't answer A.</summary>
    public bool Deaf { get; set; }

    /// <summary>The script A runs; another than the question's, as something else at the shore would.</summary>
    public ushort Script { get; set; } = SurfQuestion;

    /// <summary>Whether the walk held B, to run, once the question was there.</summary>
    public bool RanAtTheQuestion { get; private set; }

    /// <summary>Whether A was held on the first frame the character was the player's again.</summary>
    public bool AHeldWhenFree { get; private set; }

    /// <summary>Whether the question's Yes/No is open.</summary>
    public bool IsAsking => _question.IsAsking;

    /// <summary>Whether the message that waits for A is on screen.</summary>
    public bool IsSaying => _question.IsSaying;

    /// <summary>Whether the surf's own task runs.</summary>
    public bool IsSurfingStarting => _phase is Phase.Picture or Phase.Surfing;

    /// <summary>The player answers No with their own B.</summary>
    public void PlayerAnswersNo() => _question.PlayerAnswersNo();

    /// <summary>The player moves the Yes/No's cursor to No.</summary>
    public void PlayerPointsAtNo() => _question.PlayerPointsAtNo();

    /// <summary>One frame of the game, before the tool looks at it. `still` is false while the character takes a step.</summary>
    public void Frame(bool still)
    {
        var a = _pad.AHeld;
        var pressed = a && !_aDown;
        if (a || _aDown)
        {
            var went = pressed ? Pad.A : (ushort)0;
            _frames.SetButtons(went, a ? Pad.A : (ushort)0, went);
        }

        _aDown = a;

        if (IsAsking && _pad.BHeld)
        {
            RanAtTheQuestion = true;
        }

        _frame++;
        switch (_phase)
        {
            case Phase.None:
                if (pressed && still && !Deaf && FacesWater())
                {
                    Ask();
                }

                break;
            case Phase.Asking:
                var outcome = _question.Frame(pressed);
                if (outcome != FieldQuestion.Outcome.Going)
                {
                    _phase = outcome == FieldQuestion.Outcome.Refused ? Phase.Refused : Phase.Picture;
                    _frame = 0;
                }

                break;
            case Phase.Picture:
                PictureFrame();
                break;
            case Phase.Surfing:
                SurfingFrame();
                break;
            case Phase.Refused:
                if (_frame == FramesAfterNo)
                {
                    Free();
                }

                break;
        }
    }

    private bool FacesWater()
    {
        if (!_places.InOverworld || _places.Busy || _places.AvatarState == Surfing)
        {
            return false;
        }

        var (x, z) = _places.PlayerObject;
        _water = _places.PlayerFacing switch
        {
            0 => (x, z - 1),
            1 => (x, z + 1),
            2 => (x - 1, z),
            _ => (x + 1, z),
        };
        return _map.IsWater(_water.X, _water.Z);
    }

    private void Ask()
    {
        _phase = Phase.Asking;
        _frame = 0;
        _question.Ask(Script, "¿Quieres hacer Surf?", "Ash ha usado Surf.");
    }

    private void PictureFrame()
    {
        if (_frame == PictureStarts)
        {
            _question.WriteTask(_pictureTask, _question.Window);
            _places.RunTask(_pictureTask);
        }
        else if (_frame == PictureShows)
        {
            _places.AvatarState = Surfing;
            _frame = 0;
            _phase = Phase.Surfing;
        }
    }

    private void SurfingFrame()
    {
        if (_frame == ObjectOnTheWater)
        {
            _places.PlayerHeight = WaterHeight;
            _places.PlayerObject = _water;
        }
        else if (_frame == ObjectOnTheWater + LocationOnTheWater)
        {
            if (BeyondTheConnection is { } map && _map.At(_water.X, _water.Z) == 'C')
            {
                _places.CrossTo(map, _water.X, _water.Z);
            }
            else
            {
                _places.MoveLocation(_water.X, _water.Z);
            }

            _question.Run();
        }
        else if (_frame == ScriptEnds)
        {
            Started++;
            Free();
        }
    }

    private void Free()
    {
        _phase = Phase.None;
        AHeldWhenFree = _pad.AHeld;
        _places.Busy = false;
    }
}
