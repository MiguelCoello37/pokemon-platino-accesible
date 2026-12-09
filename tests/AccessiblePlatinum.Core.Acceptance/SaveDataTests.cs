using System;
using NUnit.Framework;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>The saved game stands on its own: a screen's fake takes it without the places' fake (ST-33, criterion 2).</summary>
public sealed class SaveDataTests
{
    private const uint BodyOffset = 0x14;
    private const uint MiscPageLocation = 0x8000;
    private const uint RivalNameOffset = 0x724;
    private const uint PlayerPageLocation = 0x1000;
    private const uint GenderOffset = 0x1C;

    [Test]
    public void ItHoldsTheRivalsNameAndTheGenderWithNoPlacesFake()
    {
        var memory = new FakeMemory();
        var save = new SaveData(memory);

        save.SetRivalName("Aqua");
        save.SetPlayerGender(isGirl: true);

        Assert.That(Read(memory, save.Address + BodyOffset + MiscPageLocation + RivalNameOffset, 2), Is.EqualTo(TextBoxGame.Page("Aqua")[0]));
        Assert.That(Read(memory, save.Address + BodyOffset + PlayerPageLocation + GenderOffset, 1), Is.EqualTo(1));
    }

    private static int Read(FakeMemory memory, uint address, int length)
    {
        var bytes = new byte[length];
        Assert.That(memory.TryReadBytes(address, bytes), Is.True);
        return length == 1 ? bytes[0] : BitConverter.ToUInt16(bytes);
    }
}
