namespace Renamer.Application.Services;

public static class PathComparison
{
    public static StringComparer Comparer => OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    public static bool IsRenamed(string originalPath, string newPath)
        => !string.Equals(originalPath, newPath, StringComparison.Ordinal);

    public static bool FreesName(string originalPath, string newPath)
        => !Comparer.Equals(originalPath, newPath);
}
