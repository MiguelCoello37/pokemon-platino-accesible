using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The main menu and New Game's warning, through every state of its application, and the saved game's data it shows.
/// Offsets and states are plain numbers on purpose, as for the header (docs/implementation/main-menu.md).
/// </summary>
public sealed class MainMenuGame : IMenuGame
{
    private const uint Overlay = 97;
    private const uint Main = 0x0222C025;

    private const uint StateLoading = 0;
    private const uint StateTakingKeys = 5;
    private const uint StateWarning = 6;
    private const uint StateLeaving = 7;
    private const uint StateFading = 8;

    private const uint AlertsNone = 15;
    private const uint AlertsOpening = 16;
    private const uint AlertsAsking = 17;
    private const uint AlertsShowing = 18;
    private const uint AlertsClosing = 19;

    private const int OptionCount = 8;
    private const int ContinueOption = 0;

    private const uint DataLength = 0x140;
    private const uint TrainerLength = 0x20;
    private const uint PlayTimeLength = 0x10;
    private const uint PokedexLength = 0x400;
    private const uint SeenOffset = 0x44;
    private const int SeenLength = 64;
    private const uint HasNationalOffset = 0x31B;

    // What the game's warning has that speech must take care of: color codes around it.
    private static readonly ushort[] RedColor = { 0xFFFE, 0xFF00, 1, 1 };
    private static readonly ushort[] NoColor = { 0xFFFE, 0xFF00, 1, 0 };

    private const int TextsFile = 379;
    private const int WarningBank = 14;
    private const int WarningEntry = 5;
    private const int SinnohNumbersFile = 387;
    private const int SpeciesCount = 500;

    // A species seen that has no number in Sinnoh's Pokédex, so it isn't counted.
    private const int SeenOutsideSinnoh = 200;

    private static readonly Dictionary<string, int> Names = new()
    {
        ["CONTINUAR"] = ContinueOption,
        ["PARTIDA NUEVA"] = 1,
        ["REGALO MISTERIOSO"] = 2,
        ["CONECTAR CON RANGER"] = 3,
        ["TRANSFERIR"] = 4,
        ["CONECTAR CON Wii"] = 5,
        ["CONFIG. DE LA CWF DE NINTENDO"] = 6,
        ["CONFIGURACIÓN DE MENSAJES DE Wii"] = 7,
    };

    private readonly FakeMemory _memory;
    private readonly FakeRom _rom;
    private readonly GameFrames _frames;
    private readonly ApplicationManager _application;
    private readonly uint _dataAddress;
    private readonly uint _trainerAddress;
    private readonly uint _playTimeAddress;
    private readonly uint _pokedexAddress;
    private readonly uint _backgroundAddress;
    private readonly SortedSet<int> _shown = new();
    private int _focused;
    private bool _warning;

    public MainMenuGame(FakeMemory memory, FakeRom rom, GameFrames frames, ApplicationManager application)
    {
        _memory = memory;
        _rom = rom;
        _frames = frames;
        _application = application;
        _dataAddress = memory.Allocate(DataLength);
        _trainerAddress = memory.Allocate(TrainerLength);
        _playTimeAddress = memory.Allocate(PlayTimeLength);
        _pokedexAddress = memory.Allocate(PokedexLength);
        _backgroundAddress = memory.Allocate(DataLength);
    }

    public bool IsOnScreen { get; private set; }

    public string? Selected => Names.Single(name => name.Value == _focused).Key;

    public bool HasPokedex { get; set; } = true;

    /// <summary>The Game Boy Advance game inserted, as the game numbers it: 0 none.</summary>
    public uint AdvanceGame { get; set; }

    public uint DataAddress => _dataAddress;

    /// <summary>The player gets the national Pokédex.</summary>
    public void GiveNationalPokedex() => _memory.Write(_pokedexAddress + HasNationalOffset, 1);

    public uint TrainerAddress => _trainerAddress;

    public int Badges { get; private set; }

    public void SetOptions(params string[] options)
    {
        _shown.Clear();
        foreach (var option in options)
        {
            Show(option);
        }
    }

    public void Show(string option) => _shown.Add(NumberOf(option));

    public void Save(string player, int hours, int minutes, int badges, int seen)
    {
        var characters = TextBoxGame.Page(player).Append((ushort)0xFFFF).ToList();
        _memory.Fill(_trainerAddress, TrainerLength);
        for (var i = 0; i < characters.Count; i++)
        {
            _memory.WriteUInt16(_trainerAddress + (2 * (uint)i), characters[i]);
        }

        _memory.Fill(_playTimeAddress, PlayTimeLength);
        _memory.WriteUInt16(_playTimeAddress, (ushort)hours);
        _memory.Write(_playTimeAddress + 2, (byte)minutes);
        Badges = badges;
        WriteSeen(seen);
    }

    /// <summary>The warning as the game writes it: line breaks, an empty line, color codes and no stop between the two buttons.</summary>
    public void SetWarning(string spoken)
    {
        var written = spoken.Replace("! ", "!\n\n").Replace(". Botón B", "\nBotón B").Replace(". ", ".\n");
        var characters = RedColor.Concat(TextBoxGame.Page(written.Split('\n'))).Concat(NoColor).ToList();
        _rom.AddCharacters(TextsFile, WarningBank, WarningEntry, characters);
    }

    public void Appear(string? selected, bool keepPage)
    {
        _focused = NumberOf(MenuAppearance.RequireOption(selected, keepPage, "main menu"));
        _warning = false;
        _frames.ReleaseButtons();
        RunningScreen.Show(_memory, _backgroundAddress);
        Frame(StateLoading, AlertsNone);
        Frame(StateFading, AlertsNone);
        Frame(StateTakingKeys, AlertsNone);
        IsOnScreen = true;
    }

    public void Press(ushort button, string selected)
    {
        _frames.ReleaseButtons();
        _focused = NumberOf(selected);
        _frames.SetButtons(button, button, button);
        Frame(StateTakingKeys, AlertsNone);
    }

    /// <summary>A frame of the menu as it is now, with no press.</summary>
    public void Refresh() => Frame(StateTakingKeys, AlertsNone);

    /// <summary>A notice of a Mystery Gift comes up over the menu.</summary>
    public void ShowNotice() => Frame(StateTakingKeys, AlertsOpening);

    /// <summary>A on New Game: a few frames between the option and the warning, then the warning.</summary>
    public void ChooseAndShowWarning()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.A, Pad.A, Pad.A);
        Frame(StateWarning, AlertsNone);
        _frames.SetButtons(0, Pad.A, 0);
        Frame(StateWarning, AlertsOpening);
        Frame(StateWarning, AlertsAsking);
        Frame(StateWarning, AlertsShowing);
        _warning = true;
    }

    public void GoBackFromWarning()
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(Pad.B, Pad.B, Pad.B);
        Frame(StateWarning, AlertsClosing);
        _frames.SetButtons(0, Pad.B, 0);
        Frame(StateWarning, AlertsClosing);
        Frame(StateWarning, AlertsNone);
        Frame(StateTakingKeys, AlertsNone);
        _warning = false;
    }

    /// <summary>The menu, or from the warning the whole screen, is left.</summary>
    public void Close(ushort button)
    {
        _frames.ReleaseButtons();
        _frames.SetButtons(button, button, button);
        if (_warning)
        {
            Frame(StateWarning, AlertsClosing);
            Frame(StateWarning, AlertsNone);
            Frame(StateFading, AlertsNone);
        }
        else
        {
            Frame(StateLeaving, AlertsNone);
        }

        _frames.SetButtons(0, button, 0);
        _application.None();
        _frames.Frame();
        IsOnScreen = false;
    }

    private static int NumberOf(string option) =>
        Names.TryGetValue(option, out var number) ? number : throw new ArgumentException($"\"{option}\" isn't an option of the main menu");

    private void Frame(uint state, uint alerts)
    {
        Write(alerts);
        _application.Run(Overlay, Main, state, _dataAddress);
        _frames.Frame();
    }

    private void Write(uint alerts)
    {
        _memory.Fill(_dataAddress, DataLength);
        _memory.WriteUInt32(_dataAddress + 0x08, _pokedexAddress);
        _memory.WriteUInt32(_dataAddress + 0x0C, _trainerAddress);
        _memory.WriteUInt32(_dataAddress + 0x10, _playTimeAddress);
        _memory.WriteUInt32(_dataAddress + 0x24, AdvanceGame);
        _memory.WriteUInt32(_dataAddress + 0x4C, HasPokedex ? 1u : 0u);
        _memory.WriteUInt32(_dataAddress + 0x50, (uint)Badges);
        _memory.WriteUInt32(_dataAddress + 0x54, (uint)_focused);
        for (var option = 0; option < OptionCount; option++)
        {
            _memory.WriteUInt32(_dataAddress + 0xDC + (4 * (uint)option), _shown.Contains(option) ? (uint)option + 1 : 0u);
        }

        _memory.WriteUInt32(_dataAddress + 0x12C, alerts);
        _memory.WriteUInt32(_dataAddress + 0x130, 0);
    }

    // Species 1 to `seen` count; so do not one outside Sinnoh and the bits past the last species.
    private void WriteSeen(int seen)
    {
        var bits = new byte[SeenLength];
        foreach (var species in Enumerable.Range(1, seen).Append(SeenOutsideSinnoh).Concat(Enumerable.Range(494, 512 - 494 + 1)))
        {
            bits[(species - 1) / 8] |= (byte)(1 << ((species - 1) % 8));
        }

        _memory.Fill(_pokedexAddress, PokedexLength);
        for (var i = 0; i < SeenLength; i++)
        {
            _memory.Write(_pokedexAddress + SeenOffset + (uint)i, bits[i]);
        }

        _memory.Write(_pokedexAddress + HasNationalOffset, 0);

        var numbers = new byte[SpeciesCount * 2];
        for (var species = 1; species <= seen; species++)
        {
            numbers[species * 2] = (byte)(species & 0xFF);
            numbers[(species * 2) + 1] = (byte)(species >> 8);
        }

        _rom.SetFile(SinnohNumbersFile, FakeRom.Archive(new[] { numbers }));
    }
}
