namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>Does in a gym what the hint just heard says to do.</summary>
internal interface IHintFollower
{
    void Follow(string heard);
}
