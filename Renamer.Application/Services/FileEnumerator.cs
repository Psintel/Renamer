using System;
using System.Collections.Generic;
using System.IO;
using Renamer.Application.Interfaces;

namespace Renamer.Application.Services;

public class FileEnumerator : IFileEnumerator
{
    private readonly IFileSystem _fileSystem;

    public FileEnumerator(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public IReadOnlyList<string> Enumerate(IEnumerable<string> paths)
    {
        var files = new List<string>();

        var visited = new HashSet<string>(StringComparer.Ordinal);

        foreach (var path in paths)
        {
            if (_fileSystem.FileExists(path))
            {
                files.Add(path);
            }
            else if (_fileSystem.DirectoryExists(path))
            {
                Walk(path, files, visited);
            }
        }

        return files;
    }

    private void Walk(string directory, List<string> files, HashSet<string> visited)
    {
        if (!visited.Add(directory))
            return;

        try
        {
            files.AddRange(_fileSystem.EnumerateFiles(directory));

            foreach (var subdirectory in _fileSystem.EnumerateDirectories(directory))
            {
                Walk(subdirectory, files, visited);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
