namespace System.Runtime.CompilerServices;

/// <summary>
/// The compiler needs this type for records; netstandard2.0, which BizHawk loads the core as,
/// doesn't have it.
/// </summary>
internal static class IsExternalInit
{
}
