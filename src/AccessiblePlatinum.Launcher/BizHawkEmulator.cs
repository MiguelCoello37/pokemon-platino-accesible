using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using AccessiblePlatinum.Core;
using Newtonsoft.Json;

namespace AccessiblePlatinum.Launcher;

/// <summary>The BizHawk the player put next to the launcher.</summary>
internal sealed class BizHawkEmulator : IEmulator
{
    private readonly string _bizHawkFolder;
    private readonly string _executable;
    private readonly BizHawkConfig _config;
    private readonly ToolInstaller _installer;

    public BizHawkEmulator(string launcherFolder)
    {
        _bizHawkFolder = Path.Combine(launcherFolder, Folder);
        _executable = Path.Combine(_bizHawkFolder, "EmuHawk.exe");
        _config = new BizHawkConfig(Path.Combine(_bizHawkFolder, "config.ini"), RequiredVersion);
        _installer = new ToolInstaller(Path.Combine(launcherFolder, "Tool"), Path.Combine(_bizHawkFolder, "ExternalTools"), _config);
    }

    public string Folder => "BizHawk";

    public string RequiredVersion => "2.11.1";

    public string? FindVersion()
    {
        try
        {
            if (!File.Exists(_executable))
            {
                return null;
            }

            var version = FileVersionInfo.GetVersionInfo(_executable);
            return $"{version.FileMajorPart}.{version.FileMinorPart}.{version.FileBuildPart}";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // An EmuHawk.exe that can't be read is as good as none: the player hears where BizHawk must go.
            return null;
        }
    }

    public bool TryStart(string romPath)
    {
        try
        {
            _installer.Install();
            _config.ApplyStartSettings();
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = _executable,
                Arguments = $"--open-ext-tool-dll {ToolInstaller.ToolName} \"{romPath}\"",
                WorkingDirectory = _bizHawkFolder,
                UseShellExecute = false,
            });
            return process is not null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or Win32Exception or JsonException)
        {
            // Usually an open BizHawk locking the tool's files; the core says so (plan core/st-06, D3).
            return false;
        }
    }
}
