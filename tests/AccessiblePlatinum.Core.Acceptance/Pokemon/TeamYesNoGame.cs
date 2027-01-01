namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The team screen's Yes/No as one of the menus the shared steps move through.</summary>
public sealed class TeamYesNoGame : IMenuGame
{
    private readonly TeamGame _team;

    public TeamYesNoGame(TeamGame team) => _team = team;

    public bool IsOnScreen => _team.IsAsking;

    public string? Selected => _team.SelectedAnswer;

    public void Appear(string? selected, bool keepPage) =>
        _team.OpenYesNo(new[] { "Vale", "Paso" }, MenuAppearance.RequireOption(selected, keepPage, "team screen's Yes/No"));

    public void Press(ushort button, string selected) => _team.PressInAnswer(button, selected);

    public void Close(ushort button) => _team.EmptyTheAnswerWindow(button);
}
