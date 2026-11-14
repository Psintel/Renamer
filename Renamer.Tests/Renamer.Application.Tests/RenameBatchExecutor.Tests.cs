using Moq;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Application.Services;

namespace Renamer.Tests.Renamer.Application.Tests;

public class Application_RenameBatchExecutor_Tests
{
    //Disable CanExecute (get real filesystem not mock)
    [Fact]
    public void ExecuteFailed()
    {
        var mockFileSystem = new Mock<IFileSystem>();

        mockFileSystem
            .Setup(x => x.FileExists(It.IsIn(
                "/home/test1.txt", "/home/test3.txt", "/home/test5.txt")))
            .Returns(true);

        mockFileSystem
            .SetupSequence(x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()))
            .Pass()
            .Throws(new IOException("Failed to move file"));

        var renameExecutor = new RenameBatchExecutor(mockFileSystem.Object);

        var operations = new List<RenameOperation>()
        {
            new("/home/test1.txt", "/home/test2.txt"),
            new("/home/test3.txt", "/home/test4.txt"),
            new("/home/test5.txt", "/home/test6.txt"),
        };

        var renameBatch = new RenameBatch(operations, operations.Select(x => x.SourcePath).ToList());

        var result = renameExecutor.Execute(renameBatch);

        mockFileSystem.Verify(
            x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()),
            Times.Exactly(2));
        
        Assert.False(result.IsSuccess);
        Assert.Equal(operations[0], result.CompletedOperations.FirstOrDefault());
        Assert.Equal(operations[1], result.FailedOperation);
    }
    [Fact]
    public void ExecuteSuccess()
    {
        var mockFileSystem = new Mock<IFileSystem>();

        mockFileSystem
            .Setup(x => x.FileExists(It.IsAny<string>()))
            .Returns(false);
        
        mockFileSystem
            .Setup(x => x.FileExists(It.IsIn(
                "/home/test1.txt", "/home/test3.txt", "/home/test5.txt")))
            .Returns(true);

        mockFileSystem
            .SetupSequence(x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()))
            .Pass();

        var renameExecutor = new RenameBatchExecutor(mockFileSystem.Object);

        var operations = new List<RenameOperation>()
        {
            new("/home/test1.txt", "/home/test2.txt"),
            new("/home/test3.txt", "/home/test4.txt"),
            new("/home/test5.txt", "/home/test6.txt"),
        };

        var renameBatch = new RenameBatch(operations, operations.Select(x => x.SourcePath).ToList());

        var result = renameExecutor.Execute(renameBatch);

        mockFileSystem.Verify(
            x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()),
            Times.Exactly(3));
        
        Assert.True(result.IsSuccess);
        Assert.Equal(operations, result.CompletedOperations);
    }
}