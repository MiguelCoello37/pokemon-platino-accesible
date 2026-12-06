using System;
using System.IO;
using NUnit.Framework;

namespace AccessiblePlatinum.EndToEnd;

// ST-04: AC 4
[TestFixture]
public sealed class LocalSetupTests
{
    private string _folder = null!;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(Path.GetTempPath(), "ap-e2e-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_folder);
    }

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    private string Write(string name, byte[] content)
    {
        var path = Path.Combine(_folder, name);
        File.WriteAllBytes(path, content);
        return path;
    }

    private string Rom() => Write("game.nds", new byte[] { 1 });

    private string State() => Write("start.State", new byte[] { (byte)'P', (byte)'K', 3, 4 });

    /// <summary>A BizHawk folder whose EmuHawk.exe has no version, which is the "wrong version" case.</summary>
    private string FakeBizHawk()
    {
        var home = Path.Combine(_folder, "BizHawk");
        Directory.CreateDirectory(home);
        File.WriteAllBytes(Path.Combine(home, "EmuHawk.exe"), new byte[] { 1 });
        return home;
    }

    private void WriteLocal(string json) => File.WriteAllText(Path.Combine(_folder, LocalSetup.FileName), json);

    private static string Json(string? rom, string? state)
    {
        var parts = new System.Collections.Generic.List<string>();
        if (rom is not null)
        {
            parts.Add($"\"rom\": {Newtonsoft.Json.JsonConvert.ToString(rom)}");
        }

        if (state is not null)
        {
            parts.Add($"\"saveState\": {Newtonsoft.Json.JsonConvert.ToString(state)}");
        }

        return "{ " + string.Join(", ", parts) + " }";
    }

    [Test]
    public void No_file_says_where_it_goes()
    {
        var (setup, missing) = LocalSetup.Read(_folder, FakeBizHawk());

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains(Path.Combine(_folder, "e2e.local.json")));
    }

    [Test]
    public void A_file_that_is_not_json_is_reported()
    {
        WriteLocal("not json");

        var (setup, missing) = LocalSetup.Read(_folder, FakeBizHawk());

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains("not valid JSON"));
    }

    [Test]
    public void A_missing_key_is_reported_by_name()
    {
        WriteLocal(Json(Rom(), null));

        var (setup, missing) = LocalSetup.Read(_folder, FakeBizHawk());

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains("\"saveState\" is missing"));
    }

    [Test]
    public void A_rom_that_does_not_exist_is_reported_with_its_path()
    {
        var gone = Path.Combine(_folder, "gone.nds");
        WriteLocal(Json(gone, State()));

        var (setup, missing) = LocalSetup.Read(_folder, FakeBizHawk());

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains(gone));
    }

    [Test]
    public void A_state_that_is_not_a_zip_is_reported()
    {
        WriteLocal(Json(Rom(), Write("bad.State", new byte[] { 1, 2, 3 })));

        var (setup, missing) = LocalSetup.Read(_folder, FakeBizHawk());

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains("not a BizHawk save state"));
    }

    [Test]
    public void An_unset_bizhawk_home_is_reported()
    {
        WriteLocal(Json(Rom(), State()));

        var (setup, missing) = LocalSetup.Read(_folder, null);

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains("BIZHAWK_HOME is not set"));
    }

    [Test]
    public void Everything_that_is_missing_is_reported_at_once()
    {
        var (setup, missing) = LocalSetup.Read(_folder, null);

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Count.EqualTo(2));
    }

    [Test]
    public void A_bizhawk_of_another_version_is_reported()
    {
        WriteLocal(Json(Rom(), State()));

        var (setup, missing) = LocalSetup.Read(_folder, FakeBizHawk());

        Assert.That(setup, Is.Null);
        Assert.That(missing, Has.Some.Contains("is needed"));
    }

    [Test]
    public void Everything_in_place_gives_the_setup()
    {
        var rom = Rom();
        var state = State();
        WriteLocal(Json(rom, state));
        var home = FakeBizHawk();

        var (setup, missing) = LocalSetup.Read(_folder, home, _ => LocalSetup.RequiredBizHawkVersion);

        Assert.That(missing, Is.Empty);
        Assert.That(setup, Is.EqualTo(new LocalSetup(rom, state, home)));
    }

    [Test]
    public void The_repository_root_is_found_from_a_folder_below_it()
    {
        File.WriteAllText(Path.Combine(_folder, "AccessiblePlatinum.sln"), string.Empty);
        var below = Directory.CreateDirectory(Path.Combine(_folder, "a", "b")).FullName;

        Assert.That(LocalSetup.FindRepositoryRoot(below), Is.EqualTo(_folder));
    }
}
