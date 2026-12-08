using System.Collections.Generic;
using System.Linq;

namespace AccessiblePlatinum.Core.Acceptance;

/// <summary>
/// A battle's boxes as the game keeps them: the running screen's data is the
/// `BattleSystem`, which holds the battle's type, its `BattleContext` with each battler's
/// `BattleMon`, and four battlers, each with its box, which points back to the battle.
/// Plain numbers, as in every fake (plans core/st-24 and core/st-23, section 1). What a
/// scenario doesn't give is filler, not 0. A box says 48 as its maximum HP, so its pixels
/// are its HP, unless the scenario gives the maximum.
/// </summary>
public sealed class BattlePokemonGame
{
    /// <summary>The bar's length in pixels, and so the maximum HP a box says when a scenario gives none.</summary>
    public const int BarPixels = 48;

    private const uint ScreenDataAddress = 0x021BF880;

    // Away from the other fakes' structures.
    private const uint BattleAddress = 0x02170000;
    private const uint BattlersAddress = 0x02171000;
    private const uint BattlerLength = 0x100;
    private const uint ContextAddress = 0x02180000;
    private const uint SubscreenAddress = 0x02178000;
    private const uint BattleLength = 0x1A0;
    private const uint ContextLength = 0x2D40 + (4 * 0xC0);
    private const byte Filler = 0xA5;

    // BattleSystem.battleType: against a trainer, a double battle, each battler with its own party (a partner), the Safari Zone.
    private const uint TrainerBattle = 0x01;
    private const uint DoubleBattle = 0x02;
    private const uint PartnerBattle = 0x08;
    private const uint SafariBattle = 0x20;

    // The box's types: the player's side alone, the left and right of a double battle, the Safari Zone's; and the opposing side's.
    private const byte PlayerSolo = 0;
    private const byte PlayerLeft = 2;
    private const byte PlayerRight = 4;
    private const byte PlayerSafari = 6;
    private const byte OpposingSolo = 1;
    private const byte OpposingRight = 3;
    private const byte OpposingLeft = 5;

    // The box's two bits: none until it has slid in, then done sliding; sliding out, and done again, once it has left.
    private const byte NotYetIn = 0;
    private const byte InBattle = 2;
    private const byte Left = 3;

    // Under the bar's length the HP drawn are 256ths.
    private const int Fraction = 256;

    private readonly FakeMemory _memory;
    private readonly List<Box> _boxes = new();
    private uint _battleType;
    private bool _double;
    private bool _partner;
    private string? _own;
    private string? _left;

    public BattlePokemonGame(FakeMemory memory)
    {
        _memory = memory;
    }

    public enum Kind
    {
        Trainer,
        Wild,
        Safari,
    }

    /// <summary>The player's Pokémon a battle has when a scenario shows none.</summary>
    public static Shown DefaultPlayer { get; } = new("Hojas", 9, "female", 30, "none", 30);

    /// <summary>A battle starts with its opposing Pokémon in place, from left to right, and its boxes slid in.</summary>
    public void Start(Kind kind, IReadOnlyList<Shown> opposing)
    {
        var isDouble = opposing.Count == 2;
        _battleType = (kind == Kind.Trainer ? TrainerBattle : 0) | (isDouble ? DoubleBattle : 0) | (kind == Kind.Safari ? SafariBattle : 0);
        _boxes.Clear();

        // The battlers' order is the game's, not the screen's: in a double battle the right one comes first.
        if (isDouble)
        {
            _boxes.Add(PlayerBox(DefaultPlayer, PlayerLeft));
            _boxes.Add(new Box(opposing[1], OpposingRight));
            _boxes.Add(PlayerBox(DefaultPlayer with { Name = "Bolita" }, PlayerRight));
            _boxes.Add(new Box(opposing[0], OpposingLeft));
        }
        else
        {
            _boxes.Add(PlayerBox(DefaultPlayer, kind == Kind.Safari ? PlayerSafari : PlayerSolo));
            _boxes.Add(new Box(opposing[0], OpposingSolo));
        }

        Write();
    }

    /// <summary>
    /// The next battle is a double one. With a partner, each battler has its own party and the player's own Pokémon
    /// is battler 0: the given one, or else the first the scenario shows. Without, both are the player's.
    /// </summary>
    public void ExpectADoubleBattle(bool partner, string? own = null)
    {
        _double = true;
        _partner = partner;
        _own = own;
    }

    /// <summary>In the next double battle, this Pokémon stands on the left; otherwise the player's own does.</summary>
    public void ExpectOnTheLeft(string name) => _left = name;

    /// <summary>A battle against a trainer starts with the player's side in place and its boxes slid in.</summary>
    public void StartWithThePlayersSide(IReadOnlyList<Shown> side)
    {
        _boxes.Clear();
        if (_double)
        {
            _battleType = TrainerBattle | DoubleBattle | (_partner ? PartnerBattle : 0);
            var own = side.First(pokemon => pokemon.Name == (_own ?? side[0].Name));
            var other = side.First(pokemon => pokemon != own);
            var left = _left ?? own.Name;
            _boxes.Add(PlayerBox(own, own.Name == left ? PlayerLeft : PlayerRight));
            _boxes.Add(new Box(new Shown("Brasa", 5, "male", BarPixels, "none"), OpposingRight));
            _boxes.Add(PlayerBox(other, other.Name == left ? PlayerLeft : PlayerRight));
            _boxes.Add(new Box(new Shown("Pico", 5, "female", BarPixels, "none"), OpposingLeft));
        }
        else
        {
            _battleType = TrainerBattle;
            _boxes.Add(PlayerBox(side[0], PlayerSolo));
            _boxes.Add(new Box(new Shown("Brasa", 5, "male", BarPixels, "none"), OpposingSolo));
        }

        _double = false;
        _partner = false;
        _own = null;
        _left = null;
        Write();
    }

    /// <summary>A battle whose opposing Pokémon is in its place, with its name and data, but whose box hasn't slid in.</summary>
    public void StartBeforeTheOpposingPokemonComesOut()
    {
        Start(Kind.Trainer, new[] { new Shown("Brasa", 5, "male", BarPixels, "none") });
        Named("Brasa").Bits = NotYetIn;
        Write();
    }

    /// <summary>A battle whose player's Pokémon is in its place, with its name and data, but whose box hasn't slid in.</summary>
    public void StartBeforeThePlayersPokemonComesOut()
    {
        StartWithThePlayersSide(new[] { DefaultPlayer });
        Named(DefaultPlayer.Name).Bits = NotYetIn;
        Write();
    }

    /// <summary>The HP the game keeps and doesn't show, out of a maximum.</summary>
    public void SetHp(string name, int hp, int maximum)
    {
        var box = Named(name);
        box.Hp = hp;
        box.MaximumHp = maximum;
        Write();
    }

    public void SetCaught(string name, bool caught)
    {
        Named(name).Caught = caught;
        Write();
    }

    /// <summary>The bar starts to move: the box keeps the old HP, the hit in `damage`, and the HP drawn still whole.</summary>
    public void WorkOutAHit(string name, int hpLeft)
    {
        var box = Named(name);
        box.Moving = true;
        box.Damage = box.Hp - hpLeft;
        box.HpDrawn = box.MaximumHp < BarPixels ? box.Hp * Fraction : box.Hp;
        box.MonHp = hpLeft;
        Write();
    }

    /// <summary>The bar has stopped: the box keeps the new HP, `damage` stays, and the HP drawn are 0.</summary>
    public void ShowAfterAHit(string name, int hp)
    {
        var box = Named(name);
        box.Moving = false;
        box.Damage = box.Hp - hp;
        box.Hp = hp;
        box.HpDrawn = 0;
        box.MonHp = hp;
        Write();
    }

    public void FaintAndLeave(string name)
    {
        var box = Named(name);
        box.Hp = 0;
        box.MonHp = 0;
        box.Bits = Left;
        Write();
    }

    /// <summary>The Bag or the screen to change Pokémon: the battle's touch screen is let go, and no longer points back.</summary>
    public void OpenAScreen()
    {
        for (uint offset = 0; offset < 0x10; offset++)
        {
            _memory.Write(SubscreenAddress + offset, Filler);
        }
    }

    /// <summary>For the unit tests: the battler points into the last bytes of main RAM, too near its end for a box, until the next change.</summary>
    public void PointBattlerToTheEndOfMainRam(string name) =>
        _memory.WriteUInt32(BattleAddress + 0x34 + (4 * (uint)_boxes.IndexOf(Named(name))), 0x023FFFF0);

    /// <summary>For the unit tests: the box points elsewhere, as the battle writes it, until the next change.</summary>
    public void PointBoxElsewhere(string name) => _memory.WriteUInt32(BoxAddress(_boxes.IndexOf(Named(name))) + 0x0C, BattleAddress + 4);

    // The player's box has the caught mark set, as on the user's ROM, and its HP drawn are 0 at rest, with a stale hit.
    private static Box PlayerBox(Shown shown, byte type) => new(shown, type) { Caught = true, HpDrawn = 0 };

    private Box Named(string name) => _boxes.First(box => box.Name == name);

    private static uint BoxAddress(int battler) => BattlersAddress + ((uint)battler * BattlerLength) + 0x28;

    private void Write()
    {
        Fill(BattleAddress, BattleLength);
        Fill(ContextAddress, ContextLength);
        _memory.WriteUInt32(BattleAddress + 0x2C, _battleType);
        _memory.WriteUInt32(BattleAddress + 0x30, ContextAddress);
        _memory.WriteUInt32(BattleAddress + 0x19C, SubscreenAddress);
        _memory.WriteUInt32(SubscreenAddress, BattleAddress);
        for (var battler = 0; battler < 4; battler++)
        {
            _memory.WriteUInt32(BattleAddress + 0x34 + (4 * (uint)battler), battler < _boxes.Count ? BattlersAddress + ((uint)battler * BattlerLength) : 0);
            if (battler < _boxes.Count)
            {
                WriteBattler(battler, _boxes[battler]);
            }
        }

        _memory.WriteUInt32(ScreenDataAddress, BattleAddress);
    }

    private void WriteBattler(int battler, Box box)
    {
        Fill(BattlersAddress + ((uint)battler * BattlerLength), BattlerLength);
        var address = BoxAddress(battler);
        // The box's state: 1 while the bar moves, 2 at rest.
        _memory.Write(address, (byte)(box.Moving ? 1 : 2));
        _memory.WriteUInt32(address + 0x0C, BattleAddress);
        _memory.Write(address + 0x25, box.Type);
        _memory.WriteUInt32(address + 0x28, (uint)box.Hp);
        _memory.WriteUInt32(address + 0x2C, (uint)box.MaximumHp);
        _memory.WriteUInt32(address + 0x30, (uint)box.Damage);
        _memory.WriteUInt32(address + 0x34, (uint)box.HpDrawn);
        _memory.Write(address + 0x48, (byte)box.Level);
        _memory.Write(address + 0x49, box.Gender switch { "male" => 0, "female" => 1, _ => 2 });
        _memory.Write(address + 0x4A, box.Condition switch
        {
            "asleep" => 1,
            "poisoned" => 2,
            "burned" => 3,
            "frozen" => 4,
            "paralyzed" => 5,
            _ => 0,
        });
        _memory.Write(address + 0x4B, (byte)(box.Caught ? 1 : 0));
        _memory.Write(address + 0x4F, box.Bits);

        // BattleMon: the name, up to 11 characters ended by 0xFFFF; and the HP, which the game doesn't show (0x4C).
        var mon = ContextAddress + 0x2D40 + ((uint)battler * 0xC0);
        var characters = TextBoxGame.Page(box.Name).ToList();
        for (var i = 0; i <= characters.Count; i++)
        {
            _memory.WriteUInt16(mon + 0x36 + (2 * (uint)i), i < characters.Count ? characters[i] : (ushort)0xFFFF);
        }

        _memory.WriteUInt32(mon + 0x4C, (uint)box.MonHp);
    }

    private void Fill(uint address, uint length)
    {
        for (uint offset = 0; offset < length; offset++)
        {
            _memory.Write(address + offset, Filler);
        }
    }

    /// <summary>What a box shows: on the opposing side the HP are the bar's pixels, out of 48.</summary>
    public sealed record Shown(string Name, int Level, string Gender, int Hp, string Condition, int MaximumHp = BarPixels);

    private sealed class Box
    {
        public Box(Shown shown, byte type)
        {
            Name = shown.Name;
            Level = shown.Level;
            Gender = shown.Gender;
            Condition = shown.Condition;
            Type = type;
            Hp = shown.Hp;
            MaximumHp = shown.MaximumHp;
            MonHp = shown.Hp;
        }

        public string Name { get; }

        public int Level { get; }

        public string Gender { get; }

        public string Condition { get; }

        public byte Type { get; }

        public int Hp { get; set; }

        public int MaximumHp { get; set; }

        public int MonHp { get; set; }

        public int Damage { get; set; } = 7;

        public int HpDrawn { get; set; } = 13;

        public bool Moving { get; set; }

        public bool Caught { get; set; }

        public byte Bits { get; set; } = InBattle;
    }
}
