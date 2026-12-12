using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Where a battle keeps the boxes of the top screen: the running screen's data is the
/// `BattleSystem`, which holds four battlers, each with its box, and the `BattleContext`,
/// with each battler's `BattleMon` and its name in the clear (pret/pokeplatinum, commit
/// 79f40c4: include/struct_defs/battle_system.h, battler_data.h, include/battle/healthbox.h,
/// battle_mon.h). The trace of the Spanish Platinum found every offset where the
/// decompilation puts it (plans core/st-24 and core/st-23, section 1).
/// </summary>
internal static class BattlePokemon
{
    // BattleSystem: the battle's type, the BattleContext (a pointer), the 4 battlers (pointers, 0 when unused).
    private const int BattleTypeOffset = 0x2C;
    private const int ContextOffset = 0x30;
    private const int BattlersOffset = 0x34;
    private const int Battlers = 4;
    private const int BattleSystemLength = BattlersOffset + (Battlers * MainRam.PointerSize);

    // Of the battle's type: against a trainer (bit 0); each battler with its own party, as with a partner (bit 3, `BATTLE_TYPE_2vs2`).
    private const uint TrainerBattle = 0x01;
    private const uint OwnParties = 0x08;

    // BattlerData: its box, in place.
    private const uint BoxOffset = 0x28;

    // The box: its state, the BattleSystem it belongs to, its type, the party slot; HP, maximum, the hit being drawn and
    // the HP drawn; experience, what the level takes, the gain being drawn and the experience drawn; level, gender,
    // status, the caught mark, the last command; and the bits of sliding in and out.
    private const int BoxLength = 0x50;
    private const int StateOffset = 0x00;
    private const int BattleOffset = 0x0C;
    private const int TypeOffset = 0x25;
    private const int PartySlotOffset = 0x26;
    private const int HpOffset = 0x28;
    private const int MaximumHpOffset = 0x2C;
    private const int DamageOffset = 0x30;
    private const int HpDrawnOffset = 0x34;
    private const int ExperienceOffset = 0x38;
    private const int MaximumExperienceOffset = 0x3C;
    private const int ExperienceRewardOffset = 0x40;
    private const int ExperienceDrawnOffset = 0x44;
    private const int LevelOffset = 0x48;
    private const int GenderOffset = 0x49;
    private const int ConditionOffset = 0x4A;
    private const int CaughtOffset = 0x4B;
    private const int CommandOffset = 0x4C;
    private const int SlidingOffset = 0x4F;
    private const byte Caught = 1;

    // Of the sliding bits, sliding out (bit 0) and done sliding (bit 1): in battle, it has slid in and not started to leave.
    private const byte SlidingBits = 0x03;
    private const byte InBattle = 0x02;

    // The box's types of each side, as they stand on the top screen from left to right: the only one; in a double
    // battle, the left and the right. The Safari Zone's and Pal Park's boxes (6 and 7) hold no Pokémon of the player's.
    private static readonly byte[] OpposingTypes = { 1, 5, 3 };
    private static readonly byte[] PlayerTypes = { 0, 2, 4 };

    // Of the player's types, only the one of a single battle shows an experience bar.
    private const byte PlayerSoloType = 0;

    // A level up (`BATTLE_COMMAND_REFRESH_HP_GAUGE` leaves the bar as it was; plan core/st-51, D3).
    private const byte RefreshCommand = 38;

    // BattleContext: the running task, 0 when none; in the experience task, its step, from the one that waits for the
    // level up's messages on, and the party slot it is giving experience to (`enum GetExpTaskState`).
    private const uint TaskPointerOffset = 0x178;
    private const uint TaskStepOffset = 0x28;
    private const uint TaskSlotOffset = 0x48;
    private const uint FirstStepWithTheOldBar = 3;

    // BattleContext: the BattleMons, in the order of the battlers; each one's name, up to 11 characters ended by 0xFFFF.
    private const uint BattleMonsOffset = 0x2D40;
    private const uint BattleMonLength = 0xC0;
    private const uint NicknameOffset = 0x36;
    private const int NicknameCharacters = 11;

    /// <summary>
    /// The Pokémon of one side in battle, in the order they are said: the opposing ones from left to right as they
    /// stand on the top screen; the player's own first, and then the partner's or the right one. Empty when there is
    /// no battle or none of the side is in it. False when the memory can't be read.
    /// </summary>
    public static bool TryRead(IMemory memory, AddressTable addresses, BattleSide side, out IReadOnlyList<BattlePokemonView> pokemon)
    {
        pokemon = Array.Empty<BattlePokemonView>();
        var pointer = new byte[MainRam.PointerSize];
        if (!memory.TryReadBytes(addresses.ScreenData, pointer))
        {
            return false;
        }

        var battle = LittleEndian.UInt32(pointer, 0);
        // Another screen's structure may end too near the end of main RAM to be a battle: it is no battle.
        if (!MainRam.Contains(battle) || !MainRam.Contains(battle + BattleSystemLength - 1))
        {
            return true;
        }

        var system = new byte[BattleSystemLength];
        if (!memory.TryReadBytes(battle, system))
        {
            return false;
        }

        var battleType = LittleEndian.UInt32(system, BattleTypeOffset);
        var types = side == BattleSide.Player ? PlayerTypes : OpposingTypes;

        // Only with a party for each battler does the game tell the player's own Pokémon apart: battler 0 (plan core/st-23, D1).
        var byBattler = side == BattleSide.Player && (battleType & OwnParties) != 0;
        var found = new List<(int Place, BattlePokemonView Pokemon)>();
        for (var battler = 0; battler < Battlers; battler++)
        {
            var data = LittleEndian.UInt32(system, BattlersOffset + (battler * MainRam.PointerSize));
            if (!MainRam.Contains(data) || !MainRam.Contains(data + BoxOffset + BoxLength - 1))
            {
                continue;
            }

            var box = new byte[BoxLength];
            if (!memory.TryReadBytes(data + BoxOffset, box))
            {
                return false;
            }

            var place = Array.IndexOf(types, box[TypeOffset]);
            var maximum = (int)LittleEndian.UInt32(box, MaximumHpOffset);

            // Only a box made by this battle points back to it; any other structure is no box.
            if (LittleEndian.UInt32(box, BattleOffset) != battle || (box[SlidingOffset] & SlidingBits) != InBattle || place < 0 || maximum <= 0)
            {
                continue;
            }

            if (ReadName(memory, LittleEndian.UInt32(system, ContextOffset), battler) is not { } name)
            {
                return false;
            }

            var hp = (int)LittleEndian.UInt32(box, HpOffset);
            var damage = (int)LittleEndian.UInt32(box, DamageOffset);
            var hpDrawn = (int)LittleEndian.UInt32(box, HpDrawnOffset);

            int? experienceSteps = null;
            if (side == BattleSide.Player && box[TypeOffset] == PlayerSoloType)
            {
                if (!TryReadExperienceSteps(memory, LittleEndian.UInt32(system, ContextOffset), box, out var steps))
                {
                    return false;
                }

                experienceSteps = steps;
            }

            // The player's box has the caught mark set: it only means something on the opposing side of a wild battle.
            var caught = side == BattleSide.Opposing && box[CaughtOffset] == Caught && (battleType & TrainerBattle) == 0;
            found.Add((byBattler ? battler : place, new BattlePokemonView(
                side,
                name,
                box[LevelOffset],
                Enum.IsDefined(typeof(BoxGender), (int)box[GenderOffset]) ? (BoxGender)box[GenderOffset] : BoxGender.None,
                HpBar.FilledPixels(box[StateOffset], hp, maximum, damage, hpDrawn),
                HpNumber.Shown(hp, maximum, damage, hpDrawn),
                maximum,
                Enum.IsDefined(typeof(BoxCondition), (int)box[ConditionOffset]) ? (BoxCondition)box[ConditionOffset] : BoxCondition.None,
                caught,
                experienceSteps)));
        }

        pokemon = found.OrderBy(each => each.Place).Select(each => each.Pokemon).ToList();
        return true;
    }

    // The bar the screen shows: the box's, except in a level up, while the box already holds the next level's
    // experience and the screen still shows the full bar. False when the memory can't be read.
    private static bool TryReadExperienceSteps(IMemory memory, uint context, byte[] box, out int steps)
    {
        steps = ExperienceBar.FilledSteps(
            (int)LittleEndian.UInt32(box, ExperienceOffset),
            (int)LittleEndian.UInt32(box, MaximumExperienceOffset),
            (int)LittleEndian.UInt32(box, ExperienceRewardOffset),
            (int)LittleEndian.UInt32(box, ExperienceDrawnOffset));
        if (box[CommandOffset] != RefreshCommand)
        {
            return true;
        }

        var pointer = new byte[MainRam.PointerSize];
        if (!MainRam.Contains(context) || !memory.TryReadBytes(context + TaskPointerOffset, pointer))
        {
            return false;
        }

        var task = LittleEndian.UInt32(pointer, 0);
        if (task == 0)
        {
            return true;
        }

        var step = new byte[MainRam.PointerSize];
        var slot = new byte[MainRam.PointerSize];
        if (!MainRam.Contains(task)
            || !memory.TryReadBytes(task + TaskStepOffset, step)
            || !memory.TryReadBytes(task + TaskSlotOffset, slot))
        {
            return false;
        }

        // The same refresh goes to this box when a Pokémon that isn't out levels up, and then the bar is current.
        if (LittleEndian.UInt32(step, 0) >= FirstStepWithTheOldBar && LittleEndian.UInt32(slot, 0) == box[PartySlotOffset])
        {
            steps = ExperienceBar.Steps;
        }

        return true;
    }

    // The name the box draws, which the party keeps encrypted; the BattleMon has it in the clear. Null when it can't be read.
    private static ushort[]? ReadName(IMemory memory, uint context, int battler)
    {
        var bytes = new byte[NicknameCharacters * GameString.CharacterSize];
        if (!MainRam.Contains(context)
            || !memory.TryReadBytes(context + BattleMonsOffset + ((uint)battler * BattleMonLength) + NicknameOffset, bytes))
        {
            return null;
        }

        var name = new List<ushort>();
        for (var i = 0; i < NicknameCharacters; i++)
        {
            var code = LittleEndian.UInt16(bytes, i * GameString.CharacterSize);
            if (code == CharCodes.End)
            {
                break;
            }

            name.Add(code);
        }

        return name.ToArray();
    }
}

/// <summary>The two sides of a battle: the player's, with a partner's Pokémon if there is one, and the opposing one.</summary>
internal enum BattleSide
{
    Player,
    Opposing,
}
