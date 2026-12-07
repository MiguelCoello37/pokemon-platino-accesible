using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using AccessiblePlatinum.Launcher;
using Newtonsoft.Json.Linq;

namespace AccessiblePlatinum.EndToEnd;

/// <summary>
/// One run of BizHawk with the tool, the player's ROM and a save state, in a
/// temporary folder of its own: its config, the game's save and the record of what
/// the tool said. Disposing it closes BizHawk and deletes the folder (plan
/// tool/st-04, D1, D3).
/// </summary>
public sealed class BizHawkRun : IDisposable
{
    /// <summary>The variable that makes the tool record what it says (plan tool/st-04, §2).</summary>
    public const string SpeechFileVariable = "ACCESSIBLE_PLATINUM_SPEECH_FILE";

    private const string ToolName = "AccessiblePlatinum.Tool";

    /// <summary>AccessiblePlatinumTool.ToolName, which this net8.0 project can't reference.</summary>
    private const string ToolWindowTitle = "Accessible Platinum";

    private static readonly TimeSpan SettleTime = TimeSpan.FromSeconds(3);

    private readonly string _folder;
    private readonly string _speechFile;
    private readonly Process _bizHawk;

    private BizHawkRun(string folder, string speechFile, Process bizHawk)
    {
        _folder = folder;
        _speechFile = speechFile;
        _bizHawk = bizHawk;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr window, StringBuilder text, int maxCount);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(WindowVisitor visit, IntPtr parameter);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    private delegate bool WindowVisitor(IntPtr window, IntPtr parameter);

    public bool HasExited => _bizHawk.HasExited;

    public static BizHawkRun Start(LocalSetup setup)
    {
        var folder = Path.Combine(Path.GetTempPath(), "ap-e2e-" + Guid.NewGuid().ToString("N"));
        var saveFolder = Path.Combine(folder, "SaveRAM");
        Directory.CreateDirectory(saveFolder);
        var speechFile = Path.Combine(folder, "speech.txt");
        var config = Path.Combine(folder, "config.ini");
        try
        {
            WriteConfig(config, setup, saveFolder);
            var startInfo = new ProcessStartInfo
            {
                FileName = setup.EmuHawk,
                WorkingDirectory = setup.BizHawkHome,
                UseShellExecute = false,
            };
            foreach (var argument in new[] { "--config", config, "--load-state", setup.SaveState, "--open-ext-tool-dll", ToolName, setup.Rom })
            {
                startInfo.ArgumentList.Add(argument);
            }

            startInfo.Environment[SpeechFileVariable] = speechFile;
            var process = Process.Start(startInfo) ?? throw new InvalidOperationException($"{setup.EmuHawk} did not start");
            return new BizHawkRun(folder, speechFile, process);
        }
        catch
        {
            TryDelete(folder);
            throw;
        }
    }

    /// <summary>What the tool has said so far, in order.</summary>
    public IReadOnlyList<string> Heard()
    {
        if (!File.Exists(_speechFile))
        {
            return Array.Empty<string>();
        }

        // The tool opens and closes the file for each text; it is read meanwhile.
        using var stream = new FileStream(_speechFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream, new UTF8Encoding(false));
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            lines.Add(line);
        }

        return lines;
    }

    /// <summary>Waits until the tool has said `text`, BizHawk closes or `timeout` passes; true if it was said.</summary>
    public bool WaitFor(string text, TimeSpan timeout)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < timeout)
        {
            if (Heard().Contains(text))
            {
                return true;
            }

            if (_bizHawk.HasExited)
            {
                return Heard().Contains(text);
            }

            Thread.Sleep(100);
        }

        return false;
    }

    /// <summary>Waits until the tool has said `text` at least twice, BizHawk closes or `timeout` passes; true if it was said twice.</summary>
    public bool WaitForTwice(string text, TimeSpan timeout)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < timeout && !_bizHawk.HasExited)
        {
            if (Heard().Count(line => line == text) >= 2)
            {
                return true;
            }

            Thread.Sleep(100);
        }

        return Heard().Count(line => line == text) >= 2;
    }

    /// <summary>
    /// Waits `settle` (the tool takes the focus when it opens, and gives it back), then says whether the
    /// window with the focus is the game's.
    /// </summary>
    public bool GameHasFocusAfter(TimeSpan settle)
    {
        Thread.Sleep(settle);
        return !_bizHawk.HasExited && ForegroundIsTheGame();
    }

    /// <summary>True when the window with the focus is one of BizHawk's that isn't the tool's: the game's.</summary>
    private bool ForegroundIsTheGame()
    {
        var window = GetForegroundWindow();
        GetWindowThreadProcessId(window, out var process);
        if (window == IntPtr.Zero || process != _bizHawk.Id)
        {
            return false;
        }

        return TitleOf(window) != ToolWindowTitle;
    }

    /// <summary>The titles of BizHawk's visible windows, the one in front first.</summary>
    public IReadOnlyList<string> WindowsFrontToBack()
    {
        var titles = new List<string>();
        EnumWindows(
            (window, _) =>
            {
                GetWindowThreadProcessId(window, out var process);
                if (process == _bizHawk.Id && IsWindowVisible(window) && TitleOf(window) is { Length: > 0 } title)
                {
                    titles.Add(title);
                }

                return true;
            },
            IntPtr.Zero);
        return titles;
    }

    /// <summary>True when both windows are open and the game's is in front of the tool's.</summary>
    public bool ToolIsBehindTheGame()
    {
        var titles = WindowsFrontToBack();
        return titles.Contains(ToolWindowTitle) && titles[0] != ToolWindowTitle;
    }

    private static string TitleOf(IntPtr window)
    {
        var title = new StringBuilder(256);
        GetWindowText(window, title, title.Capacity);
        return title.ToString();
    }

    /// <summary>What went wrong, for a failure message: what was heard and BizHawk's window.</summary>
    public string Describe()
    {
        var heard = Heard();
        var said = heard.Count == 0 ? "nothing" : string.Join(" | ", heard.Select(line => $"\"{line}\""));
        string window;
        if (_bizHawk.HasExited)
        {
            window = $"BizHawk had closed (exit code {_bizHawk.ExitCode})";
        }
        else
        {
            _bizHawk.Refresh();
            window = $"BizHawk's main window: \"{_bizHawk.MainWindowTitle}\"";
        }

        return $"the tool said {said}; {window}";
    }

    public void Dispose()
    {
        try
        {
            if (!_bizHawk.HasExited)
            {
                if (File.Exists(_speechFile))
                {
                    // Closing BizHawk moves the focus and would cut what the screen reader is saying (D3).
                    Thread.Sleep(SettleTime);
                }

                _bizHawk.Kill();
                _bizHawk.WaitForExit(10_000);
            }
        }
        finally
        {
            _bizHawk.Dispose();
            TryDelete(_folder);
        }
    }

    /// <summary>
    /// The run's own config: the tool trusted, no update check, the game's save in the run's folder, and the
    /// launcher's start settings, so the two never start BizHawk differently (plan launcher/st-16, D1).
    /// </summary>
    private static void WriteConfig(string path, LocalSetup setup, string saveFolder)
    {
        var config = new JObject
        {
            ["LastWrittenFrom"] = LocalSetup.RequiredBizHawkVersion,
            ["UpdateAutoCheckEnabled"] = false,
            ["PathEntries"] = new JObject
            {
                ["Paths"] = new JArray(new JObject { ["Type"] = "Save RAM", ["Path"] = saveFolder, ["System"] = "NDS" }),
            },
        };
        File.WriteAllText(path, config.ToString());

        var dll = Path.Combine(setup.BizHawkHome, "ExternalTools", ToolName + ".dll");
        if (!File.Exists(dll))
        {
            throw new FileNotFoundException($"{dll} is missing: the build should have installed the tool there", dll);
        }

        var bizHawkConfig = new BizHawkConfig(path, LocalSetup.RequiredBizHawkVersion);
        bizHawkConfig.Trust(dll, File.ReadAllBytes(dll));
        bizHawkConfig.ApplyStartSettings();
    }

    private static void TryDelete(string folder)
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // A temporary folder left behind is harmless.
        }
    }
}
