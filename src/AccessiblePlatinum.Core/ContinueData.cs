namespace AccessiblePlatinum.Core;

/// <summary>
/// What "Continuar" shows of the saved game (`TrainerInfo`, `PlayTime` and `Pokedex`; docs/implementation/main-menu.md).
/// `Seen` is null without the Pokédex.
/// </summary>
internal sealed record ContinueData(string Player, int Hours, int Minutes, int Badges, int? Seen)
{
    // MainMenuAppData: the pointers to the saved game's structures, and what the menu keeps of it.
    private const uint PokedexPointerOffset = 0x08;
    private const uint TrainerPointerOffset = 0x0C;
    private const uint PlayTimePointerOffset = 0x10;
    private const uint HasPokedexOffset = 0x4C;
    private const uint BadgesOffset = 0x50;

    private const int NameCharacters = 8;
    private const int PlayTimeLength = 3;
    private const int MinutesOffset = 2;

    // Pokedex: the bits of the seen species and the flag of the national Pokédex.
    private const uint SeenOffset = 0x44;
    private const uint NationalOffset = 0x31B;

    /// <summary>The data of the menu at `data`; null when any of it can't be read.</summary>
    public static ContinueData? Read(IMemory memory, uint data, SinnohNumbers numbers)
    {
        var counters = new byte[2 * sizeof(uint)];
        var time = new byte[PlayTimeLength];
        var name = new byte[NameCharacters * GameString.CharacterSize];
        if (!MainRam.TryReadPointer(memory, data + TrainerPointerOffset, out var trainer)
            || !memory.TryReadBytes(trainer, name)
            || !MainRam.TryReadPointer(memory, data + PlayTimePointerOffset, out var playTime)
            || !memory.TryReadBytes(playTime, time)
            || !memory.TryReadBytes(data + HasPokedexOffset, counters))
        {
            return null;
        }

        var player = Name(name);
        if (player.Length == 0)
        {
            return null;
        }

        int? seen = null;
        if (LittleEndian.UInt32(counters, 0) != 0)
        {
            seen = ReadSeen(memory, data, numbers);
            if (seen is null)
            {
                return null;
            }
        }

        var badges = (int)LittleEndian.UInt32(counters, (int)(BadgesOffset - HasPokedexOffset));
        return new ContinueData(player, LittleEndian.UInt16(time, 0), time[MinutesOffset], badges, seen);
    }

    private static int? ReadSeen(IMemory memory, uint data, SinnohNumbers numbers)
    {
        var bits = new byte[SeenPokemon.Length];
        return MainRam.TryReadPointer(memory, data + PokedexPointerOffset, out var pokedex)
            && memory.TryReadBytes(pokedex + SeenOffset, bits)
            && memory.TryReadByte(pokedex + NationalOffset, out var national)
                ? SeenPokemon.Count(bits, national != 0, numbers.Of)
                : null;
    }

    private static string Name(byte[] bytes)
    {
        var characters = new ushort[NameCharacters];
        var length = 0;
        while (length < NameCharacters && LittleEndian.UInt16(bytes, length * GameString.CharacterSize) != CharCodes.End)
        {
            characters[length] = LittleEndian.UInt16(bytes, length * GameString.CharacterSize);
            length++;
        }

        return GameText.Speech(characters, 0, length);
    }
}
