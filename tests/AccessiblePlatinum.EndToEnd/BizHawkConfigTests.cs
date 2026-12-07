using System;
using System.IO;
using System.Security.Cryptography;
using AccessiblePlatinum.Launcher;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AccessiblePlatinum.EndToEnd;

// ST-16: AC 2, 3
[TestFixture]
public sealed class BizHawkConfigTests
{
    private const string Ds = "BizHawk.Emulation.Cores.Consoles.Nintendo.NDS.NDS";
    private const string DsType = "BizHawk.Emulation.Cores.Consoles.Nintendo.NDS.NDS+NDSSettings, BizHawk.Emulation.Cores";
    private const string OtherCore = "BizHawk.Emulation.Cores.Nintendo.GBA.MGBAHawk";

    private string _folder = null!;
    private string _path = null!;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(Path.GetTempPath(), "ap-e2e-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_folder);
        _path = Path.Combine(_folder, "config.ini");
    }

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    private BizHawkConfig Config() => new(_path, LocalSetup.RequiredBizHawkVersion);

    private string ToolPath() => Path.Combine(_folder, "AccessiblePlatinum.Tool.dll");

    private void WriteFile(JObject config, Formatting formatting = Formatting.Indented) =>
        File.WriteAllText(_path, config.ToString(formatting));

    // The launcher reads it the same way, or a text that looks like a date would change.
    private JObject ReadFile()
    {
        using var reader = new JsonTextReader(new StreamReader(_path)) { DateParseHandling = DateParseHandling.None };
        return JObject.Load(reader);
    }

    private static void AssertSameJson(JObject expected, JObject actual) =>
        Assert.That(JToken.DeepEquals(expected, actual), Is.True, $"expected {expected}{Environment.NewLine}but was {actual}");

    private static JObject NewFile() => new() { ["LastWrittenFrom"] = LocalSetup.RequiredBizHawkVersion };

    private static string Hash(byte[] content) => "SHA512:" + Convert.ToHexString(SHA512.HashData(content));

    private static JObject StartSettings(JObject otherDsSettings) => new()
    {
        ["SoundVolume"] = 50,
        ["SoundEnabled"] = true,
        ["SoundEnabledNormal"] = true,
        ["CoreSettings"] = new JObject
        {
            [Ds] = Merge(otherDsSettings, new JObject { ["ScreenLayout"] = 2, ["ScreenInvert"] = false, ["ScreenRotation"] = 0 }),
        },
    };

    private static JObject StartedWith(JObject otherDsSettings) => Merge(NewFile(), StartSettings(otherDsSettings));

    private static JObject Merge(JObject first, JObject second)
    {
        var merged = (JObject)first.DeepClone();
        merged.Merge(second);
        return merged;
    }

    [Test]
    public void No_file_gets_one_with_the_start_settings()
    {
        Config().ApplyStartSettings();

        AssertSameJson(StartedWith(new JObject()), ReadFile());
    }

    [Test]
    public void Another_volume_a_mute_and_another_layout_are_set_back()
    {
        var changed = Merge(NewFile(), new JObject
        {
            ["SoundVolume"] = 100,
            ["SoundEnabled"] = false,
            ["SoundEnabledNormal"] = false,
            ["CoreSettings"] = new JObject
            {
                [Ds] = new JObject { ["ScreenLayout"] = 0, ["ScreenInvert"] = true, ["ScreenRotation"] = 1 },
            },
        });
        WriteFile(changed);

        Config().ApplyStartSettings();

        AssertSameJson(StartedWith(new JObject()), ReadFile());
    }

    [Test]
    public void The_other_settings_are_kept()
    {
        var ds = new JObject { ["$type"] = DsType, ["ScreenLayout"] = 0, ["ScreenGap"] = 4, ["AudioBitDepth"] = 1 };
        var others = Merge(NewFile(), new JObject
        {
            ["UpdateAutoCheckEnabled"] = false,
            ["UpdateLastCheckTimeUtc"] = "2026-12-07T21:30:00Z",
            ["SoundVolume"] = 75,
            ["TrustedExtTools"] = new JObject { [@"C:\BizHawk\ExternalTools\Other.dll"] = "SHA512:AB" },
            ["CoreSettings"] = new JObject
            {
                [OtherCore] = new JObject { ["$type"] = "MGBAHawk+Settings", ["SkipBios"] = true },
                [Ds] = ds,
            },
        });
        WriteFile(others);

        Config().ApplyStartSettings();

        AssertSameJson(Merge(others, StartSettings(ds)), ReadFile());
        Assert.That(File.ReadAllText(_path), Does.Contain("\"2026-12-07T21:30:00Z\""));
    }

    [Test]
    public void Another_core_alone_gets_the_ds_beside_it()
    {
        var otherCore = new JObject { [OtherCore] = new JObject { ["SkipBios"] = true } };
        WriteFile(Merge(NewFile(), new JObject { ["CoreSettings"] = otherCore }));

        Config().ApplyStartSettings();

        AssertSameJson(Merge(StartedWith(new JObject()), new JObject { ["CoreSettings"] = otherCore }), ReadFile());
    }

    [Test]
    public void The_start_settings_already_there_leave_the_file_as_it_was()
    {
        WriteFile(StartedWith(new JObject { ["$type"] = DsType }), Formatting.None);
        var before = File.ReadAllText(_path);

        Config().ApplyStartSettings();

        Assert.That(File.ReadAllText(_path), Is.EqualTo(before));
    }

    // ST-06: AC 4
    [Test]
    public void Trust_without_a_file_starts_one_with_the_tool()
    {
        var content = new byte[] { 1, 2, 3 };

        Config().Trust(ToolPath(), content);

        AssertSameJson(Merge(NewFile(), new JObject { ["TrustedExtTools"] = new JObject { [ToolPath()] = Hash(content) } }), ReadFile());
    }

    // ST-06: AC 4
    [Test]
    public void Trust_adds_the_tool_and_keeps_the_rest()
    {
        var other = new JObject { [@"C:\BizHawk\ExternalTools\Other.dll"] = "SHA512:AB" };
        var config = Merge(StartedWith(new JObject()), new JObject { ["TrustedExtTools"] = other });
        WriteFile(config);
        var content = new byte[] { 1, 2, 3 };

        Config().Trust(ToolPath(), content);

        var trusted = Merge(other, new JObject { [ToolPath()] = Hash(content) });
        AssertSameJson(Merge(config, new JObject { ["TrustedExtTools"] = trusted }), ReadFile());
    }

    // ST-06: AC 4
    [Test]
    public void Trusting_the_same_tool_again_leaves_the_file_as_it_was()
    {
        var content = new byte[] { 1, 2, 3 };
        WriteFile(Merge(NewFile(), new JObject { ["TrustedExtTools"] = new JObject { [ToolPath()] = Hash(content) } }), Formatting.None);
        var before = File.ReadAllText(_path);

        Config().Trust(ToolPath(), content);

        Assert.That(File.ReadAllText(_path), Is.EqualTo(before));
    }
}
