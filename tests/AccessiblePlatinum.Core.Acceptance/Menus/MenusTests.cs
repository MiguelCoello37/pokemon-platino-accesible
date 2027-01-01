using System.Linq;
using NUnit.Framework;
using Reqnroll.BoDi;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>A registration is two lines, the table and the pattern: they can't drift apart.</summary>
public sealed class MenusTests
{
    [Test]
    public void EveryRegisteredNameIsInThePatternAndEveryNameOfThePatternIsRegistered()
    {
        var tool = ToolSession.WithNewFakes();
        var container = new ObjectContainer();
        container.RegisterInstanceAs(tool);
        container.RegisterInstanceAs(tool.Memory);
        container.RegisterInstanceAs(tool.Rom);
        var menus = container.Resolve<Menus>();

        var inThePattern = Menus.Pattern.Trim('(', ')').Split('|');

        Assert.That(menus.Names, Is.EquivalentTo(inThePattern));
        Assert.That(inThePattern.Select(menus.Named), Has.All.Not.Null);
    }
}
