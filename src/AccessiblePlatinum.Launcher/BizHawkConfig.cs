using System;
using System.IO;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccessiblePlatinum.Launcher;

/// <summary>
/// BizHawk's config.ini (JSON). The launcher records there that the player
/// trusts the tool, which BizHawk would otherwise ask in a dialog (plan
/// launcher/st-06, D2), and how BizHawk starts (plan launcher/st-16), and
/// keeps every other setting.
/// </summary>
internal sealed class BizHawkConfig
{
    /// <summary>BizHawk 2.11.1's setting: each trusted tool's full path and the hash of its content.</summary>
    private const string TrustedTools = "TrustedExtTools";

    /// <summary>The version that wrote the file; without it BizHawk warns about an old config.</summary>
    private const string LastWrittenFrom = "LastWrittenFrom";

    /// <summary>The game's own sound stream, 0 to 100; the speech doesn't go through it.</summary>
    private const string SoundVolume = "SoundVolume";

    private const int HalfVolume = 50;

    /// <summary>Two separate mutes: either one at false silences the game whatever the volume (plan launcher/st-16, D2).</summary>
    private const string SoundEnabled = "SoundEnabled";

    private const string SoundEnabledNormal = "SoundEnabledNormal";

    /// <summary>Each core's settings, under the core's full type name; BizHawk fills in those missing.</summary>
    private const string CoreSettings = "CoreSettings";

    private const string DsCore = "BizHawk.Emulation.Cores.Consoles.Nintendo.NDS.NDS";

    /// <summary>How the DS's two displays are placed: 0 natural, 1 vertical, 2 horizontal, 3 hybrid, 4 top only, 5 bottom only.</summary>
    private const string ScreenLayout = "ScreenLayout";

    private const int SideBySide = 2;

    /// <summary>Swaps the two displays: false keeps the top screen on the left of the touch screen.</summary>
    private const string ScreenInvert = "ScreenInvert";

    private const string ScreenRotation = "ScreenRotation";

    private const int Upright = 0;

    private readonly string _path;
    private readonly string _bizHawkVersion;

    public BizHawkConfig(string path, string bizHawkVersion)
    {
        _path = path;
        _bizHawkVersion = bizHawkVersion;
    }

    /// <summary>Trusts the DLL at `dllPath` as long as its content is `dllContent`.</summary>
    public void Trust(string dllPath, byte[] dllContent)
    {
        var hash = Hash(dllContent);
        Update(config => Section(config, TrustedTools)[dllPath] = hash);
    }

    /// <summary>
    /// The game at half volume and the screens side by side, whatever was set in BizHawk before (ST-16):
    /// a change made while playing lasts until the next start (plan launcher/st-16, D5).
    /// </summary>
    public void ApplyStartSettings() => Update(config =>
    {
        config[SoundVolume] = HalfVolume;
        config[SoundEnabled] = true;
        config[SoundEnabledNormal] = true;
        var ds = Section(Section(config, CoreSettings), DsCore);
        ds[ScreenLayout] = SideBySide;
        ds[ScreenInvert] = false;
        ds[ScreenRotation] = Upright;
    });

    private static string Hash(byte[] content)
    {
        using var sha512 = SHA512.Create();
        return "SHA512:" + BitConverter.ToString(sha512.ComputeHash(content)).Replace("-", string.Empty);
    }

    private static JObject Section(JObject parent, string name)
    {
        if (parent[name] is not JObject section)
        {
            parent[name] = section = new JObject();
        }

        return section;
    }

    /// <summary>Writes only when `change` made a difference, so BizHawk's own file is left as it wrote it.</summary>
    private void Update(Action<JObject> change)
    {
        var config = File.Exists(_path) ? Read() : new JObject { [LastWrittenFrom] = _bizHawkVersion };
        var before = config.DeepClone();
        change(config);
        if (!JToken.DeepEquals(before, config))
        {
            Write(config);
        }
    }

    private JObject Read()
    {
        // Text that looks like a date stays as it is (plan launcher/st-06, D8).
        using var reader = new JsonTextReader(new StreamReader(_path)) { DateParseHandling = DateParseHandling.None };
        return JObject.Load(reader);
    }

    /// <summary>Writes a temporary file and then replaces the original, so a failure never leaves half a file.</summary>
    private void Write(JObject config)
    {
        var temporary = _path + ".new";
        try
        {
            File.WriteAllText(temporary, config.ToString(Formatting.Indented));
            if (File.Exists(_path))
            {
                File.Replace(temporary, _path, destinationBackupFileName: null);
            }
            else
            {
                File.Move(temporary, _path);
            }
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
