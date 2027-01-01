using System.Collections.Generic;

namespace AccessiblePlatinum.Core;

/// <summary>The supported ROM versions, by game code and revision.</summary>
public static class RomVersions
{
    private static readonly Dictionary<(string GameCode, byte Revision), RomVersion> Supported = new()
    {
        // Pokémon Platinum, Spanish: game code CPUS, revision 0, read from the header of the user's ROM (2026-12-06).
        // Its address table was found on 2026-12-06 in memory dumps of the user's game, on BizHawk 2.11.1 (plan core/st-07, section 1):
        // the text printer slots are the only static pointer to the task whose printer points into a live text, and the pressed
        // buttons are at gSystem (0x021BF87C) + 0x48, found through its printTaskMgr. The screen's data is at gSystem + 0x04
        // (include/system.h), and on 2026-12-07 a trace of the user's game found Rowan's lists through it (plan core/st-09, section 1).
        // sFieldSystem is at 0x021C09DC, found on 2026-12-08 by tracing the user's game with the Bag open (plan core/st-27, section 1).
        // The main task manager is at gSystem + 0x18 (include/system.h), traced on 2026-12-13 (docs/implementation/forget-move-screen.md).
        // Rowan's screen is heap 82 (include/constants/heap.h); it waits for the touch on the Poké Ball in state 48, one more than the decompilation's 47: a trace of the
        // user's game on 2026-12-07 found it in the seven waits and nowhere else (plan core/st-10, section 1).
        [("CPUS", 0)] = new RomVersion(
            MessageId.GamePlatinum,
            MessageId.LanguageSpanish,
            "es",
            new AddressTable(textPrinterSlots: 0x021C06E0, pressedButtons: 0x021BF8C4, screenData: 0x021BF880, rowanHeap: 82, pokeBallWaitState: 48, fieldSystem: 0x021C09DC, mainTaskManager: 0x021BF894,
                // Traced on 2026-12-25 (docs/implementation/main-menu.md): the opening shares the title screen's overlay, so the function tells them apart.
                runningApplication: 0x02101F28, titleScreen: new GameApplication(overlay: 77, main: 0x021D103D), mainMenu: new GameApplication(overlay: 97, main: 0x0222C025),
                // The functions that draw the running screen, traced on 2026-12-27 (docs/implementation/pokemon-data-screen.md).
                screenDrawing: 0x021BF87C, pokemonDataDrawing: 0x0208C6A5, evolutionDrawing: 0x0207C5C1,
                // The Canalave Gym's walls and lifts, found on 2026-12-28 in a dump of the user's game in the gym (docs/implementation/canalave-gym.md).
                canalaveWalls: 0x0224D255, canalaveLifts: 0x0224CD88),
            // Its cartridge's numbers were found on 2026-12-08 by a script over the user's ROM (plan core/st-20, section 1):
            // msgdata/pl_msg.narc is file 379 and poketool/waza/pl_waza_tbl.narc file 420; the banks decode right as src/message.c says.
            // The actions menu's words were read the same day in the same way (plan core/st-21, section 1).
            new RomTable(
                textsFile: 379,
                moveDataFile: 420,
                moveNamesBank: 647,
                typeNamesBank: 624,
                // The species names are bank 412 (TEXT_BANK_SPECIES_NAME, generated/text_banks.txt of pret/pokeplatinum, commit 79f40c4),
                // read in the Spanish ROM on 2027-01-01: 496 entries, with species 1, 25, 54, 399 and 493 in their places.
                speciesNamesBank: 412,
                new BattleTexts(bank: 368, fight: 924, bag: 925, pokemon: 926, run: 927, actionsGoBack: 928, movesGoBack: 929, ball: 931, bait: 932, mud: 933),
                // The Bag's texts were traced the same way on 2026-12-08: bank 391 holds the descriptions, by item;
                // bank 7, entry 94, is what the Bag shows for the entry that closes it (plan core/st-27, section 1).
                new ItemTexts(descriptionsBank: 391, bagBank: 7, closeBagEntry: 94, namesBank: 392),
                // Found in the user's ROM on 2026-12-10 (plan core/st-43, section 1).
                landDataFile: 321,
                // Found in the user's ROM on 2026-12-11 (docs/implementation/shop-menu.md).
                itemDataFile: 377,
                // TEXT_BANK_PARTY_MENU and its button's word, from the decompilation (docs/implementation/party-screen.md).
                // The panels' words, traced in the user's game on 2026-12-27.
                teamTexts: new TeamTexts(bank: 453, leaveEntry: 1, ableEntry: 175, unableEntry: 176, learnedEntry: 177, stoneWorksEntry: 178, stoneFailsEntry: 179),
                // The moves' descriptions and the forget-move screen's words (docs/implementation/forget-move-screen.md).
                moveDescriptionsBank: 646,
                forgetMoveTexts: new ForgetMoveTexts(bank: 3, physical: 54, status: 55, special: 56, confirm: 58, confirmNew: 59, hmWarning: 60),
                // The switch screen's question and buttons, in the same bank (docs/implementation/battle-switch-screen.md).
                battleSwitchTexts: new BattleSwitchTexts(bank: 3, question: 6, change: 15, data: 18, moves: 19),
                // The battle Bag's button that uses an item and the label of the item used last: entries 31 and 8 of bank 2
                // (docs/implementation/battle-bag-screen.md).
                battleBagTexts: new BattleBagTexts(bank: 2, use: 31, lastUsed: 8),
                // New Game's warning (docs/implementation/main-menu.md).
                mainMenuTexts: new MainMenuTexts(bank: 14, warning: 5),
                // The data screen's words and Sinnoh's Pokédex numbers (docs/implementation/pokemon-data-screen.md); the titles
                // of the pages and the words of the unknown number and of no item are entries of its bank.
                new PokemonDataTexts(bank: 455, informationTitle: 7, notesTitle: 23, statsTitle: 109, conditionTitle: 126, movesTitle: 128,
                    contestMovesTitle: 157, ribbonsTitle: 179, leaveEntry: 162, noItemEntry: 6, unknownNumberEntry: 22, sinnohNumbersFile: 387,
                    // The notes' sentences, in the data screen's bank: nature 24 + n, flavour 0x41 + f (0x46 for none) and
                    // characteristic 0x47 + 5 × stat + remainder (unk_02092494.c; docs/implementation/pokemon-data-screen.md).
                    natureFirstEntry: 24, flavourFirstEntry: 0x41, noFlavourEntry: 0x46, characteristicFirstEntry: 0x47,
                    // The moves page's label of the entry that leaves the selection (docs/implementation/pokemon-data-screen.md).
                    moveCancelEntry: 146,
                    // The warning of an HM move on the page to choose a move to forget (docs/implementation/pokemon-data-screen.md).
                    hmWarningEntry: 156,
                    // When and where it was met: the sixteen sentences are entries 49 to 64 of the data screen's bank, and the months
                    // and places are in the banks of generated/text_banks.txt minus one (docs/implementation/pokemon-data-screen.md).
                    met: new MetTexts(monthNamesBank: 414, locationNamesBank: 433, eventNamesBank: 434, specialNamesBank: 435,
                        firstSentenceEntry: 49, mysteryZoneEntry: 12, unknownEventEntry: 2),
                    // The stats page: its labels are entries 110 to 116 of the same bank, and the abilities' names and
                    // descriptions are the banks of generated/text_banks.txt minus one (docs/implementation/pokemon-data-screen.md).
                    skills: new SkillsTexts(labelFirstEntry: 110, abilityNamesBank: 610, abilityDescriptionsBank: 612)),
                // Fly's question, entry 0 of the region map's bank, read in the Spanish ROM on 2026-12-26
                // (docs/implementation/region-map.md).
                regionMapTexts: new RegionMapTexts(bank: 615, flyQuestion: 0),
                // Found in the user's ROM on 2026-12-27 (docs/implementation/party-screen.md).
                speciesDataFile: 396,
                evolutionsFile: 392)),
    };

    /// <summary>The supported version with this game code and revision; null when there is none.</summary>
    public static RomVersion? Find(string gameCode, byte revision) =>
        Supported.TryGetValue((gameCode, revision), out var version) ? version : null;
}
