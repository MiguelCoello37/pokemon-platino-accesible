using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The selected place of the map and what J, K and L do with it (ST-19). Keeps the map it
/// saw in the last frame of the overworld.
/// </summary>
internal sealed class PlaceSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly PlaceSentence _sentence;
    private uint? _map;
    private int? _selected;

    public PlaceSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _sentence = new PlaceSentence(language);
    }

    /// <summary>Looks at the game after a frame: another map, in the overworld, leaves no place selected. Says nothing.</summary>
    public void AfterFrame()
    {
        // A frame that can't be read is let go: the next key pressed reads it again and says so.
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
            .Select(place => (Place: place, Door: place.Doors.Select(i => doors[i]).OrderBy(door => door.StepsFrom(view.X, view.Z)).First()))
            .OrderBy(place => place.Door.StepsFrom(view.X, view.Z))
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
        if (_sentence.Of(selected, door, view) is not { } sentence)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        _selected = selected.FirstDoor;
        return Say(sentence);
    }

    private void Follow(OverworldView view)
    {
        if (_map != view.Map)
        {
            _map = view.Map;
            _selected = null;
        }
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);
}
