namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The bike as the game rides it (traced, docs/implementation/riding-the-bike.md): the slow gear stops as soon as the
/// direction is let go; the fast one takes four steps to its full speed and rolls on, one speed less each tile. B
/// changes the gear, and on Cycling Road the bike goes down the slope with no direction held.
/// </summary>
public sealed class RiddenBike
{
    /// <summary>The avatar's state on the bike.</summary>
    public const int Riding = 1;

    private const int FullSpeed = 3;
    private const int SlowFrames = 6;
    private const int FirstSlowFrames = 7;

    // The frames of a step in the fast gear, by the speed it is taken at.
    private static readonly int[] FastFrames = { 13, 8, 6, 4 };

    private readonly PlacesGame _places;
    private readonly FakePad _pad;
    private Heading _heading;
    private bool _bDown;

    public RiddenBike(PlacesGame places, FakePad pad)
    {
        _places = places;
        _pad = pad;
    }

    public bool IsRidden => _places.AvatarState == Riding;

    /// <summary>The frames of the step under way.</summary>
    public int StepFrames { get; private set; }

    /// <summary>Whether the bike goes with no direction held, from rest.</summary>
    public bool SlidesDown => IsRidden && _places.OnCyclingRoad && _pad.GameDirection is null;

    public void Frame()
    {
        if (IsRidden && _pad.BHeld && !_bDown)
        {
            _places.FastGear = !_places.FastGear;
        }

        _bDown = _pad.BHeld;
    }

    /// <summary>A step begins in a heading; from rest, it is the first.</summary>
    public void TakeStep(Heading heading)
    {
        _heading = heading;
        if (_places.BikeSpeed == 0)
        {
            SpeedUp();
        }
    }

    public void Stop() => _places.BikeSpeed = 0;

    /// <summary>Where the bike goes as a step ends, its speed changed for it; null when it comes to rest.</summary>
    public Heading? Next()
    {
        if (_pad.GameDirection is { } held)
        {
            SpeedUp();
            return held;
        }

        if (_places.OnCyclingRoad)
        {
            StartSliding();
            return Heading.Down;
        }

        if (!_places.FastGear || _places.BikeSpeed <= 1)
        {
            Stop();
            return null;
        }

        StepFrames = FastFrames[_places.BikeSpeed];
        _places.BikeSpeed--;
        return _heading;
    }

    public void StartSliding()
    {
        _places.BikeSpeed = FullSpeed;
        StepFrames = FastFrames[FullSpeed];
    }

    private void SpeedUp()
    {
        var speed = _places.BikeSpeed;
        StepFrames = _places.FastGear ? FastFrames[speed] : speed == 0 ? FirstSlowFrames : SlowFrames;
        _places.BikeSpeed = _places.FastGear ? System.Math.Min(FullSpeed, speed + 1) : 1;
    }
}
