namespace Renamer.Application.Services;

public static class PathComparison
{
    /// <summary>
    /// The comparison of the paths of the file system: it is case sensitive on Linux
    /// and case insensitive on Windows.
    /// </summary>
    public static StringComparer Comparer => OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    /// <summary>
    /// The name of the file is changed: "a.txt" -&gt; "A.txt" is a rename too.
    /// </summary>
    /// <remarks>
    /// The names are compared literally, because the change of the letters of the case is
    /// a rename that can collide with the name of another file.
    /// </remarks>
    public static bool IsRenamed(string originalPath, string newPath)
        => !string.Equals(originalPath, newPath, StringComparison.Ordinal);

    /// <summary>
    /// The rename frees the original name of the file: the file leaves the path.
    /// </summary>
    /// <remarks>
    /// On Windows the file "a.txt" renamed to "A.txt" stays on the same path of the file
    /// system, so the name is not freed.
    /// </remarks>
    public static bool FreesName(string originalPath, string newPath)
        => !Comparer.Equals(originalPath, newPath);
}
