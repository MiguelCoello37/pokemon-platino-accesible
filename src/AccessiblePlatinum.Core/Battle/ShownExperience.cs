namespace AccessiblePlatinum.Core;

/// <summary>
/// The experience bar the screen shows under the player's box: the box's, except in a level
/// up, while the box already holds the next level's experience and the screen still shows the
/// full bar, which the game's experience task tells (plan core/st-51, D3).
/// </summary>
internal static class ShownExperience
{
    /// <summary>At this level the game clears the bar, whatever the experience (`DrawGauge`).</summary>
    public const int LastLevel = 100;

    // The box: the party slot; experience, what the level takes, the gain being drawn, the experience drawn, the level,
    // the last command.
    private const int PartySlotOffset = 0x26;
    private const int ExperienceOffset = 0x38;
    private const int MaximumExperienceOffset = 0x3C;
    private const int RewardOffset = 0x40;
    private const int ExperienceDrawnOffset = 0x44;
    private const int LevelOffset = 0x48;
    private const int CommandOffset = 0x4C;

    // `BATTLE_COMMAND_REFRESH_HP_GAUGE` redraws the box and leaves the bar as it was.
    private const byte RefreshCommand = 38;

    // BattleContext: the running task, 0 when none; in the experience task, its step, from the one that waits for the
    // level up's messages on, and the party slot it is giving experience to (`enum GetExpTaskState`).
    private const uint TaskPointerOffset = 0x178;
    private const uint TaskStepOffset = 0x28;
    private const uint TaskSlotOffset = 0x48;
    private const uint FirstStepWithTheOldBar = 3;

    /// <summary>The filled steps on screen, from the box's bytes. False when the memory can't be read.</summary>
    public static bool TryReadSteps(IMemory memory, uint context, byte[] box, out int steps)
    {
        steps = box[LevelOffset] >= LastLevel
            ? 0
            : ExperienceBar.FilledSteps(
                (int)LittleEndian.UInt32(box, ExperienceOffset),
                (int)LittleEndian.UInt32(box, MaximumExperienceOffset),
                (int)LittleEndian.UInt32(box, RewardOffset),
                (int)LittleEndian.UInt32(box, ExperienceDrawnOffset));
        if (box[CommandOffset] != RefreshCommand)
        {
            return true;
        }

        if (!MainRam.Contains(context) || !TryReadWord(memory, context + TaskPointerOffset, out var task))
        {
            return false;
        }

        if (task == 0)
        {
            return true;
        }

        if (!MainRam.Contains(task)
            || !TryReadWord(memory, task + TaskStepOffset, out var step)
            || !TryReadWord(memory, task + TaskSlotOffset, out var slot))
        {
            return false;
        }

        // The same refresh goes to this box when a Pokémon that isn't out levels up, and then the bar is current.
        if (step >= FirstStepWithTheOldBar && slot == box[PartySlotOffset])
        {
            steps = ExperienceBar.Steps;
        }

        return true;
    }

    private static bool TryReadWord(IMemory memory, uint address, out uint word)
    {
        var bytes = new byte[sizeof(uint)];
        var read = memory.TryReadBytes(address, bytes);
        word = LittleEndian.UInt32(bytes, 0);
        return read;
    }
}
