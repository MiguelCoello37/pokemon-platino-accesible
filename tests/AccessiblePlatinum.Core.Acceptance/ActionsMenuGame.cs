using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A battle's actions menu as the game opens, moves and closes it. Its words go in
/// the cartridge. Plain numbers, as in every fake (plan core/st-21, section 1).
/// </summary>
public sealed class ActionsMenuGame : IMenuGame
{
    // A menu later in the battle than the first one's: that one has only the top option.
    private const byte ActionsMenu = 3;
    private const int FramesBeforeTheSelection = 4;

    private static readonly Dictionary<string, int> Texts = new() { ["top"] = 924, ["bottom left"] = 925, ["bottom right"] = 926, ["bottom"] = 927 };
    private static readonly Dictionary<string, int> SafariTexts = new() { ["top"] = 931, ["bottom left"] = 932, ["bottom right"] = 933 };
    private const int GoBackText = 928;

    private readonly FakeRom _rom;
    private readonly BattleSubscreenGame _subscreen;
    private readonly BattleSystem _battle;
    private readonly GameFrames _frames;
    private readonly Dictionary<int, string> _words = new();
    private bool _goBackButton;
    private string _place = "top";

    public ActionsMenuGame(FakeRom rom, BattleSubscreenGame subscreen, BattleSystem battle, GameFrames frames)
    {
        _rom = rom;
        _subscreen = subscreen;
        _battle = battle;
        _frames = frames;
    }

    /// <summary>Whether the menu is on screen, as far as the scenario has gone.</summary>
    public bool IsOnScreen { get; private set; }

    /// <summary>The place the game shows selected; null when none.</summary>
    public string? Selected { get; private set; }

    public void SetWord(string place, string word) => _words[Texts[place]] = word;

    /// <summary>A menu with another word in `place`: the button to go back where Run was, or the Safari Zone's.</summary>
    public void ShowInstead(string place, string word)
    {
        if (place == "bottom")
        {
            _goBackButton = true;
            _words[GoBackText] = word;
        }
        else
        {
            _battle.SafariZoneWords = true;
            _words[SafariTexts[place]] = word;
        }
    }

    /// <summary>The menu opens with nothing selected, and some frames later the game shows `place` by itself.</summary>
    public void Appear(string? place, bool keepPage)
    {
        if (place is null)
        {
            AppearWithNothingSelected();
            return;
        }

        Open(showsByItself: true, keepPage);
        Select(place);
        _frames.Frame();
    }

    /// <summary>The menu comes back after another screen, with the option it had selected.</summary>
    public void GoBack() => Appear(_place, keepPage: false);

    /// <summary>The menu opens after a touch, or in the first battle since the game started: nothing is selected until a button.</summary>
    public void AppearWithNothingSelected() => Open(showsByItself: false, keepPage: false);

    /// <summary>The menu opens, still with nothing selected.</summary>
    public void Open(bool showsByItself, bool keepPage)
    {
        FakeMoveWords.Write(_rom, [], _words);
        _subscreen.Start(keepPage);
        IsOnScreen = true;
        Selected = null;
        _subscreen.Write(ActionsMenu, cursor: null, showsByItself, _goBackButton);
        for (var frame = 0; frame < FramesBeforeTheSelection; frame++)
        {
            _frames.Frame();
        }
    }

    /// <summary>A press that selects `place`, in the same frame, or leaves it where it was.</summary>
    public void Press(ushort button, string place)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        Select(place);
        _frames.Frame();
    }

    /// <summary>Choosing with A, the only button that closes it.</summary>
    public void Close(ushort button)
    {
        if (button != Pad.A)
        {
            throw new System.ArgumentException("The actions menu closes only by choosing, with A");
        }

        Choose();
    }

    /// <summary>Choosing: the cursor is cleared in the frame of the press, and some frames later the menu goes.</summary>
    public void Choose()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Selected = null;
        _subscreen.Write(ActionsMenu, cursor: null, goBackButton: _goBackButton);
        _frames.Frame();
        _frames.ReleaseButtons();
        _subscreen.Write(menu: 0, cursor: null);
        _frames.Frame();
        IsOnScreen = false;
    }

    public void Frame() => _frames.Frame();

    private void Select(string place)
    {
        Selected = place;
        _place = place;
        _subscreen.Write(ActionsMenu, Cursor(place), goBackButton: _goBackButton);
    }

    private static (int Row, int Column) Cursor(string place) => place switch
    {
        "top" => (0, 0),
        "bottom left" => (1, 0),
        "bottom" => (1, 1),
        "bottom right" => (1, 2),
        _ => throw new System.ArgumentException($"The actions menu has no place \"{place}\""),
    };
}
