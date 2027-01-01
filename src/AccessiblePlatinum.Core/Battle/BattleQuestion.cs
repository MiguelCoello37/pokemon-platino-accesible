using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the battle's question, "what should the Pokémon do?", once per turn for each Pokémon, when the game
/// opens the actions menu. The game writes it at once into the battle's string, with no text printer
/// (plan core/st-22, section 2). Keeps the menu it saw in the last frame and the questions said.
/// </summary>
internal sealed class BattleQuestion : IHeardAfterFrame
{
    // The menus 1 to 10 are the actions menu; 2 and 4 are the second Pokémon's in a double battle.
    private const byte FirstMenuNumber = 1;
    private const byte LastMenuNumber = 10;
    private static readonly byte[] MenusOfTheSecondPokemon = [2, 4];
    private const int PokemonPerSide = 2;

    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly TextBoxSpeech _textBoxes;
    private readonly bool[] _said = new bool[PokemonPerSide];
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
        var previousMenu = _previousMenu;
        var previousCursor = _previousCursor;
        _previousMenu = subscreen?.MenuNumber;
        _previousCursor = subscreen?.ShowsCursor ?? false;
        if (subscreen is not { MenuNumber: >= FirstMenuNumber and <= LastMenuNumber }
            || (subscreen.MenuNumber == previousMenu && !(subscreen.ShowsCursor && !previousCursor)))
        {
            return true;
        }

        // An unreadable question is no question, as with a text printer: nothing is said.
        var top = BattleTopScreen.Find(_memory, subscreen);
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
            Array.Clear(_said, 0, _said.Length);
            (_knowsTurn, _seed, _turn) = (true, top.Seed, top.Turn);
        }

        var pokemon = Array.IndexOf(MenusOfTheSecondPokemon, subscreen.MenuNumber) >= 0 ? 1 : 0;
        var say = !_said[pokemon];
        _said[pokemon] = true;
        return _textBoxes.ShowAtOnce(text, top.TextBoxWindow, say);
    }
}
