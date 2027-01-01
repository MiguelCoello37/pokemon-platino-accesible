using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a Bag that isn't the start menu's, or one that can't be read.</summary>
public sealed class BagTests
{
    private const string Opening = "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2";

    private FakeMemory _memory = null!;
    private FakeRom _rom = null!;
    private FakeSpeech _speech = null!;
    private TextBoxGame _textBoxes = null!;
    private ToolSession _tool = null!;
    private BagGame _bag = null!;
    private FieldSystem _field = null!;
    private SaveData _save = null!;
    private GameFrames _frames = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _memory = _tool.Memory;
        _rom = _tool.Rom;
        _speech = _tool.Speech;
        _frames = new GameFrames(_memory, _tool);
        _textBoxes = new TextBoxGame(_memory, _frames);
        _field = new FieldSystem(_memory);
        _save = new SaveData(_memory);
        _bag = new BagGame(_memory, _rom, _frames, _field, _save);
        _bag.AddItem(1, "Tila", 3, "Calma los nervios");
        _tool.Start();
    }

    [Test]
    public void TheStartMenusBagIsHeard()
    {
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.EqualTo(1));
    }

    [TestCase((byte)2, TestName = "NoBagToSell")]
    [TestCase((byte)5, TestName = "NoBagToCookWithOthers")]
    public void NoBagWithAnotherMode(byte mode)
    {
        _bag.Tamper = memory => memory.Write(_bag.ContextAddress + 0x65, mode);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [TestCase(0x18u, TestName = "NoBagWhenTheArgumentsPointElsewhere")]
    [TestCase(0x1Cu, TestName = "NoBagWhenTheDataPointsElsewhere")]
    public void NoBagWhenTheManagerPointsElsewhere(uint offset)
    {
        _bag.Tamper = memory => memory.WriteUInt32(_bag.ManagerAddress + offset, 0x02199F00);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void NoBagWithThePocketsNumberOutOfRange()
    {
        // The Bag is on the pocket of index 1, whose number is at 8 of its 12 bytes, from 0x04.
        _bag.Tamper = memory => memory.Write(_bag.ContextAddress + 0x04 + 12 + 8, 8);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void NoListWhileItsOptionsArentTheControllers()
    {
        _bag.Tamper = memory => memory.WriteUInt32(_bag.ListAddress, 0x02199F00);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void APageOnScreenUnderAnItemsMessageIsRepeatedWithT()
    {
        _bag.Appear(1, selected: null);
        _bag.PressA();
        _textBoxes.StartPage(TextBoxGame.Page("No tendría ningún efecto"), written: 1);

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard("No tendría ningún efecto"), Is.EqualTo(2));
    }

    [Test]
    public void TSaysTheMemoryCantBeReadWhenTheDescriptionCant()
    {
        _bag.Appear(1, selected: null);
        _rom.Readable = false;

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [TestCase(BagPurpose.GiveToThePc, 0x10u, 3u, TestName = "NoBagOfThePcWhoseManagerDoesntRun")]
    [TestCase(BagPurpose.GiveToThePc, 0x18u, 0x02199F00u, TestName = "NoBagOfThePcWhoseArgumentsPointElsewhere")]
    [TestCase(BagPurpose.CookPoffins, 0x10u, 3u, TestName = "NoBagOfThePoffinsWhoseManagerDoesntRun")]
    [TestCase(BagPurpose.CookPoffins, 0x18u, 0x02199F00u, TestName = "NoBagOfThePoffinsWhoseArgumentsPointElsewhere")]
    [TestCase(BagPurpose.GiveToThePc, 0x1Cu, 0x02199F00u, TestName = "NoBagOfThePcThatIsntTheRunningScreen")]
    [TestCase(BagPurpose.CookPoffins, 0x1Cu, 0x02199F00u, TestName = "NoBagOfThePoffinsThatIsntTheRunningScreen")]
    public void NoBagInAnotherApplicationThatIsntIt(BagPurpose purpose, uint offset, uint value)
    {
        _bag.AddBerry(1, "Baya Roja", 3);
        _bag.Tamper = memory => memory.WriteUInt32(_bag.ManagerAddress + offset, value);
        _bag.OpenFor(purpose, purpose == BagPurpose.GiveToThePc ? 1 : 4, selected: null);

        Assert.That(_speech.Said, Has.Count.EqualTo(_tool.MessagesAtStart));
    }

    [TestCase(1, "Tienes 1 pokocho de 100", TestName = "OnePoffinIsSaidInTheSingular")]
    [TestCase(0, "Tienes 0 pokochos de 100", TestName = "NoPoffinsAreSaidToo")]
    public void NSaysHowManyPoffinsThereAre(int count, string said)
    {
        OpenToCook();
        _save.SetPoffins(count);

        _tool.Press(Shortcut.Money, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((said, true)));
    }

    [Test]
    public void NSaysTheMemoryCantBeReadWhenThePoffinsCant()
    {
        OpenToCook();
        _save.ForgetThePoffins();

        _tool.Press(Shortcut.Money, held: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void NSaysThePoffinsWithTheBerrysMenuOpen()
    {
        OpenToCook();
        _save.SetPoffins(3);
        _bag.PressA();

        _tool.Press(Shortcut.Money, held: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Tienes 3 pokochos de 100"));
    }

    [Test]
    public void ThePoffinsAreSaidInEnglishToo()
    {
        Assert.That(Messages.Text(MessageId.Poffins, "en", 3, 100), Is.EqualTo("You have 3 Poffins of 100"));
        Assert.That(Messages.Text(MessageId.OnePoffin, "en", 100), Is.EqualTo("You have 1 Poffin of 100"));
    }

    [Test]
    public void TOverTheRefusalDoesntSayThePokemonOfThePcsWindowUnderTheBag()
    {
        const string refusal = "Tila no se puede dar.";
        var team = new TeamGame(_memory, _rom, _frames, _field, _textBoxes);
        team.Add("Starly", 20, "female", 52, 52);
        var pc = new PcGame(_memory, _rom, _frames, _field, team);
        pc.Appear(0);
        _bag.Tamper = memory =>
        {
            // The PC stays the overworld's child, and runs the Bag from its data.
            memory.WriteUInt32(_field.Address, pc.ProcessManagerAddress);
            memory.WriteUInt32(pc.ApplicationAddress + 0x210, _bag.ManagerAddress);
        };
        _bag.OpenFor(BagPurpose.GiveToThePc, 1, selected: null);
        _bag.Refuse();
        _textBoxes.OpenNewTextBox(TextBoxGame.Page(refusal), written: 1);
        _textBoxes.FinishWriting();

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((refusal, true)));
        Assert.That(Heard(refusal), Is.EqualTo(2));
    }

    [TestCase(Pad.Left)]
    [TestCase(Pad.Right)]
    public void LeftAndRightOnTheFirstEntrySayNothing(ushort button)
    {
        _bag.Appear(1, selected: null);
        var said = _speech.Said.Count;

        _bag.PressAndStay(button);

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    private void OpenToCook()
    {
        _bag.AddBerry(1, "Baya Roja", 3);
        _bag.OpenFor(BagPurpose.CookPoffins, 4, selected: null);
    }

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
