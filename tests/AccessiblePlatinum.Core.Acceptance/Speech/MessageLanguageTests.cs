using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Pure logic: which language the messages are said in, with the ROM's and the display's both in play.</summary>
public sealed class MessageLanguageTests
{
    [TestCase("es", "en", "es", TestName = "TheROMsLanguageWhenItHasATranslation")]
    [TestCase("fr", "es", "es", TestName = "TheDisplayLanguageWhenTheROMsHasNoTranslation")]
    [TestCase("fr", "de", "en", TestName = "EnglishWhenNeitherHasATranslation")]
    [TestCase(null, "es", "es", TestName = "TheDisplayLanguageWhenThereIsNoROMLanguage")]
    [TestCase(null, "de", "en", TestName = "EnglishWhenThereIsNoROMLanguageAndNoTranslation")]
    public void TheMessagesAreSaidIn(string? romLanguage, string displayLanguage, string expected) =>
        Assert.That(MessageLanguage.Choose(romLanguage, displayLanguage), Is.EqualTo(expected));
}
