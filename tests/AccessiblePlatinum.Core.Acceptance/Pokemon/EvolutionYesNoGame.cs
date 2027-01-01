using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// An evolution asking a Yes/No: the function that draws the evolution, its data with its layers and its `Menu`,
/// and the menu's window. Plain numbers, as in every fake (docs/implementation/pokemon-data-screen.md, "Choosing a
/// move to forget").
/// </summary>
public sealed class EvolutionYesNoGame : IMenuGame
{
    private const uint Drawing = 0x0207C5C1;
    private const uint DataLength = 0x70;
    private const uint MenuLength = 0x18;
    private const uint WindowLength = 0x10;
    private const uint OptionsLength = 0x100;

    private readonly FakeMemory _memory;
    private readonly TextBoxGame _game;
    private readonly GameFrames _frames;
    private readonly uint _evolution;
    private readonly uint _menu;
    private readonly uint _window;
    private readonly uint _options;
    private readonly uint _bgConfig;
    private IReadOnlyList<string> _answers = Array.Empty<string>();
    private int _selected;

    public EvolutionYesNoGame(FakeMemory memory, TextBoxGame game, GameFrames frames)
    {
        _memory = memory;
        _game = game;
        _frames = frames;
        _evolution = memory.Allocate(DataLength);
        _menu = memory.Allocate(MenuLength);
        _window = memory.Allocate(WindowLength);
        _options = memory.Allocate(OptionsLength);
        _bgConfig = memory.Allocate(0x100);
    }

    public bool IsOnScreen { get; private set; }

    public string Selected => _answers[_selected];

    public void Appear(IReadOnlyList<string> options, int selected)
    {
        if (_game.IsWriting)
        {
            _game.KeepPageOnScreenUnderAMenu();
        }

        _frames.ReleaseButtons();
        _answers = options;
        _selected = selected;
        FakeOptions.Write(_memory, _options, options);
        WriteData();
        WriteMenu();
        WriteWindow(open: true);
        RunningScreen.Show(_memory, _evolution, Drawing);
        _frames.Frame();
        IsOnScreen = true;
    }

    public void Appear(string? selected, bool keepPage) =>
        Appear(_answers, IndexOf(MenuAppearance.RequireOption(selected, keepPage, "evolution's Yes/No")));

    public void Press(ushort button, string selected)
    {
        _frames.ReleaseButtons();
        _selected = IndexOf(selected);
        WriteMenu();
        _frames.SetButtons(button, button, button);
        _frames.Frame();
    }

    public void Close(ushort button) => Answer(button, page: null);

    /// <summary>The window has no layers in the frame of the answer and the `Menu` stays pointed at, reused 2 frames later.</summary>
    public void Answer(ushort button, IReadOnlyList<ushort>? page)
    {
        _frames.ReleaseButtons();
        WriteWindow(open: false);
        _frames.SetButtons(button, button, button);
        _frames.Frame();
        IsOnScreen = false;

        _frames.SetButtons(0, button, 0);
        _frames.Frame();
        _memory.Fill(_menu, MenuLength);
        if (page is not null)
        {
            _game.StartPage(page, written: 1);
        }

        _frames.Frame();
    }

    private int IndexOf(string option)
    {
        var index = _answers.ToList().IndexOf(option);
        return index >= 0 ? index : throw new ArgumentException($"\"{option}\" isn't one of the Yes/No's options");
    }

    // EvolutionData: its BgConfig at 0x00, the Yes/No's Menu at 0x40. The rest isn't zero.
    private void WriteData()
    {
        _memory.Fill(_evolution, DataLength);
        _memory.WriteUInt32(_evolution + 0x00, _bgConfig);
        _memory.WriteUInt32(_evolution + 0x40, _menu);
    }

    private void WriteMenu()
    {
        _memory.Fill(_menu, MenuLength);
        _memory.WriteUInt32(_menu + 0x00, _options);
        _memory.WriteUInt32(_menu + 0x04, _window);
        _memory.Write(_menu + 0x0A, (byte)_answers.Count);
        _memory.Write(_menu + 0x15, (byte)_selected);
    }

    private void WriteWindow(bool open)
    {
        _memory.Fill(_window, WindowLength);
        _memory.WriteUInt32(_window + 0x00, open ? _bgConfig : 0);
    }
}
