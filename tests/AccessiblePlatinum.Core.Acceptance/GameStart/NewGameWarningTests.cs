using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

public sealed class NewGameWarningTests
{
    [TestCase("Uno: pulsa A|Dos: pulsa B.", "Uno: pulsa A. Dos: pulsa B.", TestName = "AStopIsAddedWhereOneIsMissing")]
    [TestCase("Uno.|Dos", "Uno. Dos", TestName = "NoStopIsAddedAfterOne")]
    [TestCase("Una frase que|sigue", "Una frase que sigue", TestName = "ALineThatGoesOnTakesNoStop")]
    [TestCase("¡Ojo!||Ya está", "¡Ojo! Ya está", TestName = "AnEmptyLineSaysNothing")]
    [TestCase("Usa + Control y A+B", "Usa Control y A+B", TestName = "OnlyTheFirstPlusIsLeftOut")]
    public void TheWarningIsReadyToSay(string lines, string spoken)
    {
        var characters = TextBoxGame.Page(lines.Split('|')).ToArray();

        Assert.That(NewGameWarning.Speech(characters), Is.EqualTo(spoken));
    }
}
