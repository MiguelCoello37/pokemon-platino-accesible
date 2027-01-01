using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class ActionsMenuSteps
{
    private readonly ActionsMenuGame _actionsMenu;

    public ActionsMenuSteps(ActionsMenuGame actionsMenu) => _actionsMenu = actionsMenu;

    [Given("the actions menu has these options:")]
    public void GivenTheActionsMenuHasTheseOptions(DataTable options)
    {
        foreach (var row in options.Rows)
        {
            _actionsMenu.SetWord(row["place"], row["word"]);
        }
    }

    [Given("the actions menu shows {string} in {string}")]
    public void GivenTheActionsMenuShows(string word, string place) => _actionsMenu.ShowInstead(place, word);
}
