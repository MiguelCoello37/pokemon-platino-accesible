namespace AccessiblePlatinum.Core;

/// <summary>
/// The tool's run over one loaded game: what is said at the start, and what is
/// said after each frame.
/// </summary>
public sealed class GameSession
{
    private readonly GameSpeech? _speech;
    private readonly string _language;

    private GameSession(StartupOutcome start, GameSpeech? speech)
    {
        WindowText = start.WindowText;
        _language = start.Language;
        _speech = speech;
    }

    /// <summary>What the tool's window shows: the start's text, until a page or an option can't be spoken.</summary>
    public string WindowText { get; private set; }

    /// <summary>
    /// Says what the start says, and returns the session that goes on from there.
    /// With a version that isn't supported, the session says nothing more.
    /// `touchKey` is the name of the touch shortcut's key, which the prompt says.
    /// </summary>
    public static GameSession Start(IMemory memory, IRom rom, ISpeech speech, ITouchScreen touchScreen, IPad pad, string touchKey, string displayLanguage)
    {
        var start = Startup.Run(memory, speech, displayLanguage);
        var gameSpeech = start.Version is null
            ? null
            : new GameSpeech(memory, rom, start.Version, speech, touchScreen, pad, touchKey, start.Language);
        return new GameSession(start, gameSpeech);
    }

    /// <summary>
    /// The player pressed a shortcut's key; `held` is true when the key was already
    /// down, and then nothing happens (plan core/st-10, D4). With a version that
    /// isn't supported, nothing happens either. It can be called at any moment
    /// between two frames, also with the game paused.
    /// <list type="bullet">
    /// <item><see cref="Shortcut.RepeatPage"/> says the page on screen again, interrupting, and then
    /// the selected option and the prompt, without interrupting; with the start menu on screen, only
    /// its option, interrupting; with the Bag's list, only the description of its selected entry, interrupting;
    /// with none, says nothing. With a shop's list of items on sale, only the selected item's description;</item>
    /// <item><see cref="Shortcut.TouchScreen"/> touches the screen where the game waits for a touch,
    /// saying nothing; otherwise says why nothing was touched, interrupting.</item>
    /// <item><see cref="Shortcut.PreviousPlace"/>, <see cref="Shortcut.SelectedPlace"/> and
    /// <see cref="Shortcut.NextPlace"/> select a place of the map and say it with its steps, interrupting; on a
    /// sheet of the forget-move screen they say its data instead, one by one (ST-62);
    /// elsewhere outside the overworld they say it isn't the moment.</item>
    /// <item><see cref="Shortcut.Way"/> says the walking way to the selected place, selecting the nearest
    /// when none is, interrupting; outside the overworld it says it isn't the moment.</item>
    /// <item><see cref="Shortcut.Walk"/> walks to the selected place by that way, saying where to, and with a walk under
    /// way stops it; with a task of the game's, outside the overworld or not on foot, it says it isn't the moment.</item>
    /// <item><see cref="Shortcut.PreviousCategory"/> and <see cref="Shortcut.NextCategory"/> change the category the
    /// places go through, and <see cref="Shortcut.CurrentCategory"/> keeps it; the three say it with its count,
    /// interrupting; outside the overworld they change nothing and say it isn't the moment.</item>
    /// <item><see cref="Shortcut.Money"/> says the money the player has, where the screen shows it, or the Poffins in the Bag opened to cook them, interrupting;</item>
    /// <item><see cref="Shortcut.OpposingPokemon"/> says the opposing Pokémon in battle, from left to right,
    /// interrupting; with none, says it isn't the moment.</item>
    /// <item><see cref="Shortcut.PlayerPokemon"/> says the player's Pokémon in battle, the player's own first,
    /// interrupting; with none, says it isn't the moment.</item>
    /// <item><see cref="Shortcut.PlayerExperience"/> says how full the experience bar of the player's Pokémon is,
    /// interrupting; with no bar on screen, says it isn't the moment.</item>
    /// <item><see cref="Shortcut.Hint"/> says the next move of the gym's puzzle: which punching bag to hit and which
    /// way in the Veilstone Gym, which button to step on in the Pastoria Gym. It interrupts; elsewhere and while the
    /// puzzle moves, says it isn't the moment.</item>
    /// </list>
    /// </summary>
    public void Press(Shortcut shortcut, bool held)
    {
        if (held || _speech is null)
        {
            return;
        }

        var spoken = shortcut switch
        {
            Shortcut.RepeatPage => _speech.Repeat(),
            Shortcut.TouchScreen => _speech.Touch(),
            Shortcut.PreviousPlace => _speech.Place(Direction.Previous),
            Shortcut.SelectedPlace => _speech.Place(Direction.Current),
            Shortcut.NextPlace => _speech.Place(Direction.Next),
            Shortcut.Way => _speech.Way(),
            Shortcut.PreviousCategory => _speech.Category(Direction.Previous),
            Shortcut.CurrentCategory => _speech.Category(Direction.Current),
            Shortcut.NextCategory => _speech.Category(Direction.Next),
            Shortcut.OpposingPokemon => _speech.OpposingPokemon(),
            Shortcut.PlayerPokemon => _speech.PlayerPokemon(),
            Shortcut.Money => _speech.Money(),
            Shortcut.PlayerExperience => _speech.PlayerExperience(),
            Shortcut.Walk => _speech.Walk(),
            Shortcut.Hint => _speech.Hint(),
            _ => throw new System.ArgumentOutOfRangeException(nameof(shortcut), shortcut, "Not a shortcut"),
        };
        if (!spoken)
        {
            WindowText = Messages.Text(MessageId.SpeechUnavailable, _language);
        }
    }

    /// <summary>Called once per emulated frame.</summary>
    public void AfterFrame()
    {
        if (_speech is not null && !_speech.AfterFrame())
        {
            WindowText = Messages.Text(MessageId.SpeechUnavailable, _language);
        }
    }
}
