using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>What is said of a selection: its data one by one, and the whole of it.</summary>
internal sealed record Spoken(IReadOnlyList<string> Data, string Whole);
