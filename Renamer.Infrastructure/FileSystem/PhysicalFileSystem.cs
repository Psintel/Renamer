using System.Collections.Generic;
using System.IO;
using Renamer.Application.Interfaces;

namespace Renamer.Infrastructure.FileSystem;

public sealed class PhysicalFileSystem : IFileSystem
{
    public bool FileExists(string path)
        => File.Exists(path);

    public void MoveFile(string source, string destination)
        => File.Move(source, destination);

    public bool DirectoryExists(string path)
        => Directory.Exists(path);

    public string GenerateTemporaryPath(string sourcePath)
    {
        var directory = Path.GetDirectoryName(sourcePath)!;

        string tempPath;

        do
        {
            tempPath = Path.Combine(directory, $".renamer-{Guid.NewGuid():N}.tmp");
        }
        while (File.Exists(tempPath) || Directory.Exists(tempPath));

        return tempPath;
    }

    public IEnumerable<string> EnumerateFiles(string directory)
        => Directory.EnumerateFiles(directory);

    public IEnumerable<string> EnumerateDirectories(string directory)
        => Directory.EnumerateDirectories(directory);
}
