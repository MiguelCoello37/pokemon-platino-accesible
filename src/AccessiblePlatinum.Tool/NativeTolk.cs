using System;
using System.IO;
using System.Runtime.InteropServices;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Our own declarations of Tolk's C exports (third_party/tolk, LGPLv3, linked
/// dynamically; plan tool/st-02, D4). C++ <c>bool</c> is one byte.
/// </summary>
internal static class NativeTolk
{
    private const string TolkDll = "Tolk.dll";
    private const string NvdaClientDll = "nvdaControllerClient64.dll";

    /// <summary>
    /// Loads Tolk from this assembly's folder: BizHawk's ExternalTools/ for the tool,
    /// its own folder for the launcher, which compiles this file too. Both DLLs are
    /// loaded by full path first, so the P/Invokes below and Tolk's own
    /// <c>LoadLibrary("nvdaControllerClient64.dll")</c> find them already loaded,
    /// without changing the process's DLL directory, which BizHawk sets to its own
    /// dll/ folder. Returns false when Tolk can't be loaded.
    /// </summary>
    public static bool TryLoad()
    {
        var folder = Path.GetDirectoryName(typeof(NativeTolk).Assembly.Location) ?? string.Empty;

        // Without the NVDA client Tolk still works, through SAPI and other screen readers.
        LoadLibrary(Path.Combine(folder, NvdaClientDll));
        if (LoadLibrary(Path.Combine(folder, TolkDll)) == IntPtr.Zero)
        {
            return false;
        }

        Tolk_TrySAPI(true);
        Tolk_Load();
        return true;
    }

    [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Tolk_Load();

    [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Tolk_Unload();

    [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Tolk_TrySAPI([MarshalAs(UnmanagedType.I1)] bool trySapi);

    [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool Tolk_Output(string text, [MarshalAs(UnmanagedType.I1)] bool interrupt);

    [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool Tolk_Silence();

    /// <summary>True while speaking, for engines that report it (SAPI); for NVDA, <see cref="NativeNvda"/>.</summary>
    [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static extern bool Tolk_IsSpeaking();

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibrary(string path);
}
