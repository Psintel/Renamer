using System.Collections.Generic;
using System.IO;

namespace Renamer.Application.Interfaces;

public interface IFileSystem
{
    bool FileExists(string path);
    void MoveFile(string source, string destination);
    bool DirectoryExists(string path);
    string GenerateTemporaryPath(string sourcePath);
    IEnumerable<string> EnumerateFiles(string directory);
    IEnumerable<string> EnumerateDirectories(string directory);
}
