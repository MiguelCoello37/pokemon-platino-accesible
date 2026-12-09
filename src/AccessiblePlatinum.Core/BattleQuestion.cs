namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the battle's question, "what should the Pokémon do?", once per turn for each Pokémon, when the game
/// opens the actions menu. The game writes it at once into the battle's string, with no text printer
/// (plan core/st-22, section 2). Keeps the menu it saw in the last frame and the questions said.
/// </summary>
internal sealed class BattleQuestion
{
    // The menus 1 to 10 are the actions menu; 2 and 4 are the second Pokémon's in a double battle.
    private const byte FirstMenuNumber = 1;
    private const byte LastMenuNumber = 10;
    private const byte SecondPokemonMenu = 2;
    private const byte SecondPokemonMenuInTheirSide = 4;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly TextBoxSpeech _textBoxes;
    private readonly bool[] _said = new bool[2];
    private byte? _previousMenu;
    private bool _previousCursor;
    private bool _knowsTurn;
    private uint _seed;
    private uint _turn;

    public BattleQuestion(IMemory memory, AddressTable addresses, TextBoxSpeech textBoxes)
    {
        _memory = memory;
        _addresses = addresses;
        _textBoxes = textBoxes;
    }

    /// <summary>Looks at the game after a frame. False when the question couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        var subscreen = BattleSubscreen.Find(_memory, _addresses);
        var menu = subscreen?.MenuNumber;
        var cursor = subscreen?.ShowsCursor ?? false;
        var opened = subscreen is { MenuNumber: >= FirstMenuNumber and <= LastMenuNumber }
            && (menu != _previousMenu || (cursor && !_previousCursor));
        _previousMenu = menu;
        _previousCursor = cursor;
        if (!opened)
        {
            return true;
        }

        var top = BattleTopScreen.Find(_memory, subscreen!);
        if (top.Question is not { } characters)
        {
            return true;
        }

        var text = GameText.Speech(characters, 0, characters.Length);
        if (text.Length == 0)
        {
            return true;
        }

        if (!_knowsTurn || top.Seed != _seed || top.Turn != _turn)
        {
            _said[0] = _said[1] = false;
            (_knowsTurn, _seed, _turn) = (true, top.Seed, top.Turn);
        }

        var pokemon = subscreen!.MenuNumber is SecondPokemonMenu or SecondPokemonMenuInTheirSide ? 1 : 0;
        var say = !_said[pokemon];
        _said[pokemon] = true;
        return _textBoxes.ShowAtOnce(text, top.TextBoxWindow, say);
    }
}
