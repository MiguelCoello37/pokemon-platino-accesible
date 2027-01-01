using System.Linq;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

[Binding]
public sealed class PartyGaugeSteps
{
    private readonly PartyGaugeGame _game;

    public PartyGaugeSteps(PartyGaugeGame game)
    {
        _game = game;
    }

    [Given("a battle against a trainer has started")]
    public void GivenABattleAgainstATrainerHasStarted() => _game.StartABattleAgainstATrainer();

    [Given("the game has shown the party gauges:")]
    [When("the game shows the party gauges:")]
    public void WhenTheGameShowsThePartyGauges(DataTable gauges) =>
        _game.Show(gauges.Rows.Select(row => new PartyGaugeGame.Gauge(
            row["side"] == "player" ? PartyGaugeGame.Player : PartyGaugeGame.Trainer,
            int.Parse(row["healthy"]),
            int.Parse(row["status condition"]),
            int.Parse(row["fainted"]),
            int.Parse(row["empty"]))).ToArray());
}
