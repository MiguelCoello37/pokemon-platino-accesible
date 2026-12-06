using System;
using System.IO;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccessiblePlatinum.Launcher;

/// <summary>
/// BizHawk's config.ini (JSON). The launcher records there that the player
/// trusts the tool, which BizHawk would otherwise ask in a dialog (plan
/// launcher/st-06, D2), and keeps every other setting.
/// </summary>
internal sealed class BizHawkConfig
{
    /// <summary>BizHawk 2.11.1's setting: each trusted tool's full path and the hash of its content.</summary>
    private const string TrustedTools = "TrustedExtTools";

    /// <summary>The version that wrote the file; without it BizHawk warns about an old config.</summary>
    private const string LastWrittenFrom = "LastWrittenFrom";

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
        var config = File.Exists(_path) ? Read() : new JObject { [LastWrittenFrom] = _bizHawkVersion };
        if (config[TrustedTools] is not JObject trusted)
        {
            config[TrustedTools] = trusted = new JObject();
        }

        var hash = Hash(dllContent);
        if ((trusted[dllPath] as JValue)?.Value as string == hash)
        {
            return;
        }

        trusted[dllPath] = hash;
        Write(config);
    }

    private static string Hash(byte[] content)
    {
        using var sha512 = SHA512.Create();
        return "SHA512:" + BitConverter.ToString(sha512.ComputeHash(content)).Replace("-", string.Empty);
    }

    private JObject Read()
    {
        // Text that looks like a date stays as it is (D8).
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
