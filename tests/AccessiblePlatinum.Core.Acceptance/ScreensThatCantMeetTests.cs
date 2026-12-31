using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// T asks the screens in the order they are heard after a frame, which decides nothing between two that can't be on
/// screen at once (plan core/st-96, D1): what the one before left in memory, still reachable or not, doesn't answer T for the
/// one that is running.
/// </summary>
public sealed class ScreensThatCantMeetTests
{
    private const string SwitchEntry = "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 1";
    private const string Description = "Calma los nervios";

    private ToolSession _tool = null!;
    private FakeMemory _memory = null!;
    private GameFrames _frames = null!;
    private FieldSystem _field = null!;
    private TextBoxGame _textBox = null!;
    private TeamGame _team = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _memory = _tool.Memory;
        _frames = new GameFrames(_memory, _tool);
        _field = new FieldSystem(_memory);
        _textBox = new TextBoxGame(_memory, _frames);
        _team = new TeamGame(_memory, _tool.Rom, _frames, _field, _textBox);
        _team.Add("Starly", 20, "female", 13, 56);
        _tool.Start();
    }

    [Test]
    public void TheBattlesSwitchScreenAnswersOverATeamScreenLeftInMemory()
    {
        _team.Appear(0);
        ShowTheSwitchScreen();

        Assert.That(HeardWithT(), Is.EqualTo(SwitchEntry));
    }

    [Test]
    public void TheBattlesSwitchScreenAnswersOverAStartMenuLeftInMemory()
    {
        ShowTheStartMenu();
        ShowTheSwitchScreen();

        Assert.That(HeardWithT(), Is.EqualTo(SwitchEntry));
    }

    [Test]
    public void TheBattlesBagAnswersOverATeamScreenLeftInMemory()
    {
        _team.Appear(0);
        var button = ShowTheBattlesBag();

        Assert.That(HeardWithT(), Is.EqualTo(button));
    }

    [Test]
    public void TheBattlesBagAnswersOverAStartMenuLeftInMemory()
    {
        ShowTheStartMenu();
        var button = ShowTheBattlesBag();

        Assert.That(HeardWithT(), Is.EqualTo(button));
    }

    [Test]
    public void TheBagAnswersOverAStartMenuLeftInMemory()
    {
        ShowTheStartMenu();
        var bag = new BagGame(_memory, _tool.Rom, _frames, _field, new SaveData(_memory));
        bag.AddItem(1, "Tila", 3, Description);
        bag.Appear(1, selected: null);

        Assert.That(HeardWithT(), Is.EqualTo(Description));
    }

    // The two are the data of the overworld's only task: one's data takes the other's place.
    [Test]
    public void AShopAnswersOverAStartMenuLeftInMemory()
    {
        ShowTheStartMenu();
        var shop = new ShopGame(_memory, _tool.Rom, _textBox, _frames) { Money = 3000 };
        shop.AddItem("Tila", 200, Description);
        shop.ShowList("Tila");

        Assert.That(HeardWithT(), Is.EqualTo(Description));
    }

    [Test]
    public void TheRegionMapAnswersOverAPokemonsDataLeftInMemory()
    {
        new PokemonDataGame(_memory, _tool.Rom, _frames, _field, _team).Open(0);
        ShowTheRegionMap();

        Assert.That(HeardWithT(), Is.EqualTo("Ciudad Rocavelo, estás aquí"));
    }

    [Test]
    public void TheRegionMapAnswersOverThePageToChooseAMoveLeftInMemory()
    {
        var page = new LearnMoveGame(_memory, _tool.Rom, _frames);
        page.SetMove(0, new FakeSheetMove("Soplido", "viento", "especial", 40, 100, 35, 35, "Sopla muy fuerte."));
        page.Appear(evolved: false, wantsToLearn: false, cursor: 0);
        ShowTheRegionMap();

        Assert.That(HeardWithT(), Is.EqualTo("Ciudad Rocavelo, estás aquí"));
    }

    private void ShowTheStartMenu() => new StartMenuGame(_memory, _textBox, _frames, _field).Appear("Mochila", keepPage: false);

    private void ShowTheRegionMap()
    {
        var map = new RegionMapGame(_memory, _tool.Rom, _frames, _field) { Player = (21, 18) };
        map.SetSquare(21, 18, new("Ciudad Rocavelo", "city", CanFly: true));
        map.Appear(RegionMapGame.BagMap);
    }

    private void ShowTheSwitchScreen()
    {
        var battle = new BattleSystem(_memory);
        var screen = new BattleSwitchGame(_memory, _tool.Rom, new BattleSubscreenGame(_memory, _textBox, _frames, battle), battle, _textBox, _frames, _team);
        screen.SetFighting(0);
        screen.Appear(0);
    }

    /// <summary>What the Bag says of the button selected when it appears.</summary>
    private string ShowTheBattlesBag()
    {
        var battle = new BattleSystem(_memory);
        var bag = new BattleBagGame(_memory, _tool.Rom, new BattleSubscreenGame(_memory, _textBox, _frames, battle), battle, _textBox, _frames);
        bag.AddItem("Obj. combate", "Ataque X", 2);
        var said = _tool.Speech.Said.Count;
        bag.AppearFirst(0);
        return _tool.Speech.Said.Skip(said).Single().Text;
    }

    private string HeardWithT()
    {
        var said = _tool.Speech.Said.Count;
        _tool.Press(Shortcut.RepeatPage, held: false);
        return _tool.Speech.Said.Skip(said).Single().Text;
    }
}
