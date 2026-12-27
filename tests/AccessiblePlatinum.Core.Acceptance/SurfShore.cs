using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The shore as the game answers an A on it (docs/implementation/starting-to-surf.md), with shorter waits: the script
/// of the question at once, its Yes/No, the message that waits, the surf's own task and the script again, and then the
/// character one tile into the water. The overworld's task, `ScriptManager` and `Menu` are written apart from the
/// places' own.
/// </summary>
public sealed class SurfShore
{
    // Plain numbers on purpose, as for the start menu: a wrong one in the core doesn't hide.
    private const uint ScriptManagerMagic = 0x3643F;
    private const ushort SurfQuestion = 10004;
    private const uint StructureLength = 0x1000;
    private const uint TaskLength = 0x1C;
    private const uint ScriptManagerLength = 0x40;
    private const int Surfing = 2;
    private const int WaterHeight = 8;

    // Frames from the start of each phase.
    private const int QuestionWritten = 5;
    private const int YesNoOpens = 10;
    private const int MessageStarts = 3;
    private const int MessageWaits = 8;
    private const int PictureStarts = 3;
    private const int PictureShows = 20;
    private const int ObjectOnTheWater = 2;
    private const int LocationOnTheWater = 1;
    private const int ScriptEnds = 8;
    private const int FramesAfterNo = 2;

    private enum Phase { None, Asking, Answered, Picture, Surfing, Refused }

    private readonly FakeMemory _memory;
    private readonly PlacesGame _places;
    private readonly DrawnMap _map;
    private readonly FakePad _pad;
    private readonly TextBoxGame _textBox;
    private readonly FieldSystem _field;
    private readonly GameFrames _frames;
    private readonly uint _scriptTask;
    private readonly uint _scriptManager;
    private readonly uint _pictureTask;
    private readonly uint _menu;
    private readonly uint _window;
    private readonly uint _options;
    private readonly uint _bgConfig;
    private Phase _phase;
    private int _frame;
    private bool _yesNoOpen;
    private bool _messageWaits;
    private bool _aDown;
    private bool _playerB;
    private (int X, int Z) _water;

    public SurfShore(FakeMemory memory, PlacesGame places, DrawnMap map, FakePad pad, TextBoxGame textBox, FieldSystem field, GameFrames frames)
    {
        _memory = memory;
        _places = places;
        _map = map;
        _pad = pad;
        _textBox = textBox;
        _field = field;
        _frames = frames;
        _scriptTask = memory.Allocate(StructureLength);
        _scriptManager = memory.Allocate(StructureLength);
        _pictureTask = memory.Allocate(StructureLength);
        _menu = memory.Allocate(StructureLength);
        _window = memory.Allocate(StructureLength);
        _options = memory.Allocate(StructureLength);
        _bgConfig = memory.Allocate(StructureLength);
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
    public bool IsAsking => _yesNoOpen;

    /// <summary>Whether the message that waits for A is on screen.</summary>
    public bool IsSaying => _messageWaits;

    /// <summary>Whether the surf's own task runs.</summary>
    public bool IsSurfingStarting => _phase is Phase.Picture or Phase.Surfing;

    /// <summary>The player answers No with their own B.</summary>
    public void PlayerAnswersNo() => _playerB = true;

    /// <summary>The player moves the Yes/No's cursor to No.</summary>
    public void PlayerPointsAtNo() => WriteMenu(selected: 1);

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

        if (_yesNoOpen && _pad.BHeld)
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
                AskingFrame(pressed);
                break;
            case Phase.Answered:
                AnsweredFrame(pressed);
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
        _yesNoOpen = false;
        WriteScript();
        _textBox.OpenNewTextBox(TextBoxGame.Page("¿Quieres hacer Surf?"), written: 1);
    }

    private void AskingFrame(bool pressed)
    {
        if (_frame == QuestionWritten)
        {
            _textBox.FinishWriting();
        }
        else if (_frame == YesNoOpens)
        {
            _textBox.KeepPageOnScreenUnderAMenu();
            _yesNoOpen = true;
            WriteMenu(selected: 0);
            WriteWindow(open: true);
        }
        else if (_yesNoOpen && (pressed || _playerB))
        {
            var no = _playerB || _memory.TryReadByte(_menu + 0x15, out var selected) && selected == 1;
            _yesNoOpen = false;
            WriteWindow(open: false);
            _frame = 0;
            _phase = no ? Phase.Refused : Phase.Answered;
            _playerB = false;
            if (no)
            {
                _textBox.CloseTextBox();
            }
        }
    }

    private void AnsweredFrame(bool pressed)
    {
        if (_frame == MessageStarts)
        {
            _textBox.OpenNewTextBox(TextBoxGame.Page("Ash ha usado Surf."), written: 1);
        }
        else if (_frame == MessageWaits)
        {
            _textBox.WaitForA();
            _messageWaits = true;
        }
        else if (_messageWaits && pressed)
        {
            _messageWaits = false;
            _textBox.CloseTextBox();
            _frame = 0;
            _phase = Phase.Picture;
        }
    }

    private void PictureFrame()
    {
        if (_frame == PictureStarts)
        {
            WriteTask(_pictureTask, _window);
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

            _places.RunTask(_scriptTask);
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

    private void WriteScript()
    {
        WriteTask(_scriptTask, _scriptManager);
        _memory.Fill(_scriptManager, ScriptManagerLength);
        _memory.WriteUInt32(_scriptManager, ScriptManagerMagic);
        _memory.WriteUInt16(_scriptManager + 0x0A, Script);
        _memory.WriteUInt32(_scriptManager + 0x24, _menu);
        WriteWindow(open: false);
        WriteMenu(selected: 0);
        _memory.WriteUInt32(_field.Address + 0x08, _bgConfig);
        _places.RunTask(_scriptTask);
    }

    // FieldTask: its data (a pointer) at 0x0C and the FieldSystem it runs in (a pointer) at 0x18.
    private void WriteTask(uint task, uint data)
    {
        _memory.Fill(task, TaskLength);
        _memory.WriteUInt32(task + 0x0C, data);
        _memory.WriteUInt32(task + 0x18, _field.Address);
    }

    // Menu: the options at 0x00, the window at 0x04, how many at 0x0A, the cursor at 0x15.
    private void WriteMenu(int selected)
    {
        FakeOptions.Write(_memory, _options, new List<string> { "Sí", "No" });
        _memory.Fill(_menu, 0x18);
        _memory.WriteUInt32(_menu, _options);
        _memory.WriteUInt32(_menu + 0x04, _window);
        _memory.Write(_menu + 0x0A, 2);
        _memory.Write(_menu + 0x15, (byte)selected);
    }

    // Window: its BgConfig at 0x00, the FieldSystem's while open.
    private void WriteWindow(bool open)
    {
        _memory.Fill(_window, 0x10);
        _memory.WriteUInt32(_window, open ? _bgConfig : 0);
    }
}
