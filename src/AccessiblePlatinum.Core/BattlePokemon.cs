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
/// decompilation puts it (plan core/st-24, section 1).
/// </summary>
internal static class BattlePokemon
{
    // BattleSystem: the battle's type (bit 0, against a trainer), the BattleContext (a pointer), the 4 battlers (pointers, 0 when unused).
    private const int BattleTypeOffset = 0x2C;
    private const int ContextOffset = 0x30;
    private const int BattlersOffset = 0x34;
    private const int Battlers = 4;
    private const int BattleSystemLength = BattlersOffset + (Battlers * MainRam.PointerSize);
    private const uint TrainerBattle = 0x01;

    // BattlerData: its box, in place.
    private const uint BoxOffset = 0x28;

    // The box: its state, the BattleSystem it belongs to, its type; HP, maximum, the hit being drawn and the HP drawn;
    // level, gender, status, the caught mark; and the bits of sliding in and out.
    private const int BoxLength = 0x50;
    private const int StateOffset = 0x00;
    private const int BattleOffset = 0x0C;
    private const int TypeOffset = 0x25;
    private const int HpOffset = 0x28;
    private const int MaximumHpOffset = 0x2C;
    private const int DamageOffset = 0x30;
    private const int HpDrawnOffset = 0x34;
    private const int LevelOffset = 0x48;
    private const int GenderOffset = 0x49;
    private const int ConditionOffset = 0x4A;
    private const int CaughtOffset = 0x4B;
    private const int SlidingOffset = 0x4F;
    private const byte Caught = 1;

    // Of the sliding bits, sliding out (bit 0) and done sliding (bit 1): in battle, it has slid in and not started to leave.
    private const byte SlidingBits = 0x03;
    private const byte InBattle = 0x02;

    // The box's types of the opposing side, as they stand on the top screen from left to right:
    // the only one; in a double battle, the left (5) and the right (3).
    private static readonly byte[] OpposingTypes = { 1, 5, 3 };

    // BattleContext: the BattleMons, in the order of the battlers; each one's name, up to 11 characters ended by 0xFFFF.
    private const uint BattleMonsOffset = 0x2D40;
    private const uint BattleMonLength = 0xC0;
    private const uint NicknameOffset = 0x36;
    private const int NicknameCharacters = 11;

    /// <summary>
    /// The opposing Pokémon in battle, from left to right as they stand on the top screen:
    /// empty when there is no battle or none is in it. False when the memory can't be read.
    /// </summary>
    public static bool TryReadOpposing(IMemory memory, AddressTable addresses, out IReadOnlyList<BattlePokemonView> opposing)
    {
        opposing = Array.Empty<BattlePokemonView>();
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

            var place = Array.IndexOf(OpposingTypes, box[TypeOffset]);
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

            var trainer = (LittleEndian.UInt32(system, BattleTypeOffset) & TrainerBattle) != 0;
            found.Add((place, new BattlePokemonView(
                name,
                box[LevelOffset],
                Enum.IsDefined(typeof(BoxGender), (int)box[GenderOffset]) ? (BoxGender)box[GenderOffset] : BoxGender.None,
                HpBar.FilledPixels(
                    box[StateOffset],
                    (int)LittleEndian.UInt32(box, HpOffset),
                    maximum,
                    (int)LittleEndian.UInt32(box, DamageOffset),
                    (int)LittleEndian.UInt32(box, HpDrawnOffset)),
                Enum.IsDefined(typeof(BoxCondition), (int)box[ConditionOffset]) ? (BoxCondition)box[ConditionOffset] : BoxCondition.None,
                box[CaughtOffset] == Caught && !trainer)));
        }

        opposing = found.OrderBy(pokemon => pokemon.Place).Select(pokemon => pokemon.Pokemon).ToList();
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
