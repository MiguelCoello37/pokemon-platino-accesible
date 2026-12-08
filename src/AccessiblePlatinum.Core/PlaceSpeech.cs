using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The selected place of the map, among the doors and connections of the current category, and what
/// J, K and L, and Shift+J, K and L, do with them (ST-19, ST-25, ST-26). Keeps the map it saw in the
/// last frame of the overworld.
/// </summary>
internal sealed class PlaceSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly PlaceSentence _sentence;
    private uint? _map;
    private PlaceKey? _selected;
    private Category _category = Category.All;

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
        if (!TryReadMap(out var view, out var all, out var refusal))
        {
            return Say(refusal);
        }

        var places = all
            .Where(_category.Holds)
            .Select(place => (Place: place, Tile: place.NearestTile(view.Player)))
            .OrderBy(place => place.Tile.StepsFrom(view.Player))
            .ThenBy(place => place.Place.Key.Kind)
            .ThenBy(place => place.Place.Key.Position)
            .ToList();
        if (places.Count == 0)
        {
            return Say(Messages.Text(_category.Empty, _language));
        }

        var current = places.FindIndex(place => place.Place.Key == _selected);
        var next = current < 0 ? 0 : shortcut switch
        {
            Shortcut.NextPlace => (current + 1) % places.Count,
            Shortcut.PreviousPlace => (current + places.Count - 1) % places.Count,
            _ => current,
        };

        var (selected, tile) = places[next];
        if (_sentence.Of(selected, tile, view) is not { } sentence)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        _selected = selected.Key;
        return Say(sentence);
    }

    /// <summary>
    /// The player pressed Shift+J, K or L: goes to the category before or after, or keeps it, and says it with
    /// how many of the map's places it holds, interrupting. Only a map that was read changes it (plan core/st-26, D1).
    /// False when it couldn't be spoken.
    /// </summary>
    public bool PressCategory(Shortcut shortcut)
    {
        if (!TryReadMap(out _, out var all, out var refusal))
        {
            return Say(refusal);
        }

        if (shortcut != Shortcut.CurrentCategory)
        {
            _category = shortcut == Shortcut.NextCategory ? _category.Next : _category.Previous;
            _selected = null;
        }

        var name = Messages.Text(_category.Name, _language);
        return Say(Messages.Text(MessageId.Joined, _language, name, all.Count(_category.Holds)));
    }

    /// <summary>The overworld and every place of its map, in every category; or what to say instead.</summary>
    private bool TryReadMap(out OverworldView view, out IReadOnlyList<Place> places, out string refusal)
    {
        view = null!;
        places = System.Array.Empty<Place>();
        refusal = string.Empty;
        if (!Overworld.TryRead(_memory, _addresses, out var read))
        {
            refusal = Messages.Text(MessageId.MemoryUnreadable, _language);
            return false;
        }

        if (read is null)
        {
            refusal = Messages.Text(MessageId.NotNow, _language);
            return false;
        }

        Follow(read);
        if (read.ReadDoors() is not { } doors || HiddenPaths.StillHiddenFrom(read) is not { } hidden)
        {
            refusal = Messages.Text(MessageId.MemoryUnreadable, _language);
            return false;
        }

        view = read;
        places = MapPlaces.Of(read.Map, doors).Concat(MapConnections.Of(read.Map, hidden)).ToList();
        return true;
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
