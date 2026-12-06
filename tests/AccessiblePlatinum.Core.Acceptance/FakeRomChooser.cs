using System.Collections.Generic;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>A player who chooses a given ROM, or cancels; records each prompt.</summary>
public sealed class FakeRomChooser : IRomChooser
{
    public string? Choice { get; set; } = "Platino.nds";

    public List<string> Prompts { get; } = new();

    public string? ChooseRom(string prompt)
    {
        Prompts.Add(prompt);
        return Choice;
    }
}
