namespace AccessiblePlatinum.Core;

/// <summary>Reads the buttons the game sees pressed, once per frame, and tells which went down since the frame before.</summary>
internal sealed class NewPresses
{
    private const int ButtonsSize = 2;

    private readonly IMemory _memory;
    private readonly uint _address;
    private Buttons _previous;

    public NewPresses(IMemory memory, AddressTable addresses)
    {
        _memory = memory;
        _address = addresses.PressedButtons;
    }

    /// <summary>
    /// The buttons that went down in this frame, every one the game has: each caller
    /// looks at those it uses. Memory that can't be read leaves them as they were: no new press.
    /// </summary>
    public Buttons AfterFrame()
    {
        var bytes = new byte[ButtonsSize];
        var now = _memory.TryReadBytes(_address, bytes) ? (Buttons)LittleEndian.UInt16(bytes, 0) : _previous;
        var pressed = now & ~_previous;
        _previous = now;
        return pressed;
    }
}
