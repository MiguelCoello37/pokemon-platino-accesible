namespace AccessiblePlatinum.Core;

/// <summary>
/// The Pokémon data opened to choose a move to forget outside a battle, told by their mode whoever opened them
/// (pret/pokeplatinum, commit 79f40c4: applications/pokemon_summary_screen; docs/implementation/pokemon-data-screen.md,
/// "Choosing a move to forget").
/// </summary>
internal static class LearnMoveScreen
{
    private const byte LearnMoveMode = 2;

    // PokemonSummary: the number of the move to learn (2 bytes).
    private const int ToLearnOffset = 0x18;

    // PokemonSummaryScreen: the String it writes the description and the warning with.
    private const uint TextOffset = 0x694;

    /// <summary>The page on screen; null when there is none, or when anything but the last text can't be read.</summary>
    public static LearnMoveView? Find(IMemory memory, AddressTable addresses)
    {
        var arguments = new byte[PokemonDataScreen.ArgumentsLength];
        var fields = new byte[PokemonDataScreen.FieldsLength];
        if (DrawnScreen.Find(memory, addresses, addresses.PokemonDataDrawing) is not { } screen
            || !MainRam.TryReadPointer(memory, screen + PokemonDataScreen.ArgumentsPointerOffset, out var opened)
            || !memory.TryReadBytes(opened, arguments)
            || arguments[PokemonDataScreen.ModeOffset] != LearnMoveMode
            || !memory.TryReadByte(screen + PokemonDataScreen.PageOffset, out var page)
            || (PokemonDataPage)page is not (PokemonDataPage.Moves or PokemonDataPage.ContestMoves)
            || !memory.TryReadByte(screen + MovesPageReader.CursorOffset, out var cursor)
            || cursor > LearnMoveView.FifthEntry
            || !memory.TryReadBytes(screen + PokemonDataScreen.FieldsOffset, fields))
        {
            return null;
        }

        return new LearnMoveView((PokemonDataPage)page, cursor, MovesPageReader.ReadMoves(fields),
            LittleEndian.UInt16(arguments, ToLearnOffset),
            MainRam.TryReadPointer(memory, screen + TextOffset, out var text) ? GameString.Read(memory, text) : null);
    }
}
