using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Renamer.Application.Interfaces;
using Renamer.Application.Services;

namespace Renamer.Tests.Renamer.Application.Tests;

public class FileEnumerator_Tests
{
    [Fact]
    public void TheFile_IsTakenAsIs()
    {
        var fileSystem = new FakeFileSystem();

        fileSystem.AddFile("/photo/a.txt");

        var enumerator = new FileEnumerator(fileSystem);

        Assert.Equal(new[] { "/photo/a.txt" }, enumerator.Enumerate(["/photo/a.txt"]));
    }

    [Fact]
    public void TheFolder_IsReplacedByItsFilesRecursively()
    {
        var fileSystem = new FakeFileSystem();

        fileSystem.AddFolder("/photo");
        fileSystem.AddFile("/photo/a.txt");
        fileSystem.AddFile("/photo/b.txt");
        fileSystem.AddFolder("/photo/2024");
        fileSystem.AddFile("/photo/2024/c.txt");

        var enumerator = new FileEnumerator(fileSystem);

        Assert.Equal(
            new[] { "/photo/a.txt", "/photo/b.txt", "/photo/2024/c.txt" },
            enumerator.Enumerate(["/photo"]));
    }

    [Fact]
    public void TheFolder_WalksTheFilesFirstAndThenTheSubfolders()
    {
        var fileSystem = new FakeFileSystem();

        fileSystem.AddFolder("/root");
        fileSystem.AddFolder("/root/sub");
        fileSystem.AddFile("/root/late.txt");
        fileSystem.AddFile("/root/sub/early.txt");

        var enumerator = new FileEnumerator(fileSystem);

        Assert.Equal(
            new[] { "/root/late.txt", "/root/sub/early.txt" },
            enumerator.Enumerate(["/root"]));
    }

    [Fact]
    public void ThePathThatIsNeitherFileNorFolder_IsIgnored()
    {
        var fileSystem = new FakeFileSystem();

        var enumerator = new FileEnumerator(fileSystem);

        Assert.Equal(Array.Empty<string>(), enumerator.Enumerate(["/nowhere"]));
    }

    [Fact]
    public void TheMixedInput_KeepsTheOrderOfThePaths()
    {
        var fileSystem = new FakeFileSystem();

        fileSystem.AddFolder("/second");
        fileSystem.AddFile("/second/b.txt");
        fileSystem.AddFile("/first/a.txt");

        var enumerator = new FileEnumerator(fileSystem);

        Assert.Equal(
            new[] { "/first/a.txt", "/second/b.txt" },
            enumerator.Enumerate(["/first/a.txt", "/second"]));
    }

    [Fact]
    public void TheUnreadableFolder_IsSkippedAndTheRestIsEnumerated()
    {
        var fileSystem = new FakeFileSystem();

        fileSystem.AddFolder("/locked");
        fileSystem.AddFolder("/open");
        fileSystem.AddFile("/open/b.txt");
        fileSystem.ThrowOnEnumerate("/locked");

        var enumerator = new FileEnumerator(fileSystem);

        Assert.Equal(
            new[] { "/open/b.txt" },
            enumerator.Enumerate(["/locked", "/open"]));
    }

    [Fact]
    public void TheFolderIsNotWalkedTwice()
    {
        var fileSystem = new FakeFileSystem();

        fileSystem.AddFolder("/photo");
        fileSystem.AddFile("/photo/a.txt");
        fileSystem.AddFolder("/photo/link");
        fileSystem.AddFile("/photo/link/a.txt");

        var enumerator = new FileEnumerator(fileSystem);

        var paths = enumerator.Enumerate(["/photo", "/photo/link"]);

        Assert.Equal(
            new[] { "/photo/a.txt", "/photo/link/a.txt" },
            paths);
    }

    private sealed class FakeFileSystem : IFileSystem
    {
        private readonly HashSet<string> _filePaths = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _filesByDirectory = new();
        private readonly Dictionary<string, List<string>> _subdirectories = new();
        private readonly HashSet<string> _locked = new(StringComparer.Ordinal);

        public bool FileExists(string path) => _filePaths.Contains(path);

        public bool DirectoryExists(string path) => _subdirectories.ContainsKey(path);

        public IEnumerable<string> EnumerateFiles(string directory)
        {
            if (_locked.Contains(directory))
                throw new UnauthorizedAccessException(directory);

            return _filesByDirectory.TryGetValue(directory, out var files)
                ? files
                : Enumerable.Empty<string>();
        }

        public IEnumerable<string> EnumerateDirectories(string directory)
            => _subdirectories.TryGetValue(directory, out var directories)
                ? directories
                : Enumerable.Empty<string>();

        public void MoveFile(string source, string destination)
            => throw new NotSupportedException();

        public string GenerateTemporaryPath(string sourcePath)
            => throw new NotSupportedException();

        public void AddFile(string path)
        {
            _filePaths.Add(path);

            AddTo(_filesByDirectory, Path.GetDirectoryName(path)!, path);
        }

        public void AddFolder(string path)
        {
            _subdirectories.TryAdd(path, new List<string>());

            var parent = Path.GetDirectoryName(path);

            if (parent is not null)
                AddTo(_subdirectories, parent, path);
        }

        public void ThrowOnEnumerate(string directory) => _locked.Add(directory);

        private static void AddTo(Dictionary<string, List<string>> store, string key, string path)
        {
            if (!store.TryGetValue(key, out var list))
            {
                list = new List<string>();
                store[key] = list;
            }

            list.Add(path);
        }
    }
}
