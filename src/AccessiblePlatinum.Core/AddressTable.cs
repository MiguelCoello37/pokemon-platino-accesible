namespace AccessiblePlatinum.Core;

/// <summary>
/// Where things live in one ROM version's memory, and the numbers the game gives
/// them there. One entry for each thing a story needs to read; each entry is
/// named, and cites where it comes from.
/// </summary>
public sealed class AddressTable
{
    public AddressTable(uint textPrinterSlots, uint pressedButtons, uint screenData, uint rowanHeap, uint pokeBallWaitState, uint fieldSystem, uint mainTaskManager, uint runningApplication, GameApplication titleScreen, GameApplication mainMenu, uint screenDrawing, uint pokemonDataDrawing, uint evolutionDrawing, uint canalaveWalls, uint canalaveLifts)
    {
        RunningApplication = runningApplication;
        TitleScreen = titleScreen;
        MainMenu = mainMenu;
        TextPrinterSlots = textPrinterSlots;
        PressedButtons = pressedButtons;
        ScreenData = screenData;
        RowanHeap = rowanHeap;
        PokeBallWaitState = pokeBallWaitState;
        FieldSystem = fieldSystem;
        MainTaskManager = mainTaskManager;
        ScreenDrawing = screenDrawing;
        PokemonDataDrawing = pokemonDataDrawing;
        EvolutionDrawing = evolutionDrawing;
        CanalaveWalls = canalaveWalls;
        CanalaveLifts = canalaveLifts;
    }

    /// <summary>
    /// The game's eight text printer slots (`sTextPrinterTasks` in pret/pokeplatinum's
    /// src/text.c): each holds the address of a text printer's task, or 0 when free.
    /// </summary>
    public uint TextPrinterSlots { get; }

    /// <summary>The buttons the game sees pressed on this frame (`gSystem.pressedKeys`).</summary>
    public uint PressedButtons { get; }

    /// <summary>
    /// The function the running screen gave the game to draw it (`gSystem.vblankCallback`, just before
    /// <see cref="ScreenData"/>); 0 between screens.
    /// </summary>
    public uint ScreenDrawing { get; }

    /// <summary>The function that draws the Pokémon data (`PokemonSummaryScreenVBlank`), in the game's fixed code.</summary>
    public uint PokemonDataDrawing { get; }

    /// <summary>The function that draws an evolution (`Evolution_VBlankCallback`), in the game's fixed code.</summary>
    public uint EvolutionDrawing { get; }

    /// <summary>
    /// The data of the screen the game is running (`gSystem.vblankCallbackData`): the
    /// address of that screen's own structure, such as Rowan's while he speaks.
    /// </summary>
    public uint ScreenData { get; }

    /// <summary>
    /// The heap of Rowan's screen (`HEAP_ID_ROWAN_INTRO` in pret/pokeplatinum's
    /// include/constants/heap.h), which his structure keeps first. Heaps are numbered
    /// in a list the ROM versions may not share.
    /// </summary>
    public uint RowanHeap { get; }

    /// <summary>
    /// The state in which Rowan's screen waits for a touch on the Poké Ball
    /// (`RI_STATE_PKBL_WAIT_INPUT` in pret/pokeplatinum's src/applications/rowan_intro/rowan_intro_app.c).
    /// Its number belongs to the ROM version: the states before it differ between them.
    /// </summary>
    public uint PokeBallWaitState { get; }

    /// <summary>
    /// The pointer to the game's `FieldSystem` (`sFieldSystem` in pret/pokeplatinum's src/field_system.c),
    /// which leads to the screens run over the overworld, such as the Bag (plan core/st-27, section 1).
    /// </summary>
    public uint FieldSystem { get; }

    /// <summary>
    /// The pointer to the game's main task manager (`gSystem.mainTaskMgr`), whose tasks hold some screens
    /// (docs/implementation/forget-move-screen.md).
    /// </summary>
    public uint MainTaskManager { get; }

    /// <summary>The running application: its overlay, then the pointer to its manager (`sApplication` in pret/pokeplatinum's src/main.c).</summary>
    public uint RunningApplication { get; }

    /// <summary>The title screen's application (docs/implementation/main-menu.md).</summary>
    public GameApplication TitleScreen { get; }

    /// <summary>The main menu's application (docs/implementation/main-menu.md).</summary>
    public GameApplication MainMenu { get; }

    /// <summary>
    /// The walls of the Canalave Gym's floors (`sCanalaveGymCollisionMaps` in pret/pokeplatinum's
    /// src/overlay008/gym_features.c), there while the gym is on screen (docs/implementation/canalave-gym.md).
    /// </summary>
    public uint CanalaveWalls { get; }

    /// <summary>The table of the Canalave Gym's lifts (`sCanalavePlatformPaths`, in the same place).</summary>
    public uint CanalaveLifts { get; }
}
