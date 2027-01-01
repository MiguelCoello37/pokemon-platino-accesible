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

    // What a box's level takes is the bar's length, so its steps are the experience it has.
    private const int ExperienceMaximum = 96;

    private const uint TaskPointerOffset = 0x178;
    private const uint TaskLength = 0x50;
    private const uint TaskStepOffset = 0x28;
    private const uint TaskSlotOffset = 0x48;

    private readonly FakeMemory _memory;
    private readonly BattleSystem _battle;
    private readonly List<Box> _boxes = new();
    private bool _double;
    private bool _partner;
    private string? _own;
    private string? _left;
    private readonly uint _taskAddress;
    private (int Step, int PartySlot)? _task;

    public BattlePokemonGame(FakeMemory memory, BattleSystem battle)
    {
        _memory = memory;
        _battle = battle;
        _taskAddress = memory.Allocate(TaskLength);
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
        _battle.Type = (kind == Kind.Trainer ? BattleSystem.Trainer : 0) | (isDouble ? BattleSystem.Double : 0) | (kind == Kind.Safari ? BattleSystem.Safari : 0);
        _boxes.Clear();
        _task = null;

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
        _task = null;
        if (_double)
        {
            _battle.Type = BattleSystem.Trainer | BattleSystem.Double | (_partner ? BattleSystem.Partner : 0);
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
            _battle.Type = BattleSystem.Trainer;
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

    public void SetExperience(string name, int steps)
    {
        var box = Named(name);
        box.Experience = steps;
        box.ExperienceTemp = 0;
        Write();
    }

    /// <summary>The frame the game sets before the first draw of a gain: the box keeps the old experience and the gain in `expReward`.</summary>
    public void WorkOutAGain(string name, int stepsAfter)
    {
        var box = Named(name);
        box.ExperienceReward = box.Experience - stepsAfter;
        box.ExperienceTemp = int.MinValue;
        Write();
    }

    public void ReachTheMaximumLevel(string name)
    {
        var box = Named(name);
        box.Level = 100;
        box.Experience = 0;
        box.MaximumExperience = 0;
        Write();
    }

    /// <summary>The game has drawn the new level but not yet its bar: the box holds the next level's experience.</summary>
    public void ShowALevelUp(string name)
    {
        var box = Named(name);
        box.Experience = 10;
        box.Command = 38;
        _task = (7, box.PartySlot);
        Write();
    }

    /// <summary>For the unit tests: the box's last command, its party slot, and the experience task running, if any.</summary>
    public void SetCommand(string name, byte command, byte partySlot)
    {
        var box = Named(name);
        box.Command = command;
        box.PartySlot = partySlot;
        Write();
    }

    public void RunTheExperienceTask(int step, int partySlot)
    {
        _task = (step, partySlot);
        Write();
    }

    /// <summary>For the unit tests: the context points to a task whose memory can't be read.</summary>
    public void ForgetTheExperienceTask() => _memory.Forget(_taskAddress + TaskStepOffset);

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
        _memory.Fill(_battle.SubscreenAddress, 0x10);
    }

    /// <summary>For the unit tests: the battler points into the last bytes of main RAM, too near its end for a box, until the next change.</summary>
    public void PointBattlerToTheEndOfMainRam(string name) =>
        _memory.WriteUInt32(_battle.Address + 0x34 + (4 * (uint)_boxes.IndexOf(Named(name))), 0x023FFFF0);

    /// <summary>For the unit tests: the box points elsewhere, as the battle writes it, until the next change.</summary>
    public void PointBoxElsewhere(string name) => _memory.WriteUInt32(BoxAddress(_boxes.IndexOf(Named(name))) + 0x0C, _battle.Address + 4);

    // The player's box has the caught mark set, as on the user's ROM, and its HP drawn are 0 at rest, with a stale hit.
    private static Box PlayerBox(Shown shown, byte type) => new(shown, type) { Caught = true, HpDrawn = 0 };

    private Box Named(string name) => _boxes.First(box => box.Name == name);

    private uint BoxAddress(int battler) => _battle.BattlerAddress(battler) + 0x28;

    private void Write()
    {
        _memory.Fill(_battle.ContextAddress + BattleSystem.BattleMonsOffset, BattleSystem.Battlers * BattleSystem.BattleMonLength);
        _memory.WriteUInt32(_battle.ContextAddress + TaskPointerOffset, _task is null ? 0 : _taskAddress);
        if (_task is { } task)
        {
            _memory.Fill(_taskAddress, TaskLength);
            _memory.WriteUInt32(_taskAddress + TaskStepOffset, (uint)task.Step);
            _memory.WriteUInt32(_taskAddress + TaskSlotOffset, (uint)task.PartySlot);
        }

        for (var battler = 0; battler < BattleSystem.Battlers; battler++)
        {
            _memory.WriteUInt32(_battle.Address + 0x34 + (4 * (uint)battler), battler < _boxes.Count ? _battle.BattlerAddress(battler) : 0);
            if (battler < _boxes.Count)
            {
                WriteBattler(battler, _boxes[battler]);
            }
        }

        _battle.Show();
    }

    private void WriteBattler(int battler, Box box)
    {
        _memory.Fill(_battle.BattlerAddress(battler), BattleSystem.BattlerLength);
        var address = BoxAddress(battler);
        // The box's state: 1 while the bar moves, 2 at rest.
        _memory.Write(address, (byte)(box.Moving ? 1 : 2));
        _memory.WriteUInt32(address + 0x0C, _battle.Address);
        _memory.Write(address + 0x25, box.Type);
        _memory.Write(address + 0x26, box.PartySlot);
        _memory.WriteUInt32(address + 0x28, (uint)box.Hp);
        _memory.WriteUInt32(address + 0x2C, (uint)box.MaximumHp);
        _memory.WriteUInt32(address + 0x30, (uint)box.Damage);
        _memory.WriteUInt32(address + 0x34, (uint)box.HpDrawn);
        _memory.WriteUInt32(address + 0x38, (uint)box.Experience);
        _memory.WriteUInt32(address + 0x3C, (uint)box.MaximumExperience);
        _memory.WriteUInt32(address + 0x40, (uint)box.ExperienceReward);
        _memory.WriteUInt32(address + 0x44, (uint)box.ExperienceTemp);
        _memory.Write(address + 0x48, (byte)box.Level);
        _memory.Write(address + 0x4C, box.Command);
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
        var mon = _battle.ContextAddress + BattleSystem.BattleMonsOffset + ((uint)battler * BattleSystem.BattleMonLength);
        var characters = TextBoxGame.Page(box.Name).ToList();
        for (var i = 0; i <= characters.Count; i++)
        {
            _memory.WriteUInt16(mon + 0x36 + (2 * (uint)i), i < characters.Count ? characters[i] : (ushort)0xFFFF);
        }

        _memory.WriteUInt32(mon + 0x4C, (uint)box.MonHp);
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

        public int Level { get; set; }

        public int Experience { get; set; }

        public int MaximumExperience { get; set; } = ExperienceMaximum;

        // Stale, as the game leaves it after a gain, so no reading relies on it being 0.
        public int ExperienceReward { get; set; } = -7;

        public int ExperienceTemp { get; set; }

        public byte Command { get; set; } = 25;

        public byte PartySlot { get; set; }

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
