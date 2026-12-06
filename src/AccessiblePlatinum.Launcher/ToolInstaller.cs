using System.IO;
using System.Linq;

namespace AccessiblePlatinum.Launcher;

/// <summary>
/// Puts the launcher's copy of the tool into BizHawk and has BizHawk trust it,
/// so updating the project means replacing the launcher's folder (plan
/// launcher/st-06, D4).
/// </summary>
internal sealed class ToolInstaller
{
    /// <summary>The tool's assembly name, which BizHawk's command line takes.</summary>
    public const string ToolName = "AccessiblePlatinum.Tool";

    private const string ToolDll = ToolName + ".dll";

    private readonly string _source;
    private readonly string _externalTools;
    private readonly BizHawkConfig _config;

    public ToolInstaller(string source, string externalTools, BizHawkConfig config)
    {
        _source = source;
        _externalTools = externalTools;
        _config = config;
    }

    public void Install()
    {
        Directory.CreateDirectory(_externalTools);
        foreach (var file in Directory.GetFiles(_source))
        {
            var installed = Path.Combine(_externalTools, Path.GetFileName(file));
            if (!File.Exists(installed) || !File.ReadAllBytes(file).SequenceEqual(File.ReadAllBytes(installed)))
            {
                File.Copy(file, installed, overwrite: true);
            }
        }

        // The trust is for the launcher's own copy, never for whatever was in ExternalTools\.
        _config.Trust(Path.Combine(_externalTools, ToolDll), File.ReadAllBytes(Path.Combine(_source, ToolDll)));
    }
}
