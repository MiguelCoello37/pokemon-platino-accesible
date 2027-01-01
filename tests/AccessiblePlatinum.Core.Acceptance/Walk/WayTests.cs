using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the ground and the memory may hold that the scenarios don't show (plan core/st-43, section 5).</summary>
public sealed partial class WayTests
{
    // The terrain a test draws with "x": behaviours of include/constants/field/map_tile_behaviors.h.
    private const ushort BlockNorthward = 0x32;
    private const ushort BlockSouthward = 0x33;
    private const ushort BridgeOverWater = 0x73;
    private const ushort BikeBridge = 0x76;
    private const ushort BikeBridgeOverWater = 0x78;
    private const ushort BridgeEnd = 0x70;

    private const string Corridor = "#D#\n#.#\n#x#\n#@#";

    // A bridge "x" between its two ends.
    private const string Bridge = "#D#\n#E#\n#x#\n#E#\n#@#";

    // Two places side by side: the Poké Mart is the nearer from the start, the Pokémon Center after 3 steps right.
    private const string TwoPlaces = "M....D\n......\n.@....";

    // A tree to cut (generated/object_events_gfx.txt): it stands on its tile and J, K and L don't go through it.
    private const int Tree = 86;

    private ToolSession _tool = null!;
    private PlacesGame _places = null!;
    private DrawnMap _map = null!;
    private SaveData _save = null!;

    [SetUp]
    public void StartTheTool()
    {
        _tool = ToolSession.WithNewFakes();
        var memory = _tool.Memory;
        _places = new PlacesGame(memory, new GameFrames(memory, _tool), new FieldSystem(memory), _save = new SaveData(memory));
        _map = new DrawnMap(_places, _tool.Rom);
        _tool.Start();
    }

    [TestCase(BridgeOverWater, "No hay camino", TestName = "Under a bridge over water there is water")]
    [TestCase(BikeBridgeOverWater, "No hay camino", TestName = "Under a bike bridge over water there is water")]
    [TestCase(BikeBridge, "3 arriba", TestName = "A bike bridge is passed under")]
    [TestCase(BlockSouthward, "No hay camino", TestName = "A one-direction tile isn't entered from its closed side")]
    [TestCase(BlockNorthward, "No hay camino", TestName = "A one-direction tile isn't left through its closed side")]
    public void TheTileInTheMiddleOfACorridor(int terrain, string heard)
    {
        Show(Corridor, new Dictionary<char, ushort> { ['x'] = (ushort)terrain });

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [TestCase(BridgeOverWater, "4 arriba", TestName = "A bridge over water is crossed from its end")]
    [TestCase(BikeBridge, "No hay camino", TestName = "A bike bridge isn't walked on")]
    public void TheMiddleOfABridge(int terrain, string heard)
    {
        Show(Bridge, new Dictionary<char, ushort> { ['x'] = (ushort)terrain, ['E'] = BridgeEnd });

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    // Up on a bike bridge between its two ends, ridden up; "x" is one of the four of each kind.
    [TestCase(0x76, "4 arriba", TestName = "On the bike, a bike bridge up and down is ridden along")]
    [TestCase(0x77, "4 arriba", TestName = "On the bike, a bike bridge up and down over grass is ridden along")]
    [TestCase(0x78, "4 arriba", TestName = "On the bike, a bike bridge up and down over water is ridden along")]
    [TestCase(0x79, "4 arriba", TestName = "On the bike, a bike bridge up and down over sand is ridden along")]
    [TestCase(0x7A, "No hay camino", TestName = "On the bike, a sideways bike bridge isn't crossed upwards")]
    [TestCase(0x7D, "No hay camino", TestName = "On the bike, a sideways bike bridge over sand isn't crossed upwards")]
    public void OnTheBikeTheMiddleOfABridge(int terrain, string heard)
    {
        Show(Bridge, new Dictionary<char, ushort> { ['x'] = (ushort)terrain, ['E'] = BridgeEnd });
        RideTheBike();

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [TestCase(0x7A, "4 a la derecha", TestName = "On the bike, a sideways bike bridge is ridden along")]
    [TestCase(0x7D, "4 a la derecha", TestName = "On the bike, a sideways bike bridge over sand is ridden along")]
    [TestCase(0x76, "No hay camino", TestName = "On the bike, a bike bridge up and down isn't crossed sideways")]
    [TestCase(0x79, "No hay camino", TestName = "On the bike, a bike bridge up and down over sand isn't crossed sideways")]
    public void OnTheBikeTheMiddleOfASidewaysBridge(int terrain, string heard)
    {
        Show("@ExED", new Dictionary<char, ushort> { ['x'] = (ushort)terrain, ['E'] = BridgeEnd });
        RideTheBike();

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [TestCase(BikeBridge, "3 arriba", TestName = "On the bike, a bike bridge is passed under")]
    [TestCase(BikeBridgeOverWater, "No hay camino", TestName = "On the bike, under a bike bridge over water there is water")]
    public void OnTheBikeUnderABridge(int terrain, string heard)
    {
        Show(Corridor, new Dictionary<char, ushort> { ['x'] = (ushort)terrain });
        RideTheBike();

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    // Very tall grass; deep, deeper, deepest and shallow snow; the muds; under a bridge over snow.
    private static readonly int[] StopsTheBike = { 0x03, 0xA1, 0xA2, 0xA3, 0xA8, 0xA4, 0xA5, 0xA6, 0xA7, 0x75 };

    [TestCaseSource(nameof(StopsTheBike))]
    public void WhatTheBikeCantEnterIsAWallOnlyOnTheBike(int terrain)
    {
        Show(Corridor, new Dictionary<char, ushort> { ['x'] = (ushort)terrain });

        Assert.That(PressG(), Is.EqualTo("3 arriba"), "on foot");
        RideTheBike();
        Assert.That(PressG(), Is.EqualTo("No hay camino"), "on the bike");
    }

    [TestCaseSource(nameof(StopsTheBike))]
    public void TheBikeGoesRoundWhatItCantEnter(int terrain)
    {
        Show("D..\nx#.\n@..", new Dictionary<char, ushort> { ['x'] = (ushort)terrain });
        RideTheBike();

        Assert.That(PressG(), Is.EqualTo("2 a la derecha, 2 arriba, 2 a la izquierda"), "on the bike");
    }

    [TestCaseSource(nameof(StopsTheBike))]
    public void OnTheBikeTheWayDoesntEndOnWhatTheBikeCantEnter(int terrain)
    {
        _map.Show("C\n.\n@", GameDoors.Maps["SNOWPOINT_CITY"].Number, (0, 0), (351, 238), new Dictionary<char, ushort> { ['C'] = (ushort)terrain });
        Assert.That(PressG(), Is.EqualTo("2 arriba"), "on foot");
        RideTheBike();

        Assert.That(PressG(), Is.EqualTo("No hay camino"), "on the bike");
    }

    [Test]
    public void OnTheBikeTheWayEndsOnTheTileOfAnAccessTheBikeCanEnter()
    {
        // Twinleaf Town's access, 110 to 113: its tile in front of the player is snow, the one beside it isn't.
        _map.Show("xC\n..\n@.", GameDoors.Maps["TWINLEAF_TOWN"].Number, (1, 0), (111, 863), new Dictionary<char, ushort> { ['x'] = 0xA1 }, standing: (110, 865));
        Assert.That(PressG(), Is.EqualTo("2 arriba"), "on foot");
        RideTheBike();

        Assert.That(PressG(), Is.EqualTo("1 a la derecha, 2 arriba"), "on the bike");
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
        Show(TwoPlaces);
        _tool.Rom.Readable = false;

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));

        _tool.Rom.Readable = true;
        WalkRight(3);
        Assert.That(Press(Shortcut.SelectedPlace), Does.StartWith("Centro Pokémon, "));
    }

    [Test]
    public void WhatGSelectsStaysSelected()
    {
        Show(TwoPlaces);
        PressG();
        WalkRight(3);

        Assert.That(Press(Shortcut.SelectedPlace), Does.Not.StartWith("Centro Pokémon, "));
    }

    // The door is drawn as open floor, so only its being a door keeps the way off it.
    [Test]
    public void TheWayNeverStepsOnADoorItDoesntGoTo()
    {
        Show("#D#\n#d#\n#@#", new Dictionary<char, ushort> { ['d'] = 0 });
        Press(Shortcut.SelectedPlace);
        Press(Shortcut.NextPlace);

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    // Beside the counter, facing along it, the player would not be talking to the nurse.
    [Test]
    public void ACounterIsOnlyAnEndTowardsThePersonBehindIt()
    {
        Show("#N#\n@=#\n..#");

        Assert.That(PressG(), Is.EqualTo("1 abajo, 1 a la derecha, 1 arriba"));
    }

    [Test]
    public void TheWayToAPokeBallEndsWithThePressTowardsIt()
    {
        Show("B\n.\n.\n@");

        Assert.That(PressG(), Is.EqualTo("3 arriba"));
    }

    [Test]
    public void WhatStandsOnTheMapBlocksOnlyWhileItIsThere()
    {
        Show("D\n.\n@");
        var tree = _places.AddObject(Tree, 170, 859, facing: 1);
        // The tree is a point too, and the nearest: the door behind it is the second.
        _tool.Press(Shortcut.NextPlace, held: false);
        _tool.Press(Shortcut.NextPlace, held: false);

        Assert.That(PressG(), Is.EqualTo("No hay camino"));

        _places.WalkObject(tree, 1, 0);
        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    // An obstacle is a point like any other, so G leads to it (ST-37, kept by the user).
    [Test]
    public void GSaysTheWayToAnObstacle()
    {
        Show(".\n.\n@");
        _places.AddObject(Tree, 170, 858, facing: 1);

        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    [Test]
    public void WhatTheGameDoesntShowIsWalkedThrough()
    {
        Show("D\n.\n@");
        _places.AddObject(Tree, 170, 859, facing: 1, shown: false);

        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    [Test]
    public void HoldingGSaysTheWayOnce()
    {
        Show("D\n.\n@");
        PressG();
        var said = _tool.Speech.Said.Count;

        _tool.Press(Shortcut.Way, held: true);

        Assert.That(_tool.Speech.Said.Count, Is.EqualTo(said));
    }

    [Test]
    public void AMatrixThatCantBeReadIsSaid()
    {
        Show("D\n.\n@");
        _places.SetMapMatrixReadable(false);

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [TestCase("#D#\n#H#\n#@#", 'H', 48, "No hay camino", TestName = "Surfing, a raised bridge beside water is a wall")]
    [TestCase("#D#\n#H#\n#@#", 'H', 16, "a tierra arriba, 1 arriba", TestName = "Surfing, a landing stage is gone ashore onto")]
    [TestCase("#D#\n#H#\n#@#", 'H', 27, "a tierra arriba, 1 arriba", TestName = "Surfing, a change of height of 19 is stepped")]
    [TestCase("#D#\n#H#\n#@#", 'H', 28, "No hay camino", TestName = "Surfing, a change of height of 20 is a collision")]
    [TestCase("#D#\n#.#\n#@#", '.', 48, "No hay camino", TestName = "Surfing, a cliff above the water is a wall")]
    [TestCase("D\n~\n@", '~', null, "1 arriba, a tierra arriba", TestName = "Surfing, water with no height is at height 0")]
    public void SurfingAmongHeights(string drawing, char character, int? height, string heard)
    {
        Show(drawing, new Dictionary<char, ushort> { ['H'] = DrawnMap.LandingStage });
        _map.Heights[character] = height;
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [Test]
    public void SurfingABlockedWaterTileIsAWall()
    {
        Show("#D#\n#x#\n#@#", new Dictionary<char, ushort> { ['x'] = 0x8015 });
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [TestCase("D\nF\n@", TestName = "A waterfall isn't gone up")]
    [TestCase("@\nF\nD", TestName = "A waterfall isn't gone down")]
    public void SurfingAtAWaterfall(string drawing)
    {
        Show(drawing);
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void SurfingAConnectionOnTheShoreIsGoneAshoreOnto()
    {
        _map.Show("C\n~\n@", GameDoors.Maps["TWINLEAF_TOWN"].Number, (0, 0), (113, 863));
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo("1 arriba, a tierra arriba"));
    }

    [Test]
    public void SurfingTheWayToAPokeBallOnTheShoreEndsWithThePressTowardsIt()
    {
        Show("B\n~\n@");
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo("2 arriba"));
    }

    // The only water round the wall is in the cell below the player's (the cells meet between z 863 and 864).
    [TestCase(false, "4 abajo, 2 a la derecha, 3 arriba, a tierra arriba", TestName = "Surfing, water of the map's other cell is crossed")]
    [TestCase(true, "No hay camino", TestName = "Surfing, the way doesn't go into another map's water")]
    public void SurfingBesideAnotherMap(bool another, string heard)
    {
        Show("@#D\n~#~\n~#~\n~#~\n~~~");
        _map.PutThePlayerSurfing();
        if (another)
        {
            _places.SetCellMap(5, 27, GameDoors.Maps["TWINLEAF_TOWN"].Number);
        }

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [Test]
    public void OnFootTheWayStillDoesntGoOverTheWater()
    {
        Show("D\n~\n.\n@");

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void SurfingHeightsThatCantBeReadAreSaid()
    {
        _map.Show("D\n~\n@", GameDoors.Maps["LAKE_VERITY"].Number, (0, 2), (170, 860), ground: land =>
        {
            var spoiled = (byte[])land.Clone();
            // The heights come after the 0x10 of the header and the 2 KiB of terrain; the first byte is of their magic.
            if (spoiled.Length > 0x10 + 2048)
            {
                spoiled[0x10 + 2048] = 0;
            }

            return spoiled;
        });
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [TestCase(Shortcut.Way)]
    [TestCase(Shortcut.Walk)]
    public void HowThePlayerMovesThatCantBeReadIsSaid(Shortcut shortcut)
    {
        Show("D\n.\n@");
        _places.ForgetTheAvatarState();

        Assert.That(Press(shortcut), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    [Test]
    public void AnEggThatKnowsSurfDoesntLetThePlayerSurf()
    {
        CanSurf("#D#\n#~#\n#@#");
        _save.SetTeam(SaveData.Egg(57));

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [Test]
    public void AFaintedPokemonThatKnowsSurfLetsThePlayerSurf()
    {
        CanSurf("#D#\n#~#\n#@#");
        _save.SetTeam(SaveData.Fainted(57));

        Assert.That(PressG(), Is.EqualTo("surfea arriba, a tierra arriba"));
    }

    [TestCase("the badge")]
    [TestCase("the partner flag")]
    [TestCase("the team")]
    public void WhatLetsThePlayerSurfThatCantBeReadIsSaid(string unreadable)
    {
        CanSurf("#D#\n#~#\n#@#");
        Action forget = unreadable switch
        {
            "the badge" => _save.ForgetTheBadges,
            "the partner flag" => _save.ForgetThePartnerFlag,
            _ => _save.ForgetTheTeam,
        };
        forget();

        Assert.That(PressG(), Is.EqualTo(Messages.Text(MessageId.MemoryUnreadable, "es")));
    }

    // The player on the tile, not up on a bridge: a landing stage, and under a bike bridge.
    [TestCase(DrawnMap.LandingStage, TestName = "The way goes into the water from a landing stage")]
    [TestCase(BikeBridge, TestName = "The way goes into the water from under a bridge")]
    public void TheWayGoesIntoTheWaterFrom(int standingOn)
    {
        CanSurf("#D#\n#~#\n#@#", new Dictionary<char, ushort> { ['@'] = (ushort)standingOn });

        Assert.That(PressG(), Is.EqualTo("surfea arriba, a tierra arriba"));
    }

    [Test]
    public void FromUpOnABridgeNextToTheWaterTheWayDoesntGoIn()
    {
        CanSurf("#D#\n#~#\n#A#");

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [TestCase('x', TestName = "A rock in the sea isn't gone into")]
    [TestCase('F', TestName = "A waterfall isn't gone into from land")]
    public void WhatIsNotGoneInto(char tile)
    {
        CanSurf($"#D#\n#{tile}#\n#@#", new Dictionary<char, ushort> { ['x'] = 0x8015 });

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    [TestCase(false, "1 arriba", TestName = "A connection over water is one plain step for who can't surf")]
    [TestCase(true, "surfea arriba", TestName = "A connection over water is surfed into")]
    public void AConnectionThatIsWaterFromLand(bool canSurf, string heard)
    {
        _map.Show("C\n@", GameDoors.Maps["TWINLEAF_TOWN"].Number, (0, 0), (113, 863), new Dictionary<char, ushort> { ['C'] = 0x10 });
        if (canSurf)
        {
            _save.LetThePlayerSurf();
            _map.DrawTheWaterToSurfOn();
            _map.FloodTheConnection();
        }

        Assert.That(PressG(), Is.EqualTo(heard));
    }

    [Test]
    public void SurfingWithoutTheMoveTheWayDoesntGoBackIntoTheWater()
    {
        Show("D\n~\n.\n@");
        _map.PutThePlayerSurfing();

        Assert.That(PressG(), Is.EqualTo("No hay camino"));
    }

    // The way goes down into the cell below, of another map, and back up, all by land.
    [TestCase(false)]
    [TestCase(true)]
    public void AWayByLandThroughAnotherMapsCellIsTheSameAbleToSurfOrNot(bool canSurf)
    {
        Show("@#D\n.#.\n.#.\n.#.\n...");
        if (canSurf)
        {
            _save.LetThePlayerSurf();
            _map.DrawTheWaterToSurfOn();
        }

        _places.SetCellMap(5, 27, GameDoors.Maps["TWINLEAF_TOWN"].Number);

        Assert.That(PressG(), Is.EqualTo("4 abajo, 2 a la derecha, 4 arriba"));
    }

    private void RideTheBike() => _places.AvatarState = RiddenBike.Riding;

    private void CanSurf(string drawing, IReadOnlyDictionary<char, ushort>? extra = null)
    {
        Show(drawing, extra);
        _save.LetThePlayerSurf();
        _map.DrawTheWaterToSurfOn();
    }

    private void Show(string drawing, IReadOnlyDictionary<char, ushort>? extra = null, int playerZ = 860)
    {
        var rows = drawing.Split('\n').ToList();
        var row = rows.FindIndex(each => each.Contains('@') || each.Contains('A'));
        _map.Show(drawing, GameDoors.Maps["LAKE_VERITY"].Number, (rows[row].IndexOfAny(new[] { '@', 'A' }), row), (170, playerZ), extra);
    }

    private string PressG() => Press(Shortcut.Way);

    private string Press(Shortcut shortcut)
    {
        _tool.Press(shortcut, held: false);
        return _tool.Speech.Said.Last().Text;
    }

    private void WalkRight(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _places.Step(1, 0);
        }
    }
}
