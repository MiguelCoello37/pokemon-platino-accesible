using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The screen of a team Pokémon's data as the game keeps it: the process manager and the child that runs it,
/// its arguments and its application, which points back to them, and the words it takes from the cartridge.
/// Plain numbers, as in every fake (docs/implementation/pokemon-data-screen.md).
/// </summary>
public sealed class PokemonDataGame
{
    public const string InformationTitle = "Info";

    private const uint FieldSystemPointerAddress = 0x021C09DC;

    private const uint ProcessManagerLength = 0x08;
    private const uint ManagerLength = 0x20;
    private const uint ArgumentsLength = 0x20;
    private const uint ApplicationLength = 0x6A8;

    // The screen's states.
    private const uint FadingIn = 1;
    private const uint Choosing = 2;
    private const uint FadingOut = 18;
    private const uint FadedOut = 19;

    private const int TextsFile = 379;
    private const int DataBank = 455;
    private const int ItemNamesBank = 392;
    private const int TypeNamesBank = 624;
    private const int SinnohNumbersFile = 387;
    private const int SpeciesCount = 500;

    // The game's bank has these sentences (docs/implementation/pokemon-data-screen.md): nature 24 + n, flavour
    // 0x41 + f, none 0x46, characteristic 0x47 + 5 × stat + remainder.
    private const int NatureFirstEntry = 24;
    private const int FlavourFirstEntry = 0x41;
    private const int CharacteristicFirstEntry = 0x47;

    // The natures and flavours the fakes use, as the game numbers them; the stats in the order of the IVs.
    public const int JollyNature = 13;
    public const int SweetFlavour = 2;
    public const int NoFlavour = 5;
    public const int Attack = 1;
    public const int Speed = 3;
    private const int NoFlavourEntry = 0x46;

    private const uint PartyHeaderLength = 8;
    private const uint PokemonLength = 0xEC;
    private const int MaxTeam = 6;

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly FieldSystem _field;
    private readonly TeamGame _team;
    private readonly uint _processManagerAddress;
    private readonly uint _managerAddress;
    private readonly uint _argumentsAddress;
    private readonly uint _applicationAddress;
    private readonly uint _partyAddress;
    private readonly Dictionary<int, Datum> _data = new();
    private int _shown;
    private byte _page;

    public PokemonDataGame(FakeMemory memory, FakeRom rom, GameFrames frames, FieldSystem field, TeamGame team)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _field = field;
        _team = team;
        _processManagerAddress = memory.Allocate(ProcessManagerLength);
        _managerAddress = memory.Allocate(ManagerLength);
        _argumentsAddress = memory.Allocate(ArgumentsLength);
        _applicationAddress = memory.Allocate(ApplicationLength);
        _partyAddress = memory.Allocate(PartyHeaderLength + (MaxTeam * PokemonLength));
    }

    /// <summary>The words the fake game has for a characteristic; the scenarios hear the one of the Speed with remainder 0.</summary>
    public static string CharacteristicText(int stat, int remainder) =>
        stat == Speed && remainder == 0 ? "Le gusta correr." : $"Característica {stat} {remainder}.";

    /// <summary>0 while the Pokédex number is Sinnoh's.</summary>
    public uint PokedexMode { get; set; }

    /// <summary>The number each species has in Sinnoh's Pokédex, by species.</summary>
    public Dictionary<int, int> SinnohNumbers { get; } = new() { [387] = 387, [396] = 10 };

    /// <summary>Changes the game's memory after each frame is written, given where the arguments and the application are.</summary>
    public Action<FakeMemory, uint, uint>? Tamper { get; set; }

    public Datum this[int slot]
    {
        get
        {
            if (!_data.TryGetValue(slot, out var datum))
            {
                _data[slot] = datum = Datum.Of(_team[slot].Name);
            }

            return datum;
        }
    }

    /// <summary>The player chooses "Datos" on the team screen: the data fade in over two frames.</summary>
    public void Open(int slot)
    {
        WriteWords();
        _team.Appear(slot);
        _frames.ReleaseButtons();
        _shown = slot;
        _page = 0;
        Frame(FadingIn);
        Frame(Choosing);
    }

    public void ChangePage(ushort button, byte page)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        _page = page;
        Frame(Choosing);
        _frames.ReleaseButtons();
        Frame(Choosing);
    }

    /// <summary>Changing Pokémon takes two frames: the first has the new species with the old level and experience.</summary>
    public void ChangePokemon(ushort button, int slot)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        var old = _shown;
        _shown = slot;
        Frame(Choosing, levelFrom: old);
        // Not ReleaseButtons: its frame would show the half written screen twice.
        _frames.SetButtons(0, 0, 0);
        Frame(Choosing);
        Frame(Choosing);
    }

    /// <summary>The data fade out, their child goes and the team screen appears again.</summary>
    public void Close()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.B, Pad.B, Pad.B);
        Frame(FadingOut);
        _frames.ReleaseButtons();
        Frame(FadedOut);
        _memory.WriteUInt32(_processManagerAddress + 0x04, 0);
        _frames.Frame();
        _team.Appear(_shown);
    }

    /// <summary>A frame with the screen as it is, for a test of what the scenarios don't show.</summary>
    public void Stay() => Frame(Choosing);

    private void WriteWords()
    {
        _rom.AddText(TextsFile, DataBank, 6, "No");
        _rom.AddText(TextsFile, DataBank, 7, InformationTitle);
        _rom.AddText(TextsFile, DataBank, 22, "???");
        _rom.AddText(TextsFile, DataBank, 23, "Notas del entrenador");
        _rom.AddText(TextsFile, DataBank, 109, "Habilidades");
        _rom.AddText(TextsFile, DataBank, 126, "Estado");
        _rom.AddText(TextsFile, DataBank, 128, "Movimientos");
        _rom.AddText(TextsFile, DataBank, 157, "Movimientos de concurso");
        _rom.AddText(TextsFile, DataBank, 162, "Cerrar");
        _rom.AddText(TextsFile, DataBank, 179, "Cintas");
        for (var nature = 0; nature < 25; nature++)
        {
            _rom.AddText(TextsFile, DataBank, NatureFirstEntry + nature, $"Naturaleza {nature}.");
        }

        _rom.AddText(TextsFile, DataBank, NatureFirstEntry + JollyNature, "Naturaleza alegre.");
        _rom.AddText(TextsFile, DataBank, FlavourFirstEntry + SweetFlavour, "Le gustan los dulces.");
        _rom.AddText(TextsFile, DataBank, NoFlavourEntry, "No tiene gustos.");
        for (var stat = 0; stat < 6; stat++)
        {
            for (var remainder = 0; remainder < 5; remainder++)
            {
                _rom.AddText(TextsFile, DataBank, CharacteristicFirstEntry + (5 * stat) + remainder, CharacteristicText(stat, remainder));
            }
        }
        _rom.AddText(TextsFile, ItemNamesBank, 4, "Poké Ball");
        _rom.AddText(TextsFile, ItemNamesBank, 155, "Baya Aranja");
        _rom.AddText(TextsFile, TypeNamesBank, 0, "normal");
        _rom.AddText(TextsFile, TypeNamesBank, 2, "volador");
        _rom.AddText(TextsFile, TypeNamesBank, 12, "planta");

        var numbers = new byte[SpeciesCount * 2];
        foreach (var (species, number) in SinnohNumbers)
        {
            numbers[species * 2] = (byte)(number & 0xFF);
            numbers[(species * 2) + 1] = (byte)(number >> 8);
        }

        _rom.SetFile(SinnohNumbersFile, FakeRom.Archive(new[] { numbers }));
    }

    private void Frame(uint state, int? levelFrom = null)
    {
        Write(state, levelFrom ?? _shown);
        _frames.Frame();
    }

    private void Write(uint state, int levelSlot)
    {
        _memory.WriteUInt32(FieldSystemPointerAddress, _field.Address);
        _memory.WriteUInt32(_field.Address + 0x00, _processManagerAddress);
        _memory.Fill(_processManagerAddress, ProcessManagerLength);
        _memory.WriteUInt32(_processManagerAddress + 0x04, _managerAddress);
        _memory.Fill(_managerAddress, ManagerLength);
        _memory.WriteUInt32(_managerAddress + 0x10, 2);
        _memory.WriteUInt32(_managerAddress + 0x14, state);
        _memory.WriteUInt32(_managerAddress + 0x18, _argumentsAddress);
        _memory.WriteUInt32(_managerAddress + 0x1C, _applicationAddress);
        RunningScreen.Show(_memory, _applicationAddress);

        _memory.Fill(_argumentsAddress, ArgumentsLength);
        _memory.Write(_argumentsAddress + 0x11, 1);
        _memory.Write(_argumentsAddress + 0x12, 0);
        _memory.Write(_argumentsAddress + 0x13, (byte)_team.Count);
        _memory.Write(_argumentsAddress + 0x14, (byte)_shown);
        _memory.WriteUInt32(_argumentsAddress + 0x1C, PokedexMode);
        _memory.WriteUInt32(_argumentsAddress + 0x00, _partyAddress);
        WriteParty();

        var member = _team[_shown];
        var datum = this[_shown];
        var level = this[levelSlot];
        datum.SpeciesNameAddress ??= FakeStrings.Write(_memory, datum.SpeciesName);
        datum.TrainerAddress ??= FakeStrings.Write(_memory, datum.Trainer);
        datum.NicknameAddress ??= FakeStrings.Write(_memory, member.Name);
        _memory.Fill(_applicationAddress, ApplicationLength);
        _memory.WriteUInt32(_applicationAddress + 0x24C, _argumentsAddress);
        _memory.WriteUInt32(_applicationAddress + 0x250, datum.SpeciesNameAddress.Value);
        _memory.WriteUInt32(_applicationAddress + 0x254, datum.NicknameAddress.Value);
        _memory.WriteUInt32(_applicationAddress + 0x258, datum.TrainerAddress.Value);
        _memory.WriteUInt16(_applicationAddress + 0x25C, (ushort)datum.Species);
        _memory.WriteUInt16(_applicationAddress + 0x25E, (ushort)datum.HeldItem);
        _memory.Write(_applicationAddress + 0x260, (byte)datum.TypeOne);
        _memory.Write(_applicationAddress + 0x261, (byte)datum.TypeTwo);
        _memory.Write(_applicationAddress + 0x262, (byte)(_team[levelSlot].Level | (member.HidesGender ? 0x80 : 0)));
        _memory.Write(_applicationAddress + 0x263, (byte)(member.Gender | (datum.Ball << 2)));
        _memory.WriteUInt32(_applicationAddress + 0x264, datum.TrainerId);
        _memory.WriteUInt32(_applicationAddress + 0x268, level.Experience);
        _memory.WriteUInt32(_applicationAddress + 0x26C, level.LevelExperience);
        _memory.WriteUInt32(_applicationAddress + 0x270, level.NextLevelExperience);
        _memory.Write(_applicationAddress + 0x283, (byte)(datum.ShownNature ?? (int)(datum.Personality % 25)));
        _memory.Write(_applicationAddress + 0x29B, (byte)datum.Flavour);
        _memory.Write(_applicationAddress + 0x29C, datum.Markings);
        _memory.WriteUInt32(_applicationAddress + 0x2A0,
            (uint)member.Status | (datum.IsEgg ? 1u << 28 : 0) | (datum.Shiny ? 1u << 29 : 0) | (datum.Pokerus << 30));
        _memory.Write(_applicationAddress + 0x6A4, _page);
        Tamper?.Invoke(_memory, _argumentsAddress, _applicationAddress);
    }

    // The team as the game keeps it: two numbers and then the Pokémon, whose data are encrypted.
    private void WriteParty()
    {
        _memory.WriteUInt32(_partyAddress, MaxTeam);
        _memory.WriteUInt32(_partyAddress + 4, (uint)_team.Count);
        for (var slot = 0; slot < _team.Count; slot++)
        {
            var bytes = this[slot].Encrypted();
            var start = _partyAddress + PartyHeaderLength + (uint)(slot * PokemonLength);
            for (var at = 0; at < bytes.Length; at++)
            {
                _memory.Write(start + (uint)at, bytes[at]);
            }
        }
    }

    /// <summary>What the data show of a Pokémon beyond what the team screen does.</summary>
    public sealed class Datum
    {
        public int Species { get; set; }

        public string SpeciesName { get; set; } = string.Empty;

        public int TypeOne { get; set; }

        public int TypeTwo { get; set; }

        public int Ball { get; set; } = 4;

        public int HeldItem { get; set; }

        public string Trainer { get; set; } = "Lucas";

        // The screen shows its low 2 bytes.
        public uint TrainerId { get; set; } = 0x00070000 + 1234;

        public uint Experience { get; set; }

        public uint LevelExperience { get; set; }

        public uint NextLevelExperience { get; set; }

        public byte Markings { get; set; }

        public bool Shiny { get; set; }

        /// <summary>1 infected, 2 cured.</summary>
        public uint Pokerus { get; set; }

        /// <summary>Its nature is this mod 25 and the characteristic starts from this mod 6.</summary>
        public uint Personality { get; set; }

        /// <summary>HP, Attack, Defense, Speed, Special Attack and Special Defense, 0 to 31.</summary>
        public int[] Ivs { get; set; } = { 10, 10, 10, 10, 10, 10 };

        /// <summary>The nature the screen shows when it isn't the personality's, as for one that doesn't exist.</summary>
        public int? ShownNature { get; set; }

        /// <summary>The screen's favourite flavour: 0 to 4, 5 for none.</summary>
        public int Flavour { get; set; } = SweetFlavour;

        public bool IsEgg { get; set; }

        public bool Fateful { get; set; }

        /// <summary>The Pokémon's data are written with a checksum that doesn't add up, as when the game is changing them.</summary>
        public bool CorruptBlocks { get; set; }

        /// <summary>The Pokémon's bytes just as they are, for a real one: the fields above don't apply to its blocks.</summary>
        public byte[]? Raw { get; set; }

        /// <summary>The place an egg was got at; 0 when it wasn't one.</summary>
        public int EggPlace { get; set; }

        internal uint? SpeciesNameAddress { get; set; }

        internal uint? NicknameAddress { get; set; }

        internal uint? TrainerAddress { get; set; }

        /// <summary>The Pokémon as the game keeps its data: the blocks A to D, shuffled and encrypted.</summary>
        internal byte[] Encrypted()
        {
            if (Raw is not null)
            {
                return Raw;
            }

            var blocks = new byte[4 * EncryptedPokemon.BlockLength];
            BitConverter.GetBytes((ushort)Species).CopyTo(blocks, 0);
            var ivs = Ivs.Select((iv, stat) => (uint)iv << (5 * stat)).Aggregate(0u, (all, one) => all | one) | (IsEgg ? 1u << 30 : 0);
            BitConverter.GetBytes(ivs).CopyTo(blocks, EncryptedPokemon.BlockLength + 0x10);
            blocks[EncryptedPokemon.BlockLength + 0x18] = (byte)(Fateful ? 1 : 0);
            BitConverter.GetBytes((ushort)EggPlace).CopyTo(blocks, (3 * EncryptedPokemon.BlockLength) + 0x16);
            return EncryptedPokemon.Write(Personality, blocks, CorruptBlocks ? (ushort)1 : null);
        }

        // 9063: the nature jolly and the characteristic that starts from the Speed.
        internal static Datum Of(string name) => name == "Turtwig"
            ? new Datum { Species = 387, SpeciesName = name, TypeOne = 12, TypeTwo = 12, HeldItem = 155, Experience = 135, LevelExperience = 135, NextLevelExperience = 179, Personality = 9063, Ivs = new[] { 10, 10, 10, 20, 10, 10 } }
            : new Datum { Species = 396, SpeciesName = name, TypeOne = 0, TypeTwo = 2, Experience = 30, LevelExperience = 27, NextLevelExperience = 64, Personality = 40 };
    }
}
