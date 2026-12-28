using System;
using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// The menus the suite's menu steps act on, by the name the scenarios give them.
/// Registering a menu is one entry in the table and its name in <see cref="Pattern"/>.
/// </summary>
public sealed class Menus
{
    /// <summary>The names of the table, as the parameter type of the steps matches them.</summary>
    public const string Pattern = "(list of moves to forget|start menu|overworld's Yes/No|Bag|list|actions menu|moves menu|conversation's option list|clerk's menu|main menu|evolution's Yes/No|team screen's Yes/No)";

    private const string List = "list";

    private readonly IReadOnlyDictionary<string, IMenuGame> _table;

    public Menus(StartMenuGame startMenu, OverworldYesNoGame yesNo, BagGame bag, ListGame list, ActionsMenuGame actionsMenu, MovesMenuGame movesMenu, ConversationListGame conversationList, ShopGame shop, ForgetMoveGame forgetMove, MainMenuGame mainMenu, EvolutionYesNoGame evolutionYesNo, TeamYesNoGame teamYesNo)
    {
        _table = new Dictionary<string, IMenuGame>
        {
            ["start menu"] = startMenu,
            ["overworld's Yes/No"] = yesNo,
            ["Bag"] = bag,
            [List] = list,
            ["actions menu"] = actionsMenu,
            ["moves menu"] = movesMenu,
            ["conversation's option list"] = conversationList,
            ["clerk's menu"] = shop,
            ["list of moves to forget"] = forgetMove,
            ["main menu"] = mainMenu,
            ["evolution's Yes/No"] = evolutionYesNo,
            ["team screen's Yes/No"] = teamYesNo,
        };
    }

    public IEnumerable<string> Names => _table.Keys;

    public IMenuGame Named(string name) =>
        _table.TryGetValue(name, out var menu) ? menu : throw new ArgumentException($"No menu is registered as \"{name}\"");

    /// <summary>No menu on screen means a step ran before its menu appeared: the list is what the steps always fell back to.</summary>
    public IMenuGame OnScreen => _table.Values.FirstOrDefault(menu => menu.IsOnScreen) ?? _table[List];
}
