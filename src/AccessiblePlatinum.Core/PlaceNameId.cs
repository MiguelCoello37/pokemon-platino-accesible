namespace AccessiblePlatinum.Core;

/// <summary>The name of a place; its text, per language, is in <see cref="PlaceNames"/>.</summary>
public enum PlaceNameId
{
    PokemonCenter,
    PokeMart,
    Building,
    Cave,
    Exit,
    StairsUp,
    StairsDown,
    Lift,
    Door,
    Passage,

    /// <summary>An anonymous house as far as Jubilife City; beyond it a house is a building (ST-19, criterion 14).</summary>
    House,

    YourHouse,

    /// <summary>Arguments: the name the player gave their rival.</summary>
    RivalsHouse,

    /// <summary>The house of the professor's assistant: Dawn's to a boy, Lucas's to a girl.</summary>
    AssistantsHouse,
    DawnsHouse,
    LucasHouse,

    PokemonResearchLab,
    JubilifeCondominiums,
    PoketchCompany,
    TrainersSchool,
    JubilifeTv,
    GlobalTerminal,

    LakeVerity,
    VerityCavern,
    RavagedPath,
    OreburghGate,
    EternaForest,
    FloaromaMeadow,
    LakeValor,
    LakeAcuity,
    FullmoonIsland,
    NewmoonIsland,
    SendoffSpring,

    Gallery,
    GroupRankingRoom,
    GlobalRankingRoom,
    UnionRoom,
    ExitToJubilifeTv,
    ExitToThePokemonCenter,

    GateToRoute218,
    GateToJubilifeCity,
    ExitToRoute218,
    ExitToJubilifeCity,
    ExitToRoute203,
    ExitToOreburghCity,
    ExitToRoute204North,
    ExitToRoute204South,
}
