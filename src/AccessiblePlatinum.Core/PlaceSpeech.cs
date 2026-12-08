using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The selected place of the map, what J, K and L do with it, and how a place is said:
/// its name and the steps to its nearest door, sideways first (ST-19). Keeps the map it
/// saw in the last frame of the overworld.
/// </summary>
internal sealed class PlaceSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private uint? _map;
    private int? _selected;

    public PlaceSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
    }

    /// <summary>Looks at the game after a frame: another map, in the overworld, leaves no place selected. Says nothing.</summary>
    public void AfterFrame()
    {
        if (Overworld.TryRead(_memory, _addresses, out var view) && view is not null)
        {
            Follow(view);
        }
    }

    /// <summary>The player pressed J, K or L: says the place it selects, interrupting. False when it couldn't be spoken.</summary>
    public bool Press(Shortcut shortcut)
    {
        if (!Overworld.TryRead(_memory, _addresses, out var view))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        if (view is null)
        {
            return Say(Messages.Text(MessageId.NotNow, _language));
        }

        Follow(view);
        if (view.ReadDoors() is not { } doors)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        var places = MapPlaces.Of(view.Map, doors)
            .Select(place => (Place: place, Door: Nearest(place, doors, view)))
            .OrderBy(place => Steps(place.Door, view))
            .ThenBy(place => place.Place.FirstDoor)
            .ToList();
        if (places.Count == 0)
        {
            return Say(Messages.Text(MessageId.NoPlaces, _language));
        }

        var current = places.FindIndex(place => place.Place.FirstDoor == _selected);
        var next = current < 0 ? 0 : shortcut switch
        {
            Shortcut.NextPlace => (current + 1) % places.Count,
            Shortcut.PreviousPlace => (current + places.Count - 1) % places.Count,
            _ => current,
        };

        var (selected, door) = places[next];
        _selected = selected.FirstDoor;
        return Name(selected, view) is { } name
            ? Say(Messages.Text(MessageId.Joined, _language, name, Directions(door, view)))
            : Say(Messages.Text(MessageId.MemoryUnreadable, _language));
    }

    private static int Steps(Door door, OverworldView view) => Math.Abs(door.X - view.X) + Math.Abs(door.Z - view.Z);

    private static Door Nearest(Place place, IReadOnlyList<Door> doors, OverworldView view) =>
        place.Doors.Select(i => doors[i]).OrderBy(door => Steps(door, view)).First();

    private void Follow(OverworldView view)
    {
        if (_map != view.Map)
        {
            _map = view.Map;
            _selected = null;
        }
    }

    // The name, numbered when the map repeats it; the mailboxes' names come from the saved game. Null when it can't be read.
    private string? Name(Place place, OverworldView view)
    {
        string? name = place.Name switch
        {
            PlaceNameId.RivalsHouse => view.ReadRivalName() is { } rival
                ? PlaceNames.Text(place.Name, _language, GameText.Speech(rival, 0, rival.Length))
                : null,
            PlaceNameId.AssistantsHouse => view.ReadPlayerIsGirl() is { } isGirl
                ? PlaceNames.Text(isGirl ? PlaceNameId.LucasHouse : PlaceNameId.DawnsHouse, _language)
                : null,
            _ => PlaceNames.Text(place.Name, _language),
        };
        return name is not null && place.Number is { } number ? Messages.Text(MessageId.PlaceNumbered, _language, name, number) : name;
    }

    // Sideways first; a direction with no steps isn't said, and none at all is "here".
    private string Directions(Door door, OverworldView view)
    {
        var parts = new List<string>();
        var sideways = door.X - view.X;
        var ahead = door.Z - view.Z;
        if (sideways != 0)
        {
            parts.Add(Messages.Text(sideways < 0 ? MessageId.StepsLeft : MessageId.StepsRight, _language, Math.Abs(sideways)));
        }

        if (ahead != 0)
        {
            parts.Add(Messages.Text(ahead < 0 ? MessageId.StepsUp : MessageId.StepsDown, _language, Math.Abs(ahead)));
        }

        return parts.Count == 0
            ? Messages.Text(MessageId.Here, _language)
            : parts.Aggregate((first, second) => Messages.Text(MessageId.Joined, _language, first, second));
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);
}
