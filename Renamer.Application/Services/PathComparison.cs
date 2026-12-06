namespace Renamer.Application.Services;

public static class PathComparison
{
    private static readonly bool s_ignoreCase = OperatingSystem.IsWindows();
    
    public static bool IgnoreCase => s_ignoreCase;
    
    public static StringComparer Comparer { get; } =
        s_ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
    
    public static StringComparison Mode { get; } =
        s_ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

}