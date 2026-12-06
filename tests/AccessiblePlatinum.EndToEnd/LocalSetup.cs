using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AccessiblePlatinum.EndToEnd;

/// <summary>What a run needs from this machine: the player's ROM, a save state and BizHawk.</summary>
public sealed record LocalSetup(string Rom, string SaveState, string BizHawkHome)
{
    public const string FileName = "e2e.local.json";
    public const string BizHawkVariable = "BIZHAWK_HOME";
    public const string RequiredBizHawkVersion = "2.11.1";

    /// <summary>Marks the repository's root, where the local file lives.</summary>
    private const string SolutionFile = "AccessiblePlatinum.sln";

    public string EmuHawk => Path.Combine(BizHawkHome, "EmuHawk.exe");

    /// <summary>Reads the setup, or returns everything that is missing, each with its path. Never throws for a missing setup.</summary>
    public static (LocalSetup? Setup, IReadOnlyList<string> Missing) Read(
        string repositoryRoot, string? bizHawkHome, Func<string, string>? versionOf = null)
    {
        var missing = new List<string>();
        var file = Path.Combine(repositoryRoot, FileName);
        string? rom = null;
        string? saveState = null;
        if (!File.Exists(file))
        {
            missing.Add($"{file} is missing: create it with {{ \"rom\": \"<path to your .nds>\", \"saveState\": \"<path to a .State>\" }}");
        }
        else
        {
            var json = TryParse(file);
            if (json is null)
            {
                missing.Add($"{file} is not valid JSON");
            }
            else
            {
                rom = CheckFile(json, "rom", file, missing);
                saveState = CheckFile(json, "saveState", file, missing);
                if (saveState is not null && !LooksLikeState(saveState))
                {
                    missing.Add($"{saveState} (\"saveState\" in {file}) is not a BizHawk save state: it should be a ZIP; BizHawk would ignore it silently");
                    saveState = null;
                }
            }
        }

        var home = CheckBizHawk(bizHawkHome, versionOf ?? FileVersionOf, missing);
        if (missing.Count > 0 || rom is null || saveState is null || home is null)
        {
            return (null, missing);
        }

        return (new LocalSetup(rom, saveState, home), missing);
    }

    /// <summary>The repository's root: the nearest folder above `start` holding AccessiblePlatinum.sln, or null.</summary>
    public static string? FindRepositoryRoot(string start)
    {
        for (var folder = new DirectoryInfo(start); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, SolutionFile)))
            {
                return folder.FullName;
            }
        }

        return null;
    }

    private static JObject? TryParse(string file)
    {
        try
        {
            return JObject.Parse(File.ReadAllText(file));
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? CheckFile(JObject json, string key, string file, List<string> missing)
    {
        if (json[key] is not JValue { Value: string path } || path.Length == 0)
        {
            missing.Add($"\"{key}\" is missing in {file}");
            return null;
        }

        if (!File.Exists(path))
        {
            missing.Add($"{path} (\"{key}\" in {file}) does not exist");
            return null;
        }

        return path;
    }

    /// <summary>BizHawk's save states are ZIP files; anything else it ignores in silence (plan tool/st-04, §1).</summary>
    private static bool LooksLikeState(string path)
    {
        using var stream = File.OpenRead(path);
        return stream.ReadByte() == 'P' && stream.ReadByte() == 'K';
    }

    private static string FileVersionOf(string executable)
    {
        var version = FileVersionInfo.GetVersionInfo(executable);
        return $"{version.FileMajorPart}.{version.FileMinorPart}.{version.FileBuildPart}";
    }

    private static string? CheckBizHawk(string? home, Func<string, string> versionOf, List<string> missing)
    {
        if (string.IsNullOrEmpty(home))
        {
            missing.Add($"{BizHawkVariable} is not set: point it at the folder of BizHawk {RequiredBizHawkVersion}");
            return null;
        }

        var executable = Path.Combine(home, "EmuHawk.exe");
        if (!File.Exists(executable))
        {
            missing.Add($"{executable} is missing ({BizHawkVariable}={home})");
            return null;
        }

        var found = versionOf(executable);
        if (found != RequiredBizHawkVersion)
        {
            missing.Add($"{executable} is BizHawk {found}; {RequiredBizHawkVersion} is needed");
            return null;
        }

        return home;
    }
}
