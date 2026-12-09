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

    [SetUp]
    public void StartTheTool()
    {
        _memory = new FakeMemory();
        _memory.WriteRomHeader("CPUS", 0);
        _rom = new FakeRom();
        _speech = new FakeSpeech();
        _tool = new ToolSession();
        var frames = new GameFrames(_memory, _tool);
        _textBoxes = new TextBoxGame(_memory, frames);
        _bag = new BagGame(_memory, _rom, frames);
        _bag.AddItem(1, "Tila", 3, "Calma los nervios");
        _tool.Game = GameSession.Start(_memory, _rom, _speech, new FakeTouchScreen(), "C", "es");
    }

    [Test]
    public void TheStartMenusBagIsHeard()
    {
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.EqualTo(1));
    }

    [Test]
    public void NoBagWithAnotherMode()
    {
        _bag.Tamper = memory => memory.Write(BagGame.ContextAddress + 0x65, 1);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [TestCase(0x18u, TestName = "NoBagWhenTheArgumentsPointElsewhere")]
    [TestCase(0x1Cu, TestName = "NoBagWhenTheDataPointsElsewhere")]
    public void NoBagWhenTheManagerPointsElsewhere(uint offset)
    {
        _bag.Tamper = memory => memory.WriteUInt32(BagGame.ManagerAddress + offset, 0x02199F00);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void NoBagWithThePocketsNumberOutOfRange()
    {
        // The Bag is on the pocket of index 1, whose number is at 8 of its 12 bytes, from 0x04.
        _bag.Tamper = memory => memory.Write(BagGame.ContextAddress + 0x04 + 12 + 8, 8);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void NoListWhileItsOptionsArentTheControllers()
    {
        _bag.Tamper = memory => memory.WriteUInt32(BagGame.ListAddress, 0x02199F00);
        _bag.Appear(1, selected: null);

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void APageOnScreenUnderAnItemsMessageIsRepeatedWithT()
    {
        _bag.Appear(1, selected: null);
        _bag.PressA();
        _textBoxes.StartPage(TextBoxGame.Page("No tendría ningún efecto"), written: 1);

        _tool.Game!.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard("No tendría ningún efecto"), Is.EqualTo(2));
    }

    [Test]
    public void TSaysTheMemoryCantBeReadWhenTheDescriptionCant()
    {
        _bag.Appear(1, selected: null);
        _rom.Readable = false;

        _tool.Game!.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said.Last().Text, Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
