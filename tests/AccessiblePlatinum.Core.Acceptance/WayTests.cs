using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the ground and the memory may hold that the scenarios don't show (plan core/st-43, section 5).</summary>
public sealed class WayTests
{
    // The terrain a test draws with "x": behaviours of include/constants/field/map_tile_behaviors.h.
    private const ushort BlockNorthward = 0x32;
    private const ushort BlockSouthward = 0x33;
    private const ushort BridgeOverWater = 0x73;
    private const ushort BikeBridge = 0x76;

    private const string Corridor = "#D#\n#.#\n#x#\n#@#";

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private DrawnMap _map = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        var memory = _tool.Memory;
        _places = new PlacesGame(memory, new GameFrames(memory, _tool), new FieldSystem(memory), new SaveData(memory));
        _map = new DrawnMap(_places, _tool.Rom);
        _tool.Start();
    }

    [TestCase(BridgeOverWater, "3 arriba")]
    [TestCase(BikeBridge, "No hay camino")]
    [TestCase(BlockSouthward, "No hay camino", TestName = "A one-direction tile isn't entered from its closed side")]
    [TestCase(BlockNorthward, "No hay camino", TestName = "A one-direction tile isn't left through its closed side")]
    public void TheTileInTheMiddleOfACorridor(int terrain, string heard)
    {
        Show(Corridor, new Dictionary<char, ushort> { ['x'] = (ushort)terrain });

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [Test]
    public void ACellWithNoLandIsAWall()
    {
        // The door is in the cell above the player's, which then loses its land.
        Show("D\n.\n.\n@", extra: null, playerZ: 833);
        var cells = Enumerable.Repeat(0xFFFF, 30 * 30).ToArray();
        cells[(26 * 30) + 5] = 1;
        _places.SetMatrix(30, 30, cells);

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void IndoorsTheMatrixIsOneCellWide()
    {
        _map.Show("D\n.\n@", GameDoors.Maps["LAKE_VERITY"].Number, (0, 2), (5, 10), matrixSize: 1);

        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    // Twinleaf Town's access to Route 201 crosses the corridor to the door.
    [Test]
    public void TheWayNeverStepsOnAConnectionItDoesntGoTo()
    {
        _map.Show("#D#\n#.#\n#@#", GameDoors.Maps["TWINLEAF_TOWN"].Number, (1, 1), (111, 863));
        // The connection is the nearer of the two: L goes on to the door.
        _tool.Press(Shortcut.SelectedPlace, held: false);
        _tool.Press(Shortcut.NextPlace, held: false);
        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith("Centro Pokémon, "));

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void ACartridgeThatCantBeReadIsSaidAndNothingIsSelected()
    {
        Show("D\n.\n@");
        _tool.Rom.Readable = false;

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void AMatrixThatCantBeReadIsSaid()
    {
        Show("D\n.\n@");
        _places.SetMapMatrixReadable(false);

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    private void Show(string drawing, IReadOnlyDictionary<char, ushort>? extra = null, int playerZ = 860)
    {
        var rows = drawing.Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('@'));
        _map.Show(drawing, GameDoors.Maps["LAKE_VERITY"].Number, (rows[row].IndexOf('@'), row), (170, playerZ), extra);
    }

    private string PressG()
    {
        _tool.Press(Shortcut.Way, held: false);
        return _tool.Speech.Said.Last().Text;
    }
}
