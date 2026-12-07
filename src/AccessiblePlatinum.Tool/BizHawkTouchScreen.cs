using AccessiblePlatinum.Core;
using BizHawk.Client.Common;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Touches the DS's bottom screen through BizHawk's own input, as if the player
/// had touched it: the tool writes nothing to the game (plan tool/st-10, D2). No
/// other button changes.
/// </summary>
internal sealed class BizHawkTouchScreen : ITouchScreen
{
    // The DS controller's touch, in BizHawk's DS core: the point's axes and the pen being down.
    private const string TouchX = "Touch X";
    private const string TouchY = "Touch Y";
    private const string PenDown = "Touch";

    // The game looks at its input every 2 frames; 4 give it two chances (plan tool/st-10, section 4).
    private const int TouchFrames = 4;

    private byte _x;
    private byte _y;
    private int _framesLeft;

    /// <summary>Keeps the point, to touch it in the next frames the game runs.</summary>
    public void Touch(byte x, byte y)
    {
        _x = x;
        _y = y;
        _framesLeft = TouchFrames;
    }

    /// <summary>
    /// Called before each frame: while the touch lasts, sets it in BizHawk's input
    /// for this frame. BizHawk clears its overrides just before, so what is set here
    /// reaches the frame (plan tool/st-10, section 1).
    /// </summary>
    public void BeforeFrame(InputManager input)
    {
        if (_framesLeft == 0)
        {
            return;
        }

        _framesLeft--;
        var overrides = input.ButtonOverrideAdapter;
        overrides.SetAxis(TouchX, _x);
        overrides.SetAxis(TouchY, _y);
        overrides.SetButton(PenDown, true);
        input.ActiveController.Overrides(overrides);
    }
}
