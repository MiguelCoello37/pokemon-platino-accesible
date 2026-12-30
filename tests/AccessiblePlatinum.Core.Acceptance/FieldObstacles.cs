using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The drawing's trees and rocks as the game answers an A on one (docs/implementation/breaking-obstacles.md), with shorter
/// waits: the move's script all along, the object freed before it ends, and B for No. From the water A does nothing.
/// </summary>
public sealed class FieldObstacles
{
    // Frames from the start of each phase.
    private const int ObjectFreed = 10;
    private const int ScriptEnds = 16;
    private const int FramesAfterNo = 2;
    private const int Surfing = 2;

    private enum Phase { None, Asking, Clearing, Refused }

    private readonly FakeMemory _memory;
    private readonly PlacesGame _places;
    private readonly DrawnMap _map;
    private readonly FakePad _pad;
    private readonly GameFrames _frames;
    private readonly FieldQuestion _question;
    private Phase _phase;
    private int _frame;
    private int _object;
    private char _drawn;
    private bool _aDown;

    public FieldObstacles(FakeMemory memory, PlacesGame places, DrawnMap map, FakePad pad, TextBoxGame textBox, FieldSystem field, GameFrames frames)
    {
        _memory = memory;
        _places = places;
        _map = map;
        _pad = pad;
        _frames = frames;
        _question = new FieldQuestion(memory, places, textBox, field);
    }

    /// <summary>The drawing's characters of the obstacles the game has removed, in order; kept once the map is left.</summary>
    public List<char> Removed { get; } = new();

    /// <summary>A game that doesn't answer A.</summary>
    public bool Deaf { get; set; }

    /// <summary>The script A runs; null for the obstacle's own, another as something else there would.</summary>
    public ushort? Script { get; set; }

    public bool IsAsking => _question.IsAsking;

    public bool IsSaying => _question.IsSaying;

    /// <summary>Whether the message has been dismissed and the move's animation runs.</summary>
    public bool IsClearing => _phase == Phase.Clearing;

    public void PlayerAnswersNo() => _question.PlayerAnswersNo();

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
        _frame++;
        switch (_phase)
        {
            case Phase.None:
                if (pressed && still && !Deaf)
                {
                    AskAboutWhatIsFaced();
                }

                break;
            case Phase.Asking:
                var outcome = _question.Frame(pressed);
                if (outcome != FieldQuestion.Outcome.Going)
                {
                    _phase = outcome == FieldQuestion.Outcome.Refused ? Phase.Refused : Phase.Clearing;
                    _frame = 0;
                }

                break;
            case Phase.Clearing:
                if (_frame == ObjectFreed)
                {
                    _places.FreeObject(_object);
                    Removed.Add(_drawn);
                }
                else if (_frame == ScriptEnds)
                {
                    Free();
                }

                break;
            case Phase.Refused:
                if (_frame == FramesAfterNo)
                {
                    Free();
                }

                break;
        }
    }

    private void AskAboutWhatIsFaced()
    {
        if (!_places.InOverworld || _places.Busy || _places.AvatarState == Surfing)
        {
            return;
        }

        var (x, z) = _places.PlayerObject;
        var (facedX, facedZ) = _places.PlayerFacing switch
        {
            0 => (x, z - 1),
            1 => (x, z + 1),
            2 => (x - 1, z),
            _ => (x + 1, z),
        };
        if (_map.ObstacleAt(facedX, facedZ) is not { } obstacle || !_places.InUse(obstacle) || _map.At(facedX, facedZ) is not ('T' or 'R'))
        {
            return;
        }

        _drawn = _map.At(facedX, facedZ)!.Value;
        var tree = _drawn == 'T';
        var move = tree ? "Corte" : "Golpe Roca";
        _object = obstacle;
        _phase = Phase.Asking;
        _frame = 0;
        _question.Ask(Script ?? (tree ? (ushort)10000 : (ushort)10001), $"¿Quieres usar {move}?", $"Bibarel va a usar {move}.");
    }

    private void Free()
    {
        _phase = Phase.None;
        _places.Busy = false;
    }
}
