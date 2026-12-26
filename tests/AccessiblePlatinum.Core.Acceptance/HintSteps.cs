using System.Linq;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The steps of V, for every gym with a hint.</summary>
[Binding]
public sealed class HintSteps
{
    private const int MostHints = 30;

    private readonly PlacesGame _places;
    private readonly PlacesSteps _placesSteps;
    private readonly ToolSession _tool;
    private readonly IObjectContainer _container;

    public HintSteps(PlacesGame places, PlacesSteps placesSteps, ToolSession tool, IObjectContainer container)
    {
        _places = places;
        _placesSteps = placesSteps;
        _tool = tool;
        _container = container;
    }

    [Given("the player has pressed V")]
    [When("the player presses V")]
    public void WhenThePlayerPressesV() => _placesSteps.Press("V", held: false);

    [When("the player follows each hint until the way to the Leader is open")]
    public void WhenThePlayerFollowsEachHint()
    {
        // Resolved only now: each gym's fake takes over the walk when it is made.
        IHintFollower gym = _places.Map == PastoriaGymGame.Map
            ? _container.Resolve<PastoriaHintSteps>()
            : _container.Resolve<VeilstoneGymSteps>();
        var followed = 0;
        for (WhenThePlayerPressesV(); !IsOpen(Heard); WhenThePlayerPressesV())
        {
            Assert.That(followed++, Is.LessThan(MostHints), "the hints don't open the way");
            gym.Follow(Heard);
        }
    }

    private static bool IsOpen(string heard) =>
        heard is "El camino a la líder está abierto" or "El camino al líder está abierto";

    private string Heard => _tool.Speech.Said.Count == 0 ? string.Empty : _tool.Speech.Said.Last().Text;
}
