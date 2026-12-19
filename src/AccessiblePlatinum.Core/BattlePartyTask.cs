using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>Where a battle's party screen keeps its state: the `BattleParty` and the context it points to.</summary>
internal readonly record struct BattlePartyAddresses(uint Party, uint Context);

/// <summary>
/// The task of the battle's party screens (src/battle_sub_menus/battle_party.c in pret/pokeplatinum, commit 79f40c4),
/// found through the main task manager by its argument, a `BattleParty` whose context is the battle's. The screen is
/// the same for learning a move, choosing whom to send out and using an item; its mode tells them apart
/// (docs/implementation/forget-move-screen.md, docs/implementation/battle-switch-screen.md).
/// </summary>
internal static class BattlePartyTask
{
    // BattleParty: its context (a pointer).
    private const uint ContextOffset = 0x00;

    // BattlePartyContext: the battle it belongs to (a pointer) and the screen's mode.
    private const uint BattleOffset = 0x08;
    private const uint ModeOffset = 0x35;

    /// <summary>The screen over the battle on screen whose mode is one of `modes`; null when there is none or it can't be read.</summary>
    public static BattlePartyAddresses? Find(IMemory memory, AddressTable addresses, IReadOnlyCollection<byte> modes)
    {
        if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out var battle))
        {
            return null;
        }

        foreach (var party in MainTasks.Arguments(memory, addresses))
        {
            if (MainRam.TryReadPointer(memory, party + ContextOffset, out var context)
                && MainRam.TryReadPointer(memory, context + BattleOffset, out var owner)
                && owner == battle
                && memory.TryReadByte(context + ModeOffset, out var mode)
                && modes.Contains(mode))
            {
                return new BattlePartyAddresses(party, context);
            }
        }

        return null;
    }
}
