namespace AccessiblePlatinum.Core;

/// <summary>What is said of the main menu: an option with its position, and New Game's warning.</summary>
internal sealed class MainMenuSentence
{
    private readonly IMemory _memory;
    private readonly IRom _rom;
    private readonly int _textsFile;
    private readonly MainMenuTexts _texts;
    private readonly SinnohNumbers _numbers;
    private readonly string _language;

    public MainMenuSentence(IMemory memory, IRom rom, int textsFile, MainMenuTexts texts, SinnohNumbers numbers, string language)
    {
        _memory = memory;
        _rom = rom;
        _textsFile = textsFile;
        _texts = texts;
        _numbers = numbers;
        _language = language;
    }

    public string Option(MainMenuView view) => view.Option == MainMenuOption.Continue
        ? Continue(view)
        : Say(MessageId.ListOption, Say(Name(view.Option, view.Advance)), view.Position, view.Count);

    public string Warning()
    {
        var spoken = RomText.Read(_rom, _textsFile, _texts.Bank, _texts.Warning) is { } characters
            ? NewGameWarning.Speech(characters)
            : string.Empty;
        return spoken.Length > 0 ? spoken : Say(MessageId.MemoryUnreadable);
    }

    private string Continue(MainMenuView view)
    {
        if (ContinueData.Read(_memory, view.Data, _numbers) is not { } saved)
        {
            return Say(MessageId.MemoryUnreadable);
        }

        var time = $"{saved.Hours}:{saved.Minutes:D2}";
        return saved.Seen is { } seen
            ? Say(MessageId.MainMenuContinue, saved.Player, time, saved.Badges, seen, view.Position, view.Count)
            : Say(MessageId.MainMenuContinueWithoutPokedex, saved.Player, time, saved.Badges, view.Position, view.Count);
    }

    private static MessageId Name(MainMenuOption option, AdvanceGame advance) => option switch
    {
        MainMenuOption.NewGame => MessageId.MainMenuNewGame,
        MainMenuOption.MysteryGift => MessageId.MainMenuMysteryGift,
        MainMenuOption.Ranger => MessageId.MainMenuRanger,
        MainMenuOption.AdvanceGame => advance switch
        {
            AdvanceGame.Ruby => MessageId.MainMenuMigrateRuby,
            AdvanceGame.Sapphire => MessageId.MainMenuMigrateSapphire,
            AdvanceGame.LeafGreen => MessageId.MainMenuMigrateLeafGreen,
            AdvanceGame.FireRed => MessageId.MainMenuMigrateFireRed,
            _ => MessageId.MainMenuMigrateEmerald,
        },
        MainMenuOption.ConnectToWii => MessageId.MainMenuConnectToWii,
        MainMenuOption.WfcSettings => MessageId.MainMenuWfcSettings,
        _ => MessageId.MainMenuWiiMessages,
    };

    private string Say(MessageId id, params object[] arguments) => Messages.Text(id, _language, arguments);
}
