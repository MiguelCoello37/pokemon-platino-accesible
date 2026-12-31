using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the game may hold that the scenarios don't show: a shop of another kind, or a price that can't be read.</summary>
public sealed class ShopTests
{
    private const string Opening = "Tienes 3000 pokédólares. Tila, 200 pokédólares, 1 de 2";
    private const string Money = "Tienes 3000 pokédólares";
    private const string Description = "Calma los nervios";
    private const string Unreadable = "No puedo leer la memoria del juego";

    private FakeRom _rom = null!;
    private FakeSpeech _speech = null!;
    private ToolSession _tool = null!;
    private ShopGame _shop = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        _rom = _tool.Rom;
        _speech = _tool.Speech;
        var frames = new GameFrames(_tool.Memory, _tool);
        _shop = new ShopGame(_tool.Memory, _rom, new TextBoxGame(_tool.Memory, frames), frames);
        _shop.Money = 3000;
        _shop.AddItem("Tila", 200, Description);
        _tool.Start();
    }

    // The kind of mart, the state, the window's BgConfig and the ShopMenu's.
    [TestCase(0x245u, 1, TestName = "NoShopWithAnotherKindOfMart")]
    [TestCase(0x233u, 21, TestName = "NoShopWithAStateItDoesntHave")]
    [TestCase(0x233u, 3, TestName = "NoListWhileTheCameraMoves")]
    [TestCase(0x000u, 1, TestName = "NoShopWithAnotherBgConfig")]
    public void NoShopWhenTheMemoryDiffers(uint offset, int value)
    {
        _shop.Tamper = memory => memory.Write(_shop.ShopAddress + offset, (byte)value);
        _shop.ShowList("Tila");

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void NoListWithAnotherNumberOfItems()
    {
        _shop.Tamper = memory => memory.Write(_shop.ShopAddress + 0x230, 9);
        _shop.ShowList("Tila");

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void NoListDrawnInAnotherWindow()
    {
        _shop.Tamper = memory => memory.WriteUInt32(_shop.ListAddress + 0x0C, 0x02199F00);
        _shop.ShowList("Tila");

        Assert.That(Heard(Opening), Is.Zero);
    }

    [Test]
    public void BackFromBuyingTheEntryIsHeardWithoutTheMoney()
    {
        _shop.ShowList("Tila");
        _shop.ChooseToBuy();

        _shop.ShowList("Tila");

        Assert.That(_speech.Said.Last().Text, Is.EqualTo("Tila, 200 pokédólares, 1 de 2"));
        Assert.That(Heard(Opening), Is.EqualTo(1));
    }

    // Items 113 to 134 have no data in the cartridge.
    [Test]
    public void AnItemWithNoDataHasNoPrice()
    {
        _shop.ClearItems();
        _shop.AddItemNumbered(120, "Fósil", 200);

        _shop.ShowList("Fósil");

        Assert.That(Heard("Tienes 3000 pokédólares. " + Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void APriceThatCantBeReadIsSaidSo()
    {
        _rom.CutAt = 0x40;
        _shop.ShowList("Tila");

        Assert.That(Heard("Tienes 3000 pokédólares. " + Unreadable), Is.EqualTo(1));
    }

    [Test]
    public void TSaysNothingOnTheEntryThatLeaves()
    {
        _shop.ShowList("Tila");
        _shop.PressToTheLeaveEntry(Pad.Down, "Salir");
        var said = _speech.Said.Count;

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [TestCase(Pad.Left)]
    [TestCase(Pad.Right)]
    public void LeftAndRightOnTheFirstAndTheLastEntrySayNothing(ushort button)
    {
        _shop.ShowList("Tila");
        var onTheFirst = _speech.Said.Count;
        _shop.PressInListAndStay(button);
        var afterTheFirst = _speech.Said.Count;
        _shop.PressToTheLeaveEntry(Pad.Down, "Salir");
        var onTheLast = _speech.Said.Count;

        _shop.PressInListAndStay(button);

        Assert.That(afterTheFirst, Is.EqualTo(onTheFirst));
        Assert.That(_speech.Said, Has.Count.EqualTo(onTheLast));
    }

    [Test]
    public void NInterruptsWhatIsBeingSpoken()
    {
        _shop.ShowList("Tila");

        _tool.Press(Shortcut.Money, held: false);

        Assert.That(_speech.Said.Last(), Is.EqualTo((Money, true)));
    }

    [Test]
    public void NSaysNothingWalking()
    {
        var said = _speech.Said.Count;

        _tool.Press(Shortcut.Money, held: false);

        Assert.That(_speech.Said, Has.Count.EqualTo(said));
    }

    [Test]
    public void TSaysNothingOfAListThatClosed()
    {
        _shop.ShowList("Tila");
        _shop.CloseList();

        _tool.Press(Shortcut.RepeatPage, held: false);

        Assert.That(Heard(Description), Is.Zero);
    }

    [Test]
    public void TheNewMessagesInEnglish()
    {
        Assert.That(Messages.Text(MessageId.Money, "en", 3000), Is.EqualTo("You have 3000 Pokédollars"));
        Assert.That(Messages.Text(MessageId.ItemOnSale, "en", "Potion", 300), Is.EqualTo("Potion, 300 Pokédollars"));
    }

    private int Heard(string text) => _speech.Said.Count(said => said.Text == text);
}
