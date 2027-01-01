using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

public sealed class GameTextTests
{
    private static string Say(params ushort[] characters) => GameText.Speech(characters, 0, characters.Length);

    [TestCase((ushort)0x0121, "0")]
    [TestCase((ushort)0x012A, "9")]
    [TestCase((ushort)0x012B, "A")]
    [TestCase((ushort)0x0144, "Z")]
    [TestCase((ushort)0x0145, "a")]
    [TestCase((ushort)0x015E, "z")]
    [TestCase((ushort)0x015F, "À")]
    [TestCase((ushort)0x0170, "Ñ")]
    [TestCase((ushort)0x0188, "é")]
    [TestCase((ushort)0x0190, "ñ")]
    [TestCase((ushort)0x019E, "ÿ")]
    [TestCase((ushort)0x01A3, "ª")]
    [TestCase((ushort)0x01A4, "º")]
    [TestCase((ushort)0x01A9, "¡")]
    [TestCase((ushort)0x01AA, "¿")]
    [TestCase((ushort)0x01AF, "…")]
    [TestCase((ushort)0x01B6, "„")]
    [TestCase((ushort)0x01B9, "(")]
    [TestCase((ushort)0x01C5, ";")]
    [TestCase((ushort)0x01D0, "@")]
    [TestCase((ushort)0x01D2, "%")]
    [TestCase((ushort)0x01E8, "°")]
    public void ASayableCharacterIsKept(ushort code, string spoken) => Assert.That(Say(code), Is.EqualTo(spoken));

    [TestCase((ushort)0x0176)] // ×
    [TestCase((ushort)0x0196)] // ÷
    [TestCase((ushort)0x01A8)] // $
    [TestCase((ushort)0x01D1)] // ♪
    [TestCase((ushort)0x01E9)] // _
    [TestCase((ushort)0x0003)] // a kana
    [TestCase((ushort)0x2000)]
    public void ACharacterSpeechCantSayIsLeftOut(ushort code) =>
        Assert.That(Say(0x0145, code, 0x0146), Is.EqualTo("ab"));

    [Test]
    public void LineBreaksAndEveryWidthOfSpaceAreOneSpace()
    {
        Assert.That(Say(0x0145, 0xE000, 0x0146, 0x01DE, 0x01E2, 0x0001, 0x0147), Is.EqualTo("a b c"));
    }

    [Test]
    public void TheEndsAreTrimmed()
    {
        Assert.That(Say(0x01DE, 0xE000, 0x0145, 0x01DE), Is.EqualTo("a"));
    }

    [Test]
    public void AFormatCodeIsLeftOutWholeWhateverItsParametersLookLike()
    {
        // Parameters that are letters, a stop and the text's terminator.
        Assert.That(Say(0x0145, 0xFFFE, 0x0201, 3, 0x0146, 0x25BC, 0xFFFF, 0x0147), Is.EqualTo("ac"));
    }

    [Test]
    public void OnlyTheRequestedRangeIsSpoken()
    {
        var text = new ushort[] { 0x0145, 0x0146, 0x0147, 0x0148 };

        Assert.That(GameText.Speech(text, 1, 3), Is.EqualTo("bc"));
    }

    [Test]
    public void ASymbolOnlyPageSaysNothing()
    {
        Assert.That(Say(0x01D1), Is.Empty);
    }
}
