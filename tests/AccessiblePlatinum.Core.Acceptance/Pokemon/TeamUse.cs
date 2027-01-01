namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>What the team screen is open for, numbered as the game keeps it (docs/implementation/party-screen.md).</summary>
public enum TeamUse : byte
{
    StartMenu = 0,
    Person = 3,
    UseItem = 5,
    Teach = 6,
    BackToTeach = 7,
    BackFromACandy = 8,
    GiveItem = 9,
    GivenItem = 10,
    Contest = 13,
    Stone = 16,
    DayCare = 18,
    Trade = 19,
}
