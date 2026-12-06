using System;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class TagHooks
{
    [BeforeScenario(Order = 0)]
    public static void SkipByTag(ScenarioContext scenario)
    {
        var reason = TagPolicy.SkipReason(scenario.ScenarioInfo.CombinedTags, Environment.GetEnvironmentVariable);
        if (reason is not null)
        {
            Assert.Ignore(reason);
        }
    }
}
