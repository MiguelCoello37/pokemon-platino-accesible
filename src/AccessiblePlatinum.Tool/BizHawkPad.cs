using AccessiblePlatinum.Core;
using BizHawk.Client.Common;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Holds the DS's D-pad, B and A through BizHawk's own input while the project walks the player, and tells whether the
/// player holds a direction of their own, whatever it is bound to (plan tool/st-63, D1;
/// docs/implementation/bizhawk-input.md).
/// </summary>
internal sealed class BizHawkPad : IPad
{
    // The DS controller's buttons, in BizHawk's DS core.
    private const string RunButton = "B";
    private const string AButton = "A";
    private const string Up = "Up";
    private const string Down = "Down";
    private const string Left = "Left";
    private const string Right = "Right";

    private bool _holding;
    private bool _holdingA;
    private Heading? _direction;
    private bool _running;
    private bool _overridden;

    public bool PlayerHoldsDirection { get; private set; }

    public void Hold(Heading? direction, bool run = false)
    {
        _holding = true;
        _holdingA = false;
        _direction = direction;
        _running = run;
    }

    public void HoldA()
    {
        _holding = true;
        _holdingA = true;
        _direction = null;
        _running = false;
    }

    public void Release()
    {
        _holding = false;
        _holdingA = false;
        _running = false;
    }

    /// <summary>
    /// Called before each frame: notes the player's own directions, which BizHawk's input holds alone because the
    /// last frame's overrides were taken out, and then sets what the project holds for this frame.
    /// </summary>
    public void BeforeFrame(InputManager input)
    {
        var controller = input.ActiveController;
        PlayerHoldsDirection = controller.IsPressed(Up) || controller.IsPressed(Down) || controller.IsPressed(Left) || controller.IsPressed(Right);
        if (!_holding)
        {
            return;
        }

        var overrides = input.ButtonOverrideAdapter;
        overrides.SetButton(Up, _direction == Heading.Up);
        overrides.SetButton(Down, _direction == Heading.Down);
        overrides.SetButton(Left, _direction == Heading.Left);
        overrides.SetButton(Right, _direction == Heading.Right);
        // Not wanted, B isn't overridden: it is the player's, who changes the bike's gear and says No to the question of Surf with it.
        if (_running)
        {
            overrides.SetButton(RunButton, true);
        }

        // With A not wanted it isn't overridden, so the player's own goes on reaching the game.
        if (_holdingA)
        {
            overrides.SetButton(AButton, true);
        }

        controller.Overrides(overrides);
        _overridden = true;
    }

    /// <summary>Called after each frame: takes its overrides out, so the next one's input is the player's alone. The touch's stay.</summary>
    public void AfterFrame(InputManager input)
    {
        if (!_overridden)
        {
            return;
        }

        var overrides = input.ButtonOverrideAdapter;
        overrides.UnSet(Up);
        overrides.UnSet(Down);
        overrides.UnSet(Left);
        overrides.UnSet(Right);
        overrides.UnSet(RunButton);
        overrides.UnSet(AButton);
        _overridden = false;
    }
}
