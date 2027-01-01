using System;

namespace AccessiblePlatinum.Core;

/// <summary>
/// How the PC's menus and messages are said (ST-70): an option is the game's label and its position, a mark is our name
/// with whether it is set; a message is the game's own text, from its formatted string. Messages heard are the ones the
/// story lists, by their id in the box messages (plan core/st-70, D3).
/// </summary>
internal sealed class PcMenuSentence
{
    // Decompilation: BoxMessageID of pret/pokeplatinum at 79f40c4 (docs/implementation/pc-boxes.md).
    private const uint MarksMessage = 1;
    private const uint ReleaseQuestion = 2;
    private const uint Released = 3;
    private const uint Goodbye = 4;
    private const uint LastPokemon = 6;
    private const uint BoxFull = 13;
    private const uint WhichBox = 19;
    private const uint BallCapsule = 29;
    private const uint Mail = 30;
    private const uint Egg = 31;
    private const uint CameBack = 32;
    private const uint AfterCameBack = 33;

    // The menus' labels: entry 24 plus the item of the text bank 18; the marks are pictures, items from 0x38.
    private const int LabelsBank = 18;
    private const int FirstLabelEntry = 24;
    private const int FirstMarkItem = 0x38;
    private const int MarkCount = 6;

    private static readonly MessageId[] MarkNames =
    {
        MessageId.PcMarkCircle, MessageId.PcMarkTriangle, MessageId.PcMarkSquare,
        MessageId.PcMarkHeart, MessageId.PcMarkStar, MessageId.PcMarkDiamond,
    };

    private static readonly uint[] Heard =
    {
        MarksMessage, ReleaseQuestion, Released, Goodbye, LastPokemon, BoxFull, WhichBox, BallCapsule, Mail, Egg, CameBack, AfterCameBack,
    };

    private readonly RomWords _words;
    private readonly string _language;

    public PcMenuSentence(RomWords words, string language)
    {
        _words = words;
        _language = language;
    }

    /// <summary>Whether the game's message is one the story has the player hear.</summary>
    public static bool IsHeard(uint id) => Array.IndexOf(Heard, id) >= 0;

    /// <summary>The selected option and its position; null when its label can't be read.</summary>
    public string? Option(PcMenuView menu)
    {
        var item = menu.SelectedItem;
        var option = IsMark(menu, item) ? Mark(menu, item - FirstMarkItem) : _words.Text(LabelsBank, FirstLabelEntry + item);
        return option is null ? null : Messages.Text(MessageId.ListOption, _language, option, menu.Selected + 1, menu.Items.Count);
    }

    /// <summary>The message as the game wrote it; null when its characters can't be read.</summary>
    public string? Message(PcMessageView message) =>
        message.Text is { } text ? GameText.Speech(text, 0, text.Length) : null;

    /// <summary>
    /// The message and then the option of the menu under it. The game's messages end their sentence (a question, a full
    /// stop); one that doesn't gets a full stop before the option.
    /// </summary>
    public string Asked(string message, string option) =>
        Messages.Text(EndsASentence(message) ? MessageId.Asked : MessageId.Sentences, _language, message, option);

    private static bool EndsASentence(string message) =>
        message.Length > 0 && ".?!:".IndexOf(message[message.Length - 1]) >= 0;

    private static bool IsMark(PcMenuView menu, int item) =>
        menu.Kind == PcMenuKind.Marks && item >= FirstMarkItem && item < FirstMarkItem + MarkCount;

    private string Mark(PcMenuView menu, int mark)
    {
        var state = Messages.Text(menu.IsMarkSet(mark) ? MessageId.PcMarkSet : MessageId.PcMarkUnset, _language);
        return Messages.Text(MessageId.Joined, _language, Messages.Text(MarkNames[mark], _language), state);
    }
}
