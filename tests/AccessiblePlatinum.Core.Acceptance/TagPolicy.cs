using System;
using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Which tagged scenarios the default run skips, and why.</summary>
public static class TagPolicy
{
    public const string PendingTag = "pending";
    public const string DeprecatedTag = "deprecated";
    public const string EndToEndTag = "e2e";
    public const string EndToEndVariable = "ACCESSIBLE_PLATINUM_E2E";
    public const string RunPendingVariable = "ACCESSIBLE_PLATINUM_RUN_PENDING";

    /// <summary>The reason to skip a scenario with these tags, or null to run it.</summary>
    public static string? SkipReason(IEnumerable<string> tags, Func<string, string?> environment)
    {
        var tagged = new HashSet<string>(tags, StringComparer.OrdinalIgnoreCase);
        if (tagged.Contains(DeprecatedTag))
        {
            return "deprecated: a later story removed it";
        }

        if (tagged.Contains(PendingTag) && environment(RunPendingVariable) != "1")
        {
            return "pending: not implemented yet";
        }

        if (tagged.Contains(EndToEndTag) && environment(EndToEndVariable) != "1")
        {
            return $"e2e: runs only with {EndToEndVariable}=1";
        }

        return null;
    }
}
