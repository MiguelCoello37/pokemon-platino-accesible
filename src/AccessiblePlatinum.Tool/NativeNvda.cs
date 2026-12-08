using System;
using System.Runtime.InteropServices;

namespace AccessiblePlatinum.Tool;

/// <summary>
/// Our own declaration of the one function of NVDA's controller client that Tolk
/// doesn't use (third_party/tolk, LGPL 2.1, linked dynamically). <see cref="NativeTolk"/>
/// loads the client. The launcher compiles this file too.
/// </summary>
internal static class NativeNvda
{
    private const int Success = 0;

    /// <summary>
    /// Whether NVDA is speaking. False too when it isn't running, is older than 2026.3,
    /// or its client couldn't be loaded.
    /// </summary>
    public static bool IsSpeaking()
    {
        try
        {
            return nvdaController_isSpeaking(out var speaking) == Success && speaking;
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }

    [DllImport("nvdaControllerClient64.dll", CallingConvention = CallingConvention.StdCall)]
    private static extern int nvdaController_isSpeaking([MarshalAs(UnmanagedType.I1)] out bool speaking);
}
