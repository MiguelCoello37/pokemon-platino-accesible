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
    private readonly TitleScreenSpeech _titleScreen;
    private readonly MainMenuSpeech _mainMenu;
    private readonly PokemonDataSpeech _pokemonData;
    private readonly LearnMoveSpeech _learnMove;
    private readonly RegionMapSpeech _regionMap;
    private readonly TeamSpeech _team;
    private readonly PcTeamSpeech _pcTeam;
    private readonly StartMenuSpeech _startMenu;
    private readonly ForgetMoveSpeech _forgetMove;
    private readonly BattleSwitchSpeech _battleSwitch;
    private readonly BattleBagSpeech _battleBag;
    private readonly BagSpeech _bag;
    private readonly ShopSpeech _shop;
    private readonly ListSpeech _clerkMenu;
    private readonly TextBoxSpeech _textBoxes;
    private readonly ScreensInOrder _screens;
    private readonly BattlePresses _battlePresses;
    private readonly ListSpeech _lists;
    private readonly ListSpeech _yesNo;
    private readonly ListSpeech _conversationList;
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
        _forgetMove = new ForgetMoveSpeech(memory, addresses, new ForgetMoveSentence(moveSentence, language),
            forgetMoveWords, moveWords, speech, language);
        var actionsMenu = new ActionsMenuSpeech(memory, addresses, new ActionWords(words, version.Rom.BattleTexts), speech, language);
        var itemWords = new ItemWords(words, version.Rom.ItemTexts);
        var pokemonDataWords = new PokemonDataWords(rom, words, version.Rom.PokemonDataTexts, itemWords, version.Rom.TypeNamesBank);
        var metWords = new MetWords(rom, version.Rom.TextsFile, version.Rom.PokemonDataTexts.Bank, words, version.Rom.PokemonDataTexts.Met);
        _pokemonData = new PokemonDataSpeech(memory, addresses, new PokemonDataSentence(pokemonDataWords, metWords, new MovesPageSentence(moveSentence, pokemonDataWords, language), language), speech, language);
        _learnMove = new LearnMoveSpeech(memory, addresses, new LearnMoveSentence(moveSentence, pokemonDataWords, language), speech, language);
        _regionMap = new RegionMapSpeech(memory, addresses, new RegionMapSentence(version.Rom.RegionMapTexts, words, language), speech);
        _titleScreen = new TitleScreenSpeech(memory, addresses, speech, language);
        var sinnohNumbers = new SinnohNumbers(rom, version.Rom.PokemonDataTexts.SinnohNumbersFile);
        _mainMenu = new MainMenuSpeech(memory, addresses, _presses, new MainMenuSentence(memory, rom, version.Rom.TextsFile, version.Rom.MainMenuTexts, sinnohNumbers, language), speech);
        _bag = new BagSpeech(memory, addresses, _presses, itemWords, speech, language);
        _shop = new ShopSpeech(memory, addresses, _presses, new ShopSentence(new ItemPrices(rom, version.Rom.ItemDataFile), language), itemWords, speech, language);
        _clerkMenu = new ListSpeech(() => ShopScreen.Find(memory, addresses)?.ClerkMenu, _presses, speech, language);
        var numbers = new VisitNumbers();
        var maps = new MapsWithRules(new IMapWithRules[]
        {
            new HearthomeGym(), new VeilstoneGym(numbers), new PastoriaGym(),
            new CanalaveGym(memory, addresses), new RoomLifts(IronIslandLifts.Rooms),
        });
        var ways = new WayOfMap(rom, version.Rom.LandDataFile, maps);
        _walking = new Walking(memory, addresses, pad, ways, new LiftWatch(maps), speech, language);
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
        var teamSentence = new TeamSentence(words, version.Rom.TeamTexts, new PanelWords(memory, new SpeciesData(rom, version.Rom.SpeciesDataFile, version.Rom.EvolutionsFile), words, version.Rom.TeamTexts), language);
        _team = new TeamSpeech(memory, addresses, _presses, teamSentence, _textBoxes, speech);
        var switchWords = new BattleSwitchWords(version.Rom.BattleSwitchTexts, words, moveWords);
        _battleSwitch = new BattleSwitchSpeech(memory, addresses, new BattleSwitchSentence(teamSentence, switchWords, language), _textBoxes, speech);
        var battleBagWords = new BattleBagWords(version.Rom.BattleBagTexts, words, itemWords, moveWords);
        _battleBag = new BattleBagSpeech(memory, addresses, new BattleBagSentence(battleBagWords, language), _textBoxes, speech);
        _pcTeam = new PcTeamSpeech(memory, addresses, new PcTeamSentence(itemWords, language), new PcMenuSpeech(new PcMenuSentence(words, language), speech, language), speech);
        _startMenu = new StartMenuSpeech(memory, addresses, speech, language);
        var question = new BattleQuestion(memory, addresses, _textBoxes);
        var partyGauges = new PartyGaugeSpeech(memory, addresses, speech, _textBoxes, language);
        _battlePresses = new BattlePresses(memory, addresses);
        _lists = new ListSpeech(() => RowanLists.Find(memory, addresses), _presses, speech, language);
        _yesNo = new ListSpeech(
            () => OverworldYesNo.Find(memory, addresses) ?? EvolutionYesNo.Find(memory, addresses) ?? TeamYesNo.Find(memory, addresses),
            _presses, speech, language);
        _conversationList = new ListSpeech(() => ConversationOptionList.Find(memory, addresses), _presses, speech, language);
        _pokeBall = new PokeBallWait(memory, addresses, speech, touchScreen, touchKey, language);
        _screens = new ScreensInOrder(
            // First: under these two the other readers would look at something else, and stopping them cuts nothing that follows (plan core/st-13, section 2).
            _titleScreen, _mainMenu,
            // Before the team screen, which comes back when they go: stopping them never cuts its entry (plans core/st-54 and core/st-85, section 2).
            _pokemonData, _learnMove, _regionMap,
            // Before the start menu, whose option follows when they close (plan core/st-52, D3).
            _team, _pcTeam,
            // Before the text boxes: stopping an option never cuts the page that follows.
            _startMenu, movesMenu, _forgetMove,
            // Before the text boxes, which say their messages, and before the actions menu, whose option they replace (plans core/st-69, section 2, and core/st-72, D3).
            _battleSwitch, _battleBag,
            // Before the actions menu: the question goes before its option (plan core/st-22, section 2), and a gauge before the text it appears with (plan core/st-41, D3).
            question, partyGauges,
            actionsMenu, _bag, _shop);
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
        // Only the Yes/No, the conversation's option list and the clerk's menu stop when they close: the next page interrupts Rowan's lists (plan core/st-18, D2).
        _yesNo.StopIfClosed();
        _conversationList.StopIfClosed();
        _clerkMenu.StopIfClosed();
        spoken &= _textBoxes.AfterFrame(_presses.Latest, meaning);
        spoken &= _lists.AfterFrame();
        spoken &= _yesNo.AfterFrame();
        spoken &= _conversationList.AfterFrame();
        spoken &= _clerkMenu.AfterFrame();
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
    /// Says again what is on screen: with the region map, the square of its cursor (ST-75); with a Pokémon's data, the whole page (ST-54); with the page to choose a move to forget, its selected entry or warning (ST-85); with the battle's switch screen, its selected entry or button, or over a message its page (ST-69); with the team screen, its selected entry or menu option, or over a message of the screen its page (ST-52, ST-53); with the PC's team window, its selected entry (ST-68); with the start menu, its option alone,
    /// interrupting, even over a page left under it (plan core/st-17, D3); otherwise
    /// the page, interrupting, then the selected option and the prompt; with the Bag's list, the description of
    /// its selected entry, interrupting (ST-27, ST-86); with a shop's list of items on sale, the
    /// description of the selected item (ST-48). False when
    /// something couldn't be spoken; with nothing, says nothing.
    /// </summary>
    public bool Repeat()
    {
        // First: other readers look at the running screen's data, which under these is something else (plan core/st-13, section 4).
        if (_titleScreen.OnScreen)
        {
            return _titleScreen.Repeat();
        }

        if (_mainMenu.OnScreen)
        {
            return _mainMenu.Repeat();
        }

        if (_regionMap.OnScreen)
        {
            return _regionMap.Repeat();
        }

        if (_pokemonData.OnScreen)
        {
            return _pokemonData.Repeat();
        }

        if (_learnMove.OnScreen)
        {
            return _learnMove.Repeat();
        }

        if (_battleSwitch.OnScreen)
        {
            return _battleSwitch.Repeat();
        }

        if (_battleBag.OnScreen)
        {
            return _battleBag.Repeat();
        }

        if (_team.OnScreen)
        {
            var repeated = _team.Repeat();
            return _yesNo.Repeat() && repeated;
        }

        // A Bag opened over the PC leaves its team window under it (plan core/st-86, D4).
        if (_pcTeam.OnScreen && !_bag.IsOpen)
        {
            return _pcTeam.Repeat();
        }

        // With the Bag's list on screen, only the description of its selected entry (plan core/st-27, section 2).
        if (_bag.OnScreen)
        {
            return _bag.Repeat();
        }

        if (_shop.OnScreen)
        {
            return _shop.Repeat();
        }

        if (_startMenu.OnScreen)
        {
            return _startMenu.Repeat();
        }

        var spoken = _textBoxes.RepeatPage();
        spoken &= _lists.Repeat();
        spoken &= _yesNo.Repeat();
        spoken &= _conversationList.Repeat();
        spoken &= _clerkMenu.Repeat();
        return _pokeBall.Repeat() && spoken;
    }

    public bool Touch() => _pokeBall.Touch();

    /// <summary>N: the money, where the shop shows it (ST-48), or the Poffins, in the Bag that shows them (ST-86).</summary>
    public bool Money()
    {
        var spoken = _shop.Money();
        return _bag.Poffins() && spoken;
    }

    /// <summary>
    /// J, K or L: with a Pokémon's data on screen, a datum of the page (ST-54); on the page to choose a move to forget, a datum of the entry (ST-85); on a sheet of the forget-move screen, a datum of the move (ST-62); otherwise selects a place of the
    /// map and says it. T never says either (ST-19, criterion 6).
    /// </summary>
    public bool Place(Direction direction)
    {
        if (_pokemonData.OnScreen)
        {
            return _pokemonData.Press(direction);
        }

        if (_learnMove.OnScreen)
        {
            return _learnMove.Press(direction);
        }

        return _forgetMove.OnSheet ? _forgetMove.Press(direction) : _places.Press(direction);
    }

    /// <summary>Says the way to the selected place with G (ST-43).</summary>
    public bool Way() => _places.PressWay();

    /// <summary>Shift+G: stops the walk under way, or walks to the selected place (ST-63).</summary>
    public bool Walk() => _walking.UnderWay ? _walking.Stop() : _places.PressWalk();

    /// <summary>Says the next move of the gym's puzzle with V (ST-74, ST-79).</summary>
    public bool Hint() => _hint.Press();

    /// <summary>Changes or says the category of the places with Shift+J, K or L (ST-26); T never says one.</summary>
    public bool Category(Direction direction) => _places.PressCategory(direction);

    /// <summary>Says the opposing Pokémon with H; nothing after a frame (ST-24).</summary>
    public bool OpposingPokemon() => _opposing.Press();

    /// <summary>Says the player's Pokémon with Shift+H; nothing after a frame (ST-23).</summary>
    public bool PlayerPokemon() => _player.Press();

    /// <summary>Says the experience bar of the player's Pokémon with Shift+E; nothing after a frame (ST-51).</summary>
    public bool PlayerExperience() => _experience.Press();
}
