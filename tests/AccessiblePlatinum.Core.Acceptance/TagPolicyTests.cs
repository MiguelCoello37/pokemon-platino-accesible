using System.Collections.Generic;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

// ST-01: AC 4, 5
[TestFixture]
public sealed class TagPolicyTests
{
    private static string? NoVariables(string name) => null;

    private static string? With(string name, string value, string asked) => asked == name ? value : null;

    [Test]
    public void A_pending_scenario_is_skipped() =>
        Assert.That(TagPolicy.SkipReason(new[] { "pending" }, NoVariables), Is.Not.Null);

    [Test]
    public void A_pending_scenario_runs_when_pending_runs_are_asked_for() =>
        Assert.That(TagPolicy.SkipReason(new[] { "pending" }, n => With(TagPolicy.RunPendingVariable, "1", n)), Is.Null);

    [Test]
    public void An_e2e_scenario_is_skipped_by_default() =>
        Assert.That(TagPolicy.SkipReason(new[] { "e2e" }, NoVariables), Is.Not.Null);

    [Test]
    public void An_e2e_scenario_is_skipped_with_another_value() =>
        Assert.That(TagPolicy.SkipReason(new[] { "e2e" }, n => With(TagPolicy.EndToEndVariable, "0", n)), Is.Not.Null);

    [Test]
    public void An_e2e_scenario_runs_when_e2e_runs_are_asked_for() =>
        Assert.That(TagPolicy.SkipReason(new[] { "e2e" }, n => With(TagPolicy.EndToEndVariable, "1", n)), Is.Null);

    [Test]
    public void A_pending_e2e_scenario_is_skipped_even_in_an_e2e_run() =>
        Assert.That(TagPolicy.SkipReason(new[] { "e2e", "pending" }, n => With(TagPolicy.EndToEndVariable, "1", n)), Is.Not.Null);

    [Test]
    public void An_untagged_scenario_runs() =>
        Assert.That(TagPolicy.SkipReason(new List<string>(), NoVariables), Is.Null);

    [Test]
    public void Another_tag_doesnt_skip() =>
        Assert.That(TagPolicy.SkipReason(new[] { "smoke" }, NoVariables), Is.Null);
}
