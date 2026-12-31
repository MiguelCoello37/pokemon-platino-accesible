namespace AccessiblePlatinum.Core;

/// <summary>
/// Everything said in a supported game, in order, after each frame and when the
/// player asks to hear it again; and the touch the player asks for.
/// </summary>
internal sealed class GameSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly NewPresses _presses;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ScreensInOrder _screens;
    private readonly BattlePresses _battlePresses;
    private readonly ListSpeech[] _optionLists;
    private readonly PokeBallWait _pokeBall;
    private readonly PointSpeech _places;
    private readonly Walking _walking;
    private readonly BlueTileSpeech _blueTile;
    private readonly WaterSpeech _water;
    private readonly BagHitSpeech _bagHits;
    private readonly HintSpeech _hint;
    private readonly BattlePokemonSpeech _opposing;
    private readonly BattlePokemonSpeech _player;
    private readonly ExperienceSpeech _experience;

    public GameSpeech(IMemory memory, IRom rom, RomVersion version, ISpeech speech, ITouchScreen touchScreen, IPad pad, string touchKey, string language)
    {
        var addresses = version.Addresses;
        _memory = memory;
        _addresses = addresses;
        _presses = new NewPresses(memory, addresses);
        var words = new RomWords(rom, version.Rom.TextsFile);
        var moveWords = new MoveWords(rom, version.Rom, words);
        var movesMenu = new MovesMenuSpeech(memory, addresses, moveWords, speech, language);
        var moveSentence = new MoveSentence(moveWords, language);
        var forgetMoveWords = new ForgetMoveWords(version.Rom.ForgetMoveTexts, words);
        var forgetMove = new ForgetMoveSpeech(memory, addresses, new ForgetMoveSentence(moveSentence, language),
            forgetMoveWords, moveWords, speech, language);
        var actionsMenu = new ActionsMenuSpeech(memory, addresses, new ActionWords(words, version.Rom.BattleTexts), speech, language);
        var itemWords = new ItemWords(words, version.Rom.ItemTexts);
        var pokemonDataWords = new PokemonDataWords(rom, words, version.Rom.PokemonDataTexts, itemWords, version.Rom.TypeNamesBank);
        var metWords = new MetWords(rom, version.Rom.TextsFile, version.Rom.PokemonDataTexts.Bank, words, version.Rom.PokemonDataTexts.Met);
        var pokemonData = new PokemonDataSpeech(memory, addresses, new PokemonDataSentence(pokemonDataWords, metWords, new MovesPageSentence(moveSentence, pokemonDataWords, language), language), speech, language);
        var learnMove = new LearnMoveSpeech(memory, addresses, new LearnMoveSentence(moveSentence, pokemonDataWords, language), speech, language);
        var regionMap = new RegionMapSpeech(memory, addresses, new RegionMapSentence(version.Rom.RegionMapTexts, words, language), speech);
        var titleScreen = new TitleScreenSpeech(memory, addresses, speech, language);
        var sinnohNumbers = new SinnohNumbers(rom, version.Rom.PokemonDataTexts.SinnohNumbersFile);
        var mainMenu = new MainMenuSpeech(memory, addresses, _presses, new MainMenuSentence(memory, rom, version.Rom.TextsFile, version.Rom.MainMenuTexts, sinnohNumbers, language), speech);
        var bag = new BagSpeech(memory, addresses, _presses, itemWords, speech, language);
        var shop = new ShopSpeech(memory, addresses, _presses, new ShopSentence(new ItemPrices(rom, version.Rom.ItemDataFile), language), itemWords, speech, language);
        var clerkMenu = new ListSpeech(() => ShopScreen.Find(memory, addresses)?.ClerkMenu, _presses, speech, language);
        var numbers = new VisitNumbers();
        var maps = new MapsWithRules(new IMapWithRules[]
        {
            new HearthomeGym(), new VeilstoneGym(numbers), new PastoriaGym(),
            new CanalaveGym(memory, addresses), new RoomLifts(IronIslandLifts.Rooms),
        });
        var ways = new WayOfMap(rom, version.Rom.LandDataFile, maps);
        _walking = new Walking(pad, ways, takeovers: () => new Takeover[]
        {
            // First: until its fourth frame nothing tells it from another task, and a door straight from the water is expected with it.
            new Landing(),
            // A push expects one of these or the landing, never two, and no map has them and a lift: their place decides nothing.
            new StartingToSurf(memory, addresses), new ClearingTheWay(memory, addresses),
            // Knows its ride by the lift that moved, whatever the push was.
            new LiftWatch(maps, language),
            // Last: it takes any task for its own.
            new GoingThrough(),
        }, speech, language);
        _blueTile = new BlueTileSpeech(speech, language, _walking);
        _water = new WaterSpeech(speech, language);
        var people = new PersonSentence(new SpeciesWords(words, version.Rom.SpeciesNamesBank));
        var points = new PointsOfMap(people, numbers, new ExaminedOfMap(rom, version.Rom.LandDataFile), maps);
        _places = new PointSpeech(memory, addresses, people, speech, language, ways, _walking, points);
        _bagHits = new BagHitSpeech(speech, language, numbers);
        _hint = new HintSpeech(memory, addresses, speech, language,
            new IGymHint[] { new VeilstoneHint(ways, language, numbers), new PastoriaHint(ways, () => _water.Moving, language) });
        _opposing = new BattlePokemonSpeech(memory, addresses, speech, language, BattleSide.Opposing);
        _player = new BattlePokemonSpeech(memory, addresses, speech, language, BattleSide.Player);
        _experience = new ExperienceSpeech(memory, addresses, speech, language);
        _textBoxes = new TextBoxSpeech(memory, addresses, speech);
        var yesNo = new ListSpeech(
            () => OverworldYesNo.Find(memory, addresses) ?? EvolutionYesNo.Find(memory, addresses) ?? TeamYesNo.Find(memory, addresses),
            _presses, speech, language);
        var teamSentence = new TeamSentence(words, version.Rom.TeamTexts, new PanelWords(memory, new SpeciesData(rom, version.Rom.SpeciesDataFile, version.Rom.EvolutionsFile), words, version.Rom.TeamTexts), language);
        var team = new TeamSpeech(memory, addresses, _presses, teamSentence, _textBoxes, yesNo, speech);
        var switchWords = new BattleSwitchWords(version.Rom.BattleSwitchTexts, words, moveWords);
        var battleSwitch = new BattleSwitchSpeech(memory, addresses, new BattleSwitchSentence(teamSentence, switchWords, language), _textBoxes, speech);
        var battleBagWords = new BattleBagWords(version.Rom.BattleBagTexts, words, itemWords, moveWords);
        var battleBag = new BattleBagSpeech(memory, addresses, new BattleBagSentence(battleBagWords, language), _textBoxes, speech);
        var pcTeam = new PcTeamSpeech(memory, addresses, new PcTeamSentence(itemWords, language), new PcMenuSpeech(new PcMenuSentence(words, language), speech, language), speech, isCovered: () => bag.OnScreen);
        var startMenu = new StartMenuSpeech(memory, addresses, speech, language);
        var question = new BattleQuestion(memory, addresses, _textBoxes);
        var partyGauges = new PartyGaugeSpeech(memory, addresses, speech, _textBoxes, language);
        _battlePresses = new BattlePresses(memory, addresses);
        // The next page interrupts Rowan's lists, so they don't stop by themselves (plan core/st-18, D2).
        var rowanLists = new ListSpeech(() => RowanLists.Find(memory, addresses), _presses, speech, language, stopsWhenClosed: false);
        var conversationList = new ListSpeech(() => ConversationOptionList.Find(memory, addresses), _presses, speech, language);
        // Heard after the page they belong to, after a frame and with T.
        _optionLists = new[] { rowanLists, yesNo, conversationList, clerkMenu };
        _pokeBall = new PokeBallWait(memory, addresses, speech, touchScreen, touchKey, language);
        _screens = new ScreensInOrder(
            // First: under these two the other readers would look at something else, and stopping them cuts nothing that follows (plan core/st-13, section 2).
            titleScreen, mainMenu,
            // Before the team screen, which comes back when they go: stopping them never cuts its entry (plans core/st-54 and core/st-85, section 2).
            pokemonData, learnMove, regionMap,
            // Before the start menu, whose option follows when they close (plan core/st-52, D3).
            team, pcTeam,
            // Before the text boxes: stopping an option never cuts the page that follows.
            startMenu, movesMenu, forgetMove,
            // Before the text boxes, which say their messages, and before the actions menu, whose option they replace (plans core/st-69, section 2, and core/st-72, D3).
            battleSwitch, battleBag,
            // Before the actions menu: the question goes before its option (plan core/st-22, section 2), and a gauge before the text it appears with (plan core/st-41, D3).
            question, partyGauges,
            // These only need to be before the text boxes, and the actions menu after its question.
            actionsMenu, bag, shop);
    }

    /// <summary>
    /// Looks at the game after a frame and says what started: the screens before the text boxes, so stopping
    /// an option never cuts the page that follows it; the text boxes before the lists, so a question goes
    /// before its option; and the prompt last. False when something couldn't be spoken.
    /// </summary>
    public bool AfterFrame()
    {
        // Whatever ended the wait, a button or the touch, the next page interrupts (plan core/st-10, D2).
        if (_pokeBall.Ended())
        {
            _textBoxes.GoOn();
        }

        _presses.AfterFrame();
        var meaning = _battlePresses.AfterFrame(_presses.Latest);
        var spoken = _screens.AfterFrame();
        foreach (var list in _optionLists)
        {
            list.StopIfClosed();
        }

        spoken &= _textBoxes.AfterFrame(_presses.Latest, meaning);
        foreach (var list in _optionLists)
        {
            spoken &= list.AfterFrame();
        }

        // Read once for all of them, and never kept: a key pressed before the next frame reads it afresh (ISSUE-10).
        var readable = Overworld.TryRead(_memory, _addresses, out var overworld);
        _places.AfterFrame(overworld);
        spoken &= _walking.AfterFrame(readable, overworld);
        spoken &= _blueTile.AfterFrame(overworld);
        spoken &= _water.AfterFrame(overworld);
        spoken &= _bagHits.AfterFrame(readable, overworld);
        return _pokeBall.AfterFrame() && spoken;
    }

    /// <summary>
    /// T: says again what is on screen, as the screen shown does; with none, the page, interrupting, then the
    /// selected option and the prompt. False when something couldn't be spoken; with nothing, says nothing.
    /// </summary>
    public bool Repeat() => _screens.Ask<ISaysAgain>(screen => screen.Repeat()) ?? RepeatText();

    private bool RepeatText()
    {
        var spoken = _textBoxes.RepeatPage();
        foreach (var list in _optionLists)
        {
            spoken &= list.Repeat();
        }

        return _pokeBall.Repeat() && spoken;
    }

    public bool Touch() => _pokeBall.Touch();

    /// <summary>N: how much the player has of what the screen shows; with none, says nothing.</summary>
    public bool Money() => _screens.Ask<ISaysAmount>(screen => screen.Amount()) ?? true;

    /// <summary>J, K or L: a datum of the screen shown; with none, selects a place of the map and says it. T never says either (ST-19, criterion 6).</summary>
    public bool Place(Direction direction) => _screens.Ask<IGoesThrough>(screen => screen.Press(direction)) ?? _places.Press(direction);

    /// <summary>G: the way of the screen shown, or to the selected place (ST-43).</summary>
    public bool Way() => _screens.Ask<ILeadsTheWay>(screen => screen.Way()) ?? _places.PressWay();

    /// <summary>Shift+G: follows the way of the screen shown; with none, stops the walk under way, or walks to the selected place (ST-63).</summary>
    public bool Walk() => _screens.Ask<ILeadsTheWay>(screen => screen.Walk())
        ?? (_walking.UnderWay ? _walking.Stop() : _places.PressWalk());

    /// <summary>Says the next move of the gym's puzzle with V (ST-74, ST-79).</summary>
    public bool Hint() => _hint.Press();

    /// <summary>Shift+J, K or L: changes or says the category, of the screen shown or of the places (ST-26); T never says one.</summary>
    public bool Category(Direction direction) => _screens.Ask<IHasCategories>(screen => screen.Category(direction)) ?? _places.PressCategory(direction);

    /// <summary>Says the opposing Pokémon with H; nothing after a frame (ST-24).</summary>
    public bool OpposingPokemon() => _opposing.Press();

    /// <summary>Says the player's Pokémon with Shift+H; nothing after a frame (ST-23).</summary>
    public bool PlayerPokemon() => _player.Press();

    /// <summary>Says the experience bar of the player's Pokémon with Shift+E; nothing after a frame (ST-51).</summary>
    public bool PlayerExperience() => _experience.Press();
}
