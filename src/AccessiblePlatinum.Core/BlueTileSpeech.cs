namespace AccessiblePlatinum.Core;

/// <summary>
/// Says the blue tile's mark when the player steps onto it (ST-71, criterion 2), without interrupting. When a walk to
/// the tile itself is under way the mark waits for its end, so "You're there" is heard first (plan core/st-71, D1).
/// </summary>
internal sealed class BlueTileSpeech
{
    private readonly IMemory _memory;
    private readonly AddressTable _addresses;
    private readonly ISpeech _speech;
    private readonly string _language;
    private readonly Walking _walking;
    private (uint Map, Tile Player)? _before;
    private bool _stepped;

    public BlueTileSpeech(IMemory memory, AddressTable addresses, ISpeech speech, string language, Walking walking)
    {
        _memory = memory;
        _addresses = addresses;
        _speech = speech;
        _language = language;
        _walking = walking;
    }

    /// <summary>False when something couldn't be spoken.</summary>
    public bool AfterFrame()
    {
        if (!Overworld.TryRead(_memory, _addresses, out var view) || view is null)
        {
            _before = null;
            _stepped = false;
            return true;
        }

        var before = _before;
        _before = (view.Map, view.Player);
        if (HearthomeGym.BlueTileOf(view) is not { Count: 1 } found || found[0].Tile != view.Player)
        {
            _stepped = false;
            return true;
        }

        var tile = found[0];
        _stepped |= before is { } last && last.Map == view.Map && last.Player != view.Player;
        if (!_stepped || (_walking.UnderWay && _walking.Goal == tile.Key))
        {
            return true;
        }

        _stepped = false;
        var mark = Messages.Text(HearthomeGym.Word(tile.Mark), _language);
        return _speech.Speak(Messages.Text(MessageId.BlueTileMark, _language, mark), interrupt: false);
    }
}
