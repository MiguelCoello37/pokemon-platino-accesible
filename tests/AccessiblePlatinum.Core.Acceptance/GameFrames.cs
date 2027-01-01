using System;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The game's frames and buttons, as far as the tool can tell from its memory: the
/// buttons held, pressed and repeated, and one call to the tool per frame. The
/// fakes of the text boxes, the lists and the touch write their own memory in it.
/// The addresses are plain numbers here on purpose, as for the header: a wrong one
/// in the core must not hide behind a shared constant.
/// </summary>
public sealed class GameFrames
{
    // gSystem is at 0x021BF87C in the Spanish Platinum: its held, pressed and repeated buttons
    // are at 0x44, 0x48 and 0x4C (plan core/st-07, section 1; plan core/st-09).
    private const uint HeldButtonsAddress = 0x021BF8C0;
    private const uint PressedButtonsAddress = 0x021BF8C4;
    private const uint RepeatedButtonsAddress = 0x021BF8C8;


    private readonly FakeMemory _memory;
    private readonly ToolSession _tool;
    private ushort _pressed;
    private ushort _held;
    private ushort _repeated;

    public GameFrames(FakeMemory memory, ToolSession tool)
    {
        _memory = memory;
        _tool = tool;

        // The running screen's data, until a fake's screen runs: none, as at the start of a new game.
        RunningScreen.None(_memory);
    }

    /// <summary>Raised in each frame before the tool looks at it, for a fake to write what it shows.</summary>
    public event Action? Writing;

    /// <summary>
    /// What a test does in each frame once the game has written it and before the tool looks at it: what happens in the very
    /// frame something else does.
    /// </summary>
    public Action? BeforeTheToolLooks { get; set; }

    /// <summary>Raised in the frame a button goes down, before the tool looks at it: the game reacts in that same frame.</summary>
    public event Action? ButtonGoesDown;

    public bool AnyButtonDown => (_pressed | _held | _repeated) != 0;

    /// <summary>The buttons of the next frame: those that went down in it, those held, and those the game repeats while held. No frame passes.</summary>
    public void SetButtons(ushort pressed, ushort held, ushort repeated)
    {
        _pressed = pressed;
        _held = held;
        _repeated = repeated;
    }

    /// <summary>A button goes down, in a frame of its own; a frame with every button up goes first, if one was down.</summary>
    public void Press(ushort button)
    {
        ReleaseButtons();
        SetButtons(button, button, button);
        ButtonGoesDown?.Invoke();
        Frame();
    }

    public void ReleaseButtons()
    {
        if (AnyButtonDown)
        {
            SetButtons(0, 0, 0);
            Frame();
        }
    }

    /// <summary>The memory changes and the tool sees no frame: a save state loaded with the game paused, or a key between two frames.</summary>
    public void ChangeWithNoFrame() => Writing?.Invoke();

    public void Frame()
    {
        _memory.WriteUInt32(HeldButtonsAddress, _held);
        _memory.WriteUInt32(PressedButtonsAddress, _pressed);
        _memory.WriteUInt32(RepeatedButtonsAddress, _repeated);
        Writing?.Invoke();
        BeforeTheToolLooks?.Invoke();
        _tool.Game?.AfterFrame();
    }
}
