using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The steps of the Hearthome Gym's trainer rooms (tests/features/hearthome-gym.feature): the rooms with their red
/// doors as the game rewrites them when the player comes in, and the blue tile as the saved game keeps it. The rooms'
/// facts are the decompilation's (pret/pokeplatinum, commit 79f40c4: gym_features.c, persisted_map_features.h), so
/// the numbers are plain here, as for the other games of the acceptance suite.
/// </summary>
[Binding]
public sealed class HearthomeGymSteps
{
    private const int GymFeaturesId = 2;
    private const string RoomPattern = "first trainer room|second trainer room";
    private const string MarkPattern = "circle|square|triangle|sun|ring|moon|star|heart";
    private const string Prefix = @"^the player is in the (" + RoomPattern + @") of the Hearthome Gym, ";

    // Where the player stands in each room, away from every door and from the room's edges; and a tile far from them.
    private static readonly Dictionary<string, Room> Rooms = new()
    {
        ["first trainer room"] = new("HEARTHOME_CITY_GYM_TRAINER_ROOM_1", new[] { "circle", "square", "triangle" }, 0, (6, 6), (15, 10)),
        ["second trainer room"] = new("HEARTHOME_CITY_GYM_TRAINER_ROOM_2", new[] { "sun", "ring", "moon", "star", "heart" }, 3, (14, 12), (26, 22)),
    };

    private readonly PlacesGame _places;
    private readonly SaveData _save;
    private readonly PlacesSteps _placesSteps;
    private readonly DrawnMap _drawn;
    private readonly ToolSession _tool;
    private Room _room = Rooms["first trainer room"];
    private string _correct = "circle";

    public HearthomeGymSteps(PlacesGame places, SaveData save, PlacesSteps placesSteps, DrawnMap drawn, ToolSession tool)
    {
        _places = places;
        _save = save;
        _placesSteps = placesSteps;
        _drawn = drawn;
        _tool = tool;
    }

    [Given(Prefix + @"with the blue tile (" + PlacesSteps.Where + ") as the nearest place$")]
    public void GivenTheBlueTileIsTheNearest(string room, string where)
    {
        Enter(room);
        var (dx, dz) = PlacesSteps.Offset(where);
        PutBlueTile(_room.Start.X + dx, _room.Start.Z + dz);
        Show(_room.Start);
    }

    [Given(Prefix + @"1 step below the blue tile, whose mark is the (" + MarkPattern + ")$")]
    public void GivenOneStepBelowTheBlueTile(string room, string mark)
    {
        Enter(room);
        _correct = mark;
        PutBlueTile(_room.Start.X, _room.Start.Z - 1);
        Show(_room.Start);
    }

    [Given(Prefix + @"standing on the blue tile, whose mark is the (" + MarkPattern + ")$")]
    public void GivenOnTheBlueTile(string room, string mark)
    {
        Enter(room);
        _correct = mark;
        PutBlueTile(_room.Start.X, _room.Start.Z);
        Show(_room.Start);
    }

    [Given(Prefix + @"with the red door of the (" + MarkPattern + ") 3 steps up as the nearest place$")]
    public void GivenARedDoorIsTheNearest(string room, string mark)
    {
        Enter(room);
        var door = DoorTile(mark);
        PutBlueTile(_room.Far.X, _room.Far.Z);
        Show((door.X, door.Z + 3));
    }

    [Given(@"^the player is in the first trainer room of the Hearthome Gym, where the door that leads on is the one of the (" + MarkPattern + ")$")]
    public void GivenTheDoorThatLeadsOn(string mark)
    {
        Enter("first trainer room");
        _correct = mark;
        PutBlueTile(_room.Start.X - 2, _room.Start.Z - 3);
        Show(_room.Start);
    }

    [Given(@"^the player is in the first trainer room of the Hearthome Gym, with the blue tile (" + PlacesSteps.Where + ") and nothing in between$")]
    public void GivenAClearWayToTheBlueTile(string where)
    {
        Enter("first trainer room");
        var (dx, dz) = PlacesSteps.Offset(where);
        PutBlueTile(_room.Start.X + dx, _room.Start.Z + dz);
        var rows = Enumerable.Range(0, -dz + 1).Select(row => string.Concat(Enumerable.Range(0, -dx + 1).Select(column =>
            row == 0 && column == 0 ? 'T' : row == -dz && column == -dx ? '@' : '.')));
        _drawn.Show(string.Join("\n", rows), GameDoors.Maps[_room.Map].Number, (-dx, -dz), _room.Start, new Dictionary<char, ushort> { ['T'] = 0 });
    }

    [Given(@"^the player is in the first trainer room of the Hearthome Gym, with the red door of the square 3 steps up and nothing in between$")]
    public void GivenAClearWayToTheDoor()
    {
        Enter("first trainer room");
        var door = DoorTile("square");
        PutBlueTile(_room.Far.X, _room.Far.Z);
        _drawn.Show("D\n.\n.\n@", GameDoors.Maps[_room.Map].Number, (0, 3), (door.X, door.Z + 3));
    }

    [Given(@"^the player has selected (the blue tile|the red door of the square)$")]
    public void GivenThePlayerHasSelected(string what)
    {
        var name = what == "the blue tile" ? "Baldosa azul" : "Puerta cuadrado";
        _placesSteps.Press("K", held: false);
        for (var presses = 0; presses < 10 && !_tool.Speech.Said.Last().Text.StartsWith(name + ", ", StringComparison.Ordinal); presses++)
        {
            _placesSteps.Press("L", held: false);
        }

        Assert.That(_tool.Speech.Said.Last().Text, Does.StartWith(name + ", "), "the point the player selected");
    }

    [When(@"^the player leaves the room and comes back, and the game puts the blue tile (" + PlacesSteps.Where + ") of the player$")]
    public void WhenThePlayerComesBack(string where)
    {
        var entrance = GameDoors.Maps["HEARTHOME_CITY_GYM_ENTRANCE_ROOM"];
        _places.GoTo(entrance.Number, entrance.Doors, 8, 6);
        var (dx, dz) = PlacesSteps.Offset(where);
        PutBlueTile(_room.Start.X + dx, _room.Start.Z + dz);
        _places.GoTo(GameDoors.Maps[_room.Map].Number, RewrittenDoors(), _room.Start.X, _room.Start.Z);
    }

    [When("the player steps up onto the blue tile")]
    public void WhenThePlayerStepsOntoTheBlueTile() => _places.Step(0, -1);

    private void Enter(string room)
    {
        _room = Rooms[room];
        _correct = _room.Marks[0];
    }

    // The saved game's features of the gym: initialized, the right door's id, and the tile (2 bytes each).
    private void PutBlueTile(int x, int z)
    {
        var buffer = new[] { 1, _room.FirstDoorId + Array.IndexOf(_room.Marks, _correct), x, z }
            .SelectMany(value => BitConverter.GetBytes((short)value))
            .ToArray();
        _save.SetMapFeatures(GymFeaturesId, buffer);
    }

    private void Show((int X, int Z) player) => _places.Show(GameDoors.Maps[_room.Map].Number, RewrittenDoors(), player.X, player.Z);

    // The room's doors as the game leaves them when the player comes in: every wrong red door leads back to the entrance.
    private List<GameDoor> RewrittenDoors()
    {
        var entrance = GameDoors.Maps["HEARTHOME_CITY_GYM_ENTRANCE_ROOM"].Number;
        return GameDoors.Maps[_room.Map].Doors
            .Select((door, i) => i == 0 || _room.Marks[i - 1] == _correct ? door : door with { Destination = entrance })
            .ToList();
    }

    private (int X, int Z) DoorTile(string mark)
    {
        var door = GameDoors.Maps[_room.Map].Doors[1 + Array.IndexOf(_room.Marks, mark)];
        return (door.X, door.Z);
    }

    private sealed record Room(string Map, string[] Marks, int FirstDoorId, (int X, int Z) Start, (int X, int Z) Far);
}
