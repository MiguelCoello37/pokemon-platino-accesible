using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// The selected place of the map, among the places of the current category, and what
/// J, K and L, Shift+J, K and L, G and Shift+G, do with them (ST-19, ST-25, ST-26, ST-43, ST-63). Keeps the map it saw in the
/// last frame of the overworld.
/// </summary>
internal sealed class PointSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly PersonSentence _people;
    private readonly WayOfMap _ways;
    private readonly Walking _walking;
    private readonly PointsOfMap _points;
    private uint? _map;
    private PointKey? _selected;
    private Category _category = Category.All;

    public PointSpeech(IMemory memory, AddressTable addresses, PersonSentence people, ISpeech speech, string language, WayOfMap ways, Walking walking, PointsOfMap points)
    {
        _points = points;
        _walking = walking;
        _ways = ways;
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _people = people;
    }

    /// <summary>
    /// Looks at the game after a frame: another map, in the overworld, leaves no place selected. `view` is null in a frame
    /// with no overworld to read. Says nothing.
    /// </summary>
    public void AfterFrame(OverworldView? view)
    {
        // A frame that can't be read is let go: the next key pressed reads it again and says so.
        if (view is not null)
        {
            Follow(view);
            ForgetAPersonNoLongerShown(view);
            // Seen every frame, so a Poké Ball picked up or a tree cut before the first press still counts for its neighbours' numbers.
            _points.Remember(view);
        }
    }

    /// <summary>The player pressed J, K or L: says the place it selects, interrupting. False when it couldn't be spoken.</summary>
    public bool Press(Direction direction)
    {
        if (!TryReadMap(out var view, out var all, out var refusal))
        {
            return Say(refusal);
        }

        var places = InOrder(all, view.Player);
        if (places.Count == 0)
        {
            return Say(Messages.Text(_category.Empty, _language));
        }

        var current = places.FindIndex(place => place.Key == _selected);
        var next = current < 0 ? 0 : direction switch
        {
            Direction.Next => (current + 1) % places.Count,
            Direction.Previous => (current + places.Count - 1) % places.Count,
            _ => current,
        };

        var selected = places[next];
        if (selected.Say(view, _language) is not { } sentence)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        _selected = selected.Key;
        return Say(sentence);
    }

    /// <summary>
    /// The player pressed G: says the way to the selected place, selecting the nearest when none is, as K does,
    /// interrupting. False when it couldn't be spoken.
    /// </summary>
    public bool PressWay()
    {
        if (!TryReadMapAtRest(out var view, out var all, out var refusal))
        {
            return Say(refusal);
        }

        if (SelectedOrNearest(all, view.Player) is not { } selected)
        {
            return Say(Messages.Text(_category.Empty, _language));
        }

        if (!_ways.TryFind(view, selected, out var way))
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        _selected = selected.Key;
        return Say(WaySentence.Of(way, _language));
    }

    /// <summary>
    /// The player pressed Shift+G with no walk under way: walks to the selected place, selecting the nearest when none
    /// is, and says where to, interrupting; or says why it doesn't walk. False when it couldn't be spoken.
    /// </summary>
    public bool PressWalk()
    {
        if (!TryReadMapAtRest(out var view, out var all, out var refusal))
        {
            return Say(refusal);
        }

        var avatar = view.ReadAvatarState();
        if (view.Busy || avatar == AvatarState.Other)
        {
            return Say(Messages.Text(MessageId.NotNow, _language));
        }

        if (avatar is null)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        if (SelectedOrNearest(all, view.Player) is not { } selected)
        {
            return Say(Messages.Text(_category.Empty, _language));
        }

        if (!_ways.TryFind(view, selected, out var way)
            || selected.Name(view.SavedGame, _language) is not { } name
            || view.ReadMapObjects() is not { } objects
            || MapObjects.Player(objects) is not { } player)
        {
            return Say(Messages.Text(MessageId.MemoryUnreadable, _language));
        }

        _selected = selected.Key;
        if (way.Stretches is not { } stretches)
        {
            return Say(WaySentence.Of(way, _language));
        }

        if (Walking.IsAtEnd(selected, stretches, player.Facing))
        {
            return Say(Messages.Text(MessageId.WayHere, _language));
        }

        _walking.Start(selected.Key, _points.Read, view.Map, view.Player);
        return Say(Messages.Text(MessageId.WalkingTo, _language, name));
    }

    // Null when the current category has no place on the map.
    private IPointOfInterest? SelectedOrNearest(IReadOnlyList<IPointOfInterest> all, Tile player)
    {
        var places = InOrder(all, player);
        return places.FirstOrDefault(place => place.Key == _selected) ?? places.FirstOrDefault();
    }

    /// <summary>
    /// The player pressed Shift+J, K or L: goes to the category before or after, or keeps it, and says it with
    /// how many of the map's places it holds, interrupting. Only a map that was read changes it (plan core/st-26, D1).
    /// False when it couldn't be spoken.
    /// </summary>
    public bool PressCategory(Direction direction)
    {
        if (!TryReadMap(out _, out var all, out var refusal))
        {
            return Say(refusal);
        }

        if (direction != Direction.Current)
        {
            _category = direction == Direction.Next ? _category.Next : _category.Previous;
            _selected = null;
        }

        var name = Messages.Text(_category.Name, _language);
        return Say(Messages.Text(MessageId.Joined, _language, name, all.Count(_category.Holds)));
    }

    // The places of the current category, the nearest first, as J, K and L go through them.
    private List<IPointOfInterest> InOrder(IReadOnlyList<IPointOfInterest> all, Tile player) => all
        .Where(_category.Holds)
        .OrderBy(place => place.NearestTile(player).StepsFrom(player))
        .ThenBy(place => place.Key.Kind)
        .ThenBy(place => place.Key.Id)
        .ToList();

    /// <summary>The overworld and every place of its map, in every category; or what to say instead.</summary>
    private bool TryReadMap(out OverworldView view, out IReadOnlyList<IPointOfInterest> places, out string refusal)
    {
        view = null!;
        places = System.Array.Empty<IPointOfInterest>();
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
        if (_points.Read(read) is not { } found)
        {
            refusal = Messages.Text(MessageId.MemoryUnreadable, _language);
            return false;
        }

        view = read;
        places = found;
        return true;
    }

    /// <summary>The same, and what to say instead while the character slides: there is no way from where nobody stops.</summary>
    private bool TryReadMapAtRest(out OverworldView view, out IReadOnlyList<IPointOfInterest> places, out string refusal)
    {
        if (!TryReadMap(out view, out places, out refusal))
        {
            return false;
        }

        if (!_ways.TryReadSliding(view, new LandCells(), out var sliding))
        {
            refusal = Messages.Text(MessageId.MemoryUnreadable, _language);
            return false;
        }

        refusal = Messages.Text(MessageId.NotNow, _language);
        return !sliding;
    }

    // A person the game stops showing is forgotten at once, not at the next press, so that one who comes back isn't still the selected.
    private void ForgetAPersonNoLongerShown(OverworldView view)
    {
        if (_selected is { Kind: PointKind.Person } key && PeopleOfMap.Read(view, _people) is { } people && people.All(person => person.Key != key))
        {
            _selected = null;
        }
    }

    private void Follow(OverworldView view)
    {
        if (_map != view.Map)
        {
            _map = view.Map;
            _selected = null;
            _points.Forget();
        }
    }

    private bool Say(string text) => _speech.Speak(text, interrupt: true);
}
