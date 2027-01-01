namespace AccessiblePlatinum.Core;

/// <summary>The project's own messages; their text, per language, is in <see cref="Messages"/>.</summary>
public enum MessageId
{
    MemoryUnreadable,
    SpeechUnavailable,

    /// <summary>Arguments: the required version, the folder.</summary>
    EmulatorMissing,

    /// <summary>Arguments: the version found, the required version.</summary>
    EmulatorWrongVersion,
    ChooseRom,
    RomNotChosen,
    EmulatorNotStarted,

    /// <summary>Arguments: the game's name, the language's name.</summary>
    VersionReady,

    /// <summary>Arguments: the game code, spelled letter by letter; the revision.</summary>
    VersionUnsupported,
    GamePlatinum,
    LanguageSpanish,

    /// <summary>Arguments: the option's text, its position from 1, how many options the list has.</summary>
    ListOption,

    /// <summary>Arguments: the option's text, its row from 1, its column from 1.</summary>
    OptionInColumns,

    /// <summary>Arguments: the player's name, the only text the game writes on the start menu's trainer card option.</summary>
    TrainerCardOption,

    NothingToTouch,

    /// <summary>Arguments: two parts of what is said, in order: a place's name and its steps, the steps one way and the other, or a category's name and how many of the map's places it holds.</summary>
    Joined,

    /// <summary>Arguments: two sentences that end in their own full stop, in order.</summary>
    StoppedSentences,

    /// <summary>Arguments: a place's name, its number among the places of the map with that name.</summary>
    PlaceNumbered,

    /// <summary>Arguments: the name of the map a connection leads to, its access's number among those to that map.</summary>
    AccessNumbered,

    /// <summary>Arguments: how many steps.</summary>
    StepsLeft,

    /// <summary>Arguments: how many steps.</summary>
    StepsRight,

    /// <summary>Arguments: how many steps.</summary>
    StepsUp,

    /// <summary>Arguments: how many steps.</summary>
    StepsDown,

    /// <summary>A jump over a ledge to the left, said as a stretch of the way (ST-44); no arguments.</summary>
    JumpLeft,

    /// <summary>A jump over a ledge to the right, said as a stretch of the way (ST-44); no arguments.</summary>
    JumpRight,

    /// <summary>A jump over a ledge going up, said as a stretch of the way (ST-44); no arguments.</summary>
    JumpUp,

    /// <summary>A jump over a ledge going down, said as a stretch of the way (ST-44); no arguments.</summary>
    JumpDown,

    /// <summary>The step to the left that leaves a surfing player on land, said as a stretch of the way (ST-83); no arguments.</summary>
    AshoreLeft,

    /// <summary>The step to the right that leaves a surfing player on land (ST-83); no arguments.</summary>
    AshoreRight,

    /// <summary>The step up that leaves a surfing player on land (ST-83); no arguments.</summary>
    AshoreUp,

    /// <summary>The step down that leaves a surfing player on land (ST-83); no arguments.</summary>
    AshoreDown,

    /// <summary>Starting to surf to the left (ST-84); no arguments.</summary>
    SurfLeft,

    /// <summary>Starting to surf to the right (ST-84); no arguments.</summary>
    SurfRight,

    /// <summary>Starting to surf up (ST-84); no arguments.</summary>
    SurfUp,

    /// <summary>Starting to surf down (ST-84); no arguments.</summary>
    SurfDown,

    /// <summary>A slide over ice to the left, said as a stretch of the way, without its tiles (ST-97); no arguments.</summary>
    SlideLeft,

    /// <summary>A slide over ice to the right (ST-97); no arguments.</summary>
    SlideRight,

    /// <summary>A slide over ice going up (ST-97); no arguments.</summary>
    SlideUp,

    /// <summary>A slide over ice going down (ST-97); no arguments.</summary>
    SlideDown,

    /// <summary>Slides to the left in a row, each with its own push (ST-97). Arguments: how many.</summary>
    SlideLeftTimes,

    /// <summary>Slides to the right in a row (ST-97). Arguments: how many.</summary>
    SlideRightTimes,

    /// <summary>Slides going up in a row (ST-97). Arguments: how many.</summary>
    SlideUpTimes,

    /// <summary>Slides going down in a row (ST-97). Arguments: how many.</summary>
    SlideDownTimes,

    /// <summary>A gym lift that takes the player to a floor above (ST-91); no arguments.</summary>
    LiftGoesUp,

    /// <summary>A gym lift that takes the player to a floor below (ST-91); no arguments.</summary>
    LiftGoesDown,

    /// <summary>A gym lift that slides to the left (ST-91); no arguments.</summary>
    PlatformLeft,

    /// <summary>A gym lift that slides to the right (ST-91); no arguments.</summary>
    PlatformRight,

    /// <summary>A gym lift that slides up the map (ST-91); no arguments.</summary>
    PlatformUp,

    /// <summary>A gym lift that slides down the map (ST-91); no arguments.</summary>
    PlatformDown,
    CutTree,
    CutTreeLeft,
    CutTreeRight,
    CutTreeAbove,
    CutTreeBelow,
    BreakRock,
    BreakRockLeft,
    BreakRockRight,
    BreakRockAbove,
    BreakRockBelow,
    NoWayNeeds,
    NoWayNeedsAll,
    And,
    HmCut,
    HmRockSmash,
    ForestBadge,
    CoalBadge,
    Here,
    NoPlaces,

    /// <summary>The player already is at the end of the way (ST-43).</summary>
    WayHere,

    /// <summary>There is no walking way to the selected place (ST-43).</summary>
    NoWay,

    NoPeople,
    NoConnections,
    AllCategory,
    ConnectionsCategory,
    PlacesCategory,

    PeopleCategory,

    MapItemsCategory,

    NoMapItems,

    PokeBall,
    ObstaclesCategory,
    NoObstacles,
    TreeToCut,
    RockToBreak,
    RockToPush,
    PunchingBag,
    Tyres,
    ItMoves,
    ItDoesntMove,
    DoesntMove,
    GoesLeft,
    GoesRight,
    GoesUp,
    GoesDown,
    UpToTyres,
    TyresKnockedDown,

    ToInteractCategory,

    NothingToInteract,

    FurnishingPc,

    FurnishingTv,

    FurnishingBookshelf,

    FurnishingTrashCan,

    FurnishingFridge,

    FurnishingSink,

    FurnishingPoster,

    FurnishingWallMap,

    CavePainting,
    PaintingRemains,
    Etching,
    Scroll,
    Inscription,
    Pillar,
    StoneTablet,
    Statue,
    Carving,
    StoneTower,
    Meteorite,
    Machine,
    Button,
    SlotMachine,
    VendingMachine,
    Binoculars,
    GamesConsole,
    ApplianceSpot,
    Book,
    Papers,
    Frame,
    Panel,
    Blackboard,
    ScaleModel,
    Bed,
    KitchenCounter,
    Portal,
    Rift,
    InnerDoor,
    TramStop,
    MossyRock,
    IcyRock,
    AirVent,
    Briefcase,

    LookingUp,

    LookingDown,

    LookingLeft,

    LookingRight,
    NotNow,

    /// <summary>Arguments: a move's name and its type's name, as the game writes them; its PP left and maximum.</summary>
    Move,
    EmptyMoveSlot,

    /// <summary>Arguments: a Pokémon's level.</summary>
    Level,
    Male,
    Female,

    /// <summary>Arguments: a whole number from 0 to 100.</summary>
    Percent,

    /// <summary>Arguments: the HP left and the maximum.</summary>
    HpOf,
    Asleep,
    Poisoned,
    Burned,
    Frozen,
    Paralyzed,
    Caught,

    /// <summary>Arguments: two whole sentences, in order, such as one opposing Pokémon's and the next one's.</summary>
    Sentences,

    /// <summary>Arguments: a pocket's name, how many different items it holds, more than one.</summary>
    BagItemsCount,

    /// <summary>Arguments: a pocket's name.</summary>
    BagOneItem,

    /// <summary>Arguments: a quantity above one.</summary>
    BagUnits,
    BagOneUnit,

    /// <summary>Arguments: how many Poffins the player has, not one, and how many fit.</summary>
    Poffins,

    /// <summary>Arguments: how many Poffins fit.</summary>
    OnePoffin,
    BagClose,

    /// <summary>Arguments: a TM's number, its move's name.</summary>
    BagTm,

    /// <summary>Arguments: an HM's number, its move's name.</summary>
    BagHm,

    /// <summary>The word the game uses for the key item on the Y button.</summary>
    BagRegistered,

    /// <summary>Arguments: what the trainer's party gauge shows.</summary>
    PartyGaugeTheirs,

    /// <summary>Arguments: what the player's party gauge shows.</summary>
    PartyGaugeOurs,

    /// <summary>Arguments: how many Pokémon.</summary>
    PartyGaugePokemon,

    /// <summary>Arguments: how many haven't fainted.</summary>
    PartyGaugeStanding,

    /// <summary>Arguments: how many have a status condition.</summary>
    PartyGaugeWithCondition,
    PocketItems,
    PocketMedicine,
    PocketPokeBalls,
    PocketTmsAndHms,
    PocketBerries,
    PocketMail,
    PocketBattleItems,
    PocketKeyItems,

    /// <summary>Arguments: the money the player has.</summary>
    Money,

    /// <summary>Arguments: an item on sale, its price.</summary>
    ItemOnSale,

    /// <summary>Arguments: the percentage of the experience bar.</summary>
    ExperiencePercent,
    MaximumLevel,

    Fainted,
    HoldsItem,
    Egg,
    InBattle,

    /// <summary>The PC's team window: a Pokémon that holds nothing (ST-68).</summary>
    NoItem,

    /// <summary>Arguments: the item's name.</summary>
    HoldsItemNamed,

    /// <summary>The button that leaves the PC's team window, a picture with no text of the game's: its word is ours.</summary>
    PcTeamBack,

    /// <summary>The marks of a Pokémon, pictures with no text of the game's: their names are ours (ST-70).</summary>
    PcMarkCircle,
    PcMarkTriangle,
    PcMarkSquare,
    PcMarkHeart,
    PcMarkStar,
    PcMarkDiamond,

    /// <summary>Whether a mark of the PC's menu is set.</summary>
    PcMarkSet,
    PcMarkUnset,

    /// <summary>The PC's team window with the cursor on a place no Pokémon is in; no position is said with it.</summary>
    PcEmptyPlace,

    /// <summary>Arguments: the game's question, then what is selected of the menu under it.</summary>
    Asked,

    /// <summary>Arguments: the sentence of the move the Pokémon wants to learn.</summary>
    NewMove,

    /// <summary>Arguments: a move's name, type, class, power, accuracy, PP and description.</summary>
    MoveSheet,

    /// <summary>Arguments: a move's PP left and maximum.</summary>
    MovePp,

    /// <summary>Arguments: a move's type name.</summary>
    MoveType,

    /// <summary>Arguments: the name of the move marked to change its place.</summary>
    MovingMove,

    /// <summary>Arguments: a move's power.</summary>
    MovePower,

    /// <summary>Arguments: a move's accuracy.</summary>
    MoveAccuracy,
    NoPower,
    NoAccuracy,

    /// <summary>Arguments: a page's title, the data beside it and the page's own data.</summary>
    DataPage,
    HpValue,
    StatValue,
    AbilityValue,

    /// <summary>Arguments: the species' name.</summary>
    Species,

    /// <summary>Arguments: the one type.</summary>
    TypeOne,

    /// <summary>Arguments: the two types.</summary>
    TypeTwo,

    /// <summary>Arguments: the item held, or the game's word for none.</summary>
    Item,

    /// <summary>Arguments: the Pokédex number, or the game's word for none.</summary>
    DexNumber,

    /// <summary>Arguments: the original trainer's name.</summary>
    OriginalTrainer,

    /// <summary>Arguments: the ID number.</summary>
    TrainerId,

    /// <summary>Arguments: the experience points.</summary>
    ExperiencePoints,

    /// <summary>Arguments: the experience left to the next level.</summary>
    ToNextLevel,
    Shiny,
    Pokerus,
    PokerusCured,

    /// <summary>Arguments: the player's marks.</summary>
    Markings,
    MarkCircle,
    MarkTriangle,
    MarkSquare,
    MarkHeart,
    MarkStar,
    MarkDiamond,

    /// <summary>Shift+G starts a walk (ST-63). Argument: the name of what it walks to.</summary>
    WalkingTo,

    /// <summary>The walk reached its end (ST-63).</summary>
    Arrived,

    /// <summary>The player stopped the walk (ST-63).</summary>
    Stopped,

    /// <summary>The blue tile of a Hearthome Gym trainer room (ST-71).</summary>
    BlueTile,

    /// <summary>Said on stepping onto the blue tile. Argument: the mark's word.</summary>
    BlueTileMark,

    /// <summary>The colours of the Pastoria Gym's buttons, numbered among the places and alone after a press (ST-78).</summary>
    OrangeButton,
    GreenButton,
    BlueButton,

    /// <summary>The level the water of the Pastoria Gym stops at (ST-78).</summary>
    LowWater,
    MiddleWater,
    HighWater,

    MarkSun,
    MarkRing,
    MarkMoon,

    /// <summary>The battle Bag's pockets, in the words the story chose (ST-72).</summary>
    BattlePocketRecoverHpPp,
    BattlePocketRecoverStatus,
    BattlePocketBattleItems,

    /// <summary>Said after the label of the button of the item used last while no item has been used.</summary>
    LastUsedItemNone,

    PreviousPage,
    NextPage,

    /// <summary>A button that does nothing. Arguments: the button's name.</summary>
    Unavailable,

    /// <summary>Arguments: the page, how many pages there are.</summary>
    PageOfPages,

    /// <summary>A place of a pocket with no item.</summary>
    BattleBagEmptyPlace,

    /// <summary>Arguments: the punching bag's name, the way to hit it.</summary>
    BagHint,

    /// <summary>Arguments: the gym button with its number.</summary>
    ButtonHint,

    TowardsLeft,
    TowardsRight,
    TowardsUp,
    TowardsDown,
    FemaleLeaderInReach,

    MaleLeaderInReach,

    /// <summary>Arguments: the name of a town that can't be flown to yet.</summary>
    RegionMapNotVisited,

    /// <summary>Arguments: the name of a route with a square that can be flown to.</summary>
    RegionMapCanFly,

    /// <summary>Arguments: what is said of the player's square.</summary>
    RegionMapYouAreHere,

    RegionMapYouAreHereUnnamed,

    PressStart,

    /// <summary>Arguments: the player, the time played, the badges, the Pokémon seen, the position, how many options.</summary>
    MainMenuContinue,

    /// <summary>Arguments: the player, the time played, the badges, the position, how many options.</summary>
    MainMenuContinueWithoutPokedex,

    MainMenuNewGame,
    MainMenuMysteryGift,
    MainMenuRanger,
    MainMenuMigrateRuby,
    MainMenuMigrateSapphire,
    MainMenuMigrateLeafGreen,
    MainMenuMigrateFireRed,
    MainMenuMigrateEmerald,
    MainMenuConnectToWii,
    MainMenuWfcSettings,
    MainMenuWiiMessages,
}
