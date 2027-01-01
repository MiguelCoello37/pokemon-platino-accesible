using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A field move's script as the game plays it on an A (docs/implementation/starting-to-surf.md, breaking-obstacles.md),
/// with shorter waits: the question, its Yes/No, and the message that waits for A. The overworld's task, `ScriptManager`
/// and `Menu` are written apart from the places' own.
/// </summary>
public sealed class FieldQuestion
{
    // Plain numbers on purpose, as for the start menu: a wrong one in the core doesn't hide.
    private const uint ScriptManagerMagic = 0x3643F;
    private const uint StructureLength = 0x1000;
    private const uint TaskLength = 0x1C;
    private const uint ScriptManagerLength = 0x40;

    // Frames from the start of each phase.
    private const int QuestionWritten = 5;
    private const int YesNoOpens = 10;
    private const int MessageStarts = 3;
    private const int MessageWaits = 8;

    /// <summary>What a frame of the script has come to.</summary>
    public enum Outcome { Going, Refused, Dismissed }

    private readonly FakeMemory _memory;
    private readonly PlacesGame _places;
    private readonly TextBoxGame _textBox;
    private readonly FieldSystem _field;
    private readonly uint _scriptTask;
    private readonly uint _scriptManager;
    private readonly uint _menu;
    private readonly uint _window;
    private readonly uint _options;
    private readonly uint _bgConfig;
    private string _message = string.Empty;
    private bool _answered;
    private bool _playerB;
    private int _frame;

    public FieldQuestion(FakeMemory memory, PlacesGame places, TextBoxGame textBox, FieldSystem field)
    {
        _memory = memory;
        _places = places;
        _textBox = textBox;
        _field = field;
        _scriptTask = memory.Allocate(StructureLength);
        _scriptManager = memory.Allocate(StructureLength);
        _menu = memory.Allocate(StructureLength);
        _window = memory.Allocate(StructureLength);
        _options = memory.Allocate(StructureLength);
        _bgConfig = memory.Allocate(StructureLength);
    }

    /// <summary>Whether the question's Yes/No is open.</summary>
    public bool IsAsking { get; private set; }

    /// <summary>Whether the message that waits for A is on screen.</summary>
    public bool IsSaying { get; private set; }

    /// <summary>The structure of the script's window, which a task of the move's own may take as its data.</summary>
    public uint Window => _window;

    /// <summary>The player answers No with their own B.</summary>
    public void PlayerAnswersNo() => _playerB = true;

    /// <summary>The player moves the Yes/No's cursor to No.</summary>
    public void PlayerPointsAtNo() => WriteMenu(selected: 1);

    /// <summary>The script starts: its task runs and its question is being written.</summary>
    public void Ask(ushort script, string question, string message)
    {
        _message = message;
        _answered = false;
        _frame = 0;
        IsAsking = false;
        IsSaying = false;
        WriteTask(_scriptTask, _scriptManager);
        _memory.Fill(_scriptManager, ScriptManagerLength);
        _memory.WriteUInt32(_scriptManager, ScriptManagerMagic);
        _memory.WriteUInt16(_scriptManager + 0x0A, script);
        _memory.WriteUInt32(_scriptManager + 0x24, _menu);
        WriteWindow(open: false);
        WriteMenu(selected: 0);
        _memory.WriteUInt32(_field.Address + 0x08, _bgConfig);
        Run();
        _textBox.OpenNewTextBox(TextBoxGame.Page(question), written: 1);
    }

    /// <summary>The script's task runs again, after another of the move's own.</summary>
    public void Run() => _places.RunTask(_scriptTask);

    /// <summary>One frame of the script, `pressed` when A went down in it.</summary>
    public Outcome Frame(bool pressed)
    {
        _frame++;
        return _answered ? AfterYes(pressed) : Asking(pressed);
    }

    // FieldTask: its data (a pointer) at 0x0C and the FieldSystem it runs in (a pointer) at 0x18.
    public void WriteTask(uint task, uint data)
    {
        _memory.Fill(task, TaskLength);
        _memory.WriteUInt32(task + 0x0C, data);
        _memory.WriteUInt32(task + 0x18, _field.Address);
    }

    private Outcome Asking(bool pressed)
    {
        if (_frame == QuestionWritten)
        {
            _textBox.FinishWriting();
        }
        else if (_frame == YesNoOpens)
        {
            _textBox.KeepPageOnScreenUnderAMenu();
            IsAsking = true;
            WriteMenu(selected: 0);
            WriteWindow(open: true);
        }
        else if (IsAsking && (pressed || _playerB))
        {
            var no = _playerB || (_memory.TryReadByte(_menu + 0x15, out var selected) && selected == 1);
            IsAsking = false;
            _playerB = false;
            WriteWindow(open: false);
            if (no)
            {
                _textBox.CloseTextBox();
                return Outcome.Refused;
            }

            _answered = true;
            _frame = 0;
        }

        return Outcome.Going;
    }

    private Outcome AfterYes(bool pressed)
    {
        if (_frame == MessageStarts)
        {
            _textBox.OpenNewTextBox(TextBoxGame.Page(_message), written: 1);
        }
        else if (_frame == MessageWaits)
        {
            _textBox.WaitForA();
            IsSaying = true;
        }
        else if (IsSaying && pressed)
        {
            IsSaying = false;
            _textBox.CloseTextBox();
            return Outcome.Dismissed;
        }

        return Outcome.Going;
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
