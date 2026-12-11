using Moq;
using Renamer.Application.DTOs;
using Renamer.Application.Enums;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Application.Services;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.Application.Tests;

public class RenameService_Tests
{
     private static RenameRequest CreateRequest(params string[] paths)
     {
          return new RenameRequest
          {
               FilePaths = paths,
               Rules =
               [
                    new RuleDto
                    {
                         Options = new RemoveRuleOptions
                         {
                              ModeFrom = RemoveModeFrom.Position,
                              Position = 4,

                              ModeTo = RemoveModeTo.Count,
                              Count = 2
                         },
                         IsEnabled = true
                    }
               ]
          };
     }
     [Fact]
     public void Execute_OneFile_ExecutesOneBatch()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/test_1.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.FileExists("/photo/test.txt"))
               .Returns(false);

          fileSystem
               .Setup(x => x.MoveFile(
                    It.IsAny<string>(),
                    It.IsAny<string>()));

          var ruleFactory = new RuleFactory();

          var fileMapper = new Mock<IFileMapper>();

          fileMapper
               .Setup(x => x.CreateRenamingFile(It.IsAny<string>()))
               .Returns((string path) =>
                    new RenamingFile(
                         Path.GetDirectoryName(path)!,
                         Path.GetFileName(path)));

          var batchExecutor = new RenameBatchExecutor(fileSystem.Object);
          var planner = new RenamePlanner(PathComparison.Comparer);

          var service = new RenameService(
               fileSystem.Object,
               ruleFactory,
               fileMapper.Object,
               batchExecutor,
               planner);

          var request = CreateRequest("/photo/test_1.txt");

          var result = service.Execute(request);

          Assert.Equal(1, result.RenamedCount);
          Assert.Equal(0, result.FailedCount);
          Assert.Equal(0, result.SkippedCount);
          
          Assert.Collection(result.Items,
               e => Assert.Equal(new FileExecutionResult("/photo/test_1.txt", "/photo/test.txt", ExecutionStatus.Renamed), e));

          fileSystem.Verify(x => x.MoveFile(
                    "/photo/test_1.txt",
                    "/photo/test.txt"),
               Times.Once);
     }
     [Fact]
     public void Execute_OneFile_Failed()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/1.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.MoveFile(
                    It.IsAny<string>(),
                    It.IsAny<string>()));

          var ruleFactory = new RuleFactory();

          var fileMapper = new Mock<IFileMapper>();

          fileMapper
               .Setup(x => x.CreateRenamingFile(It.IsAny<string>()))
               .Returns((string path) =>
                    new RenamingFile(
                         Path.GetDirectoryName(path)!,
                         Path.GetFileName(path)));

          var batchExecutor = new RenameBatchExecutor(fileSystem.Object);
          var planner = new RenamePlanner(PathComparison.Comparer);

          var service = new RenameService(
               fileSystem.Object,
               ruleFactory,
               fileMapper.Object,
               batchExecutor,
               planner);

          var request = CreateRequest("/photo/1.txt");

          var result = service.Execute(request);

          Assert.Equal(0, result.RenamedCount);
          Assert.Equal(1, result.FailedCount);
          Assert.Equal(0, result.SkippedCount);
          
          Assert.Collection(result.Items,
               e => Assert.Equal(new FileExecutionResult("/photo/1.txt", "/photo/1.txt", ExecutionStatus.Failed, "End index is outside the valid range"), e));

          fileSystem.Verify(x => x.MoveFile(
                    "/photo/1.txt",
                    "/photo/test.txt"),
               Times.Never);
     }
     [Fact]
     public void Preview_TheDestinationIsTakenByAFileThatIsNotInTheRequest_ShowsAnExternalConflict()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/abtest.txt"))
               .Returns(true);

          var ruleFactory = new RuleFactory();

          var fileMapper = new Mock<IFileMapper>();

          fileMapper
               .Setup(x => x.CreateRenamingFile(It.IsAny<string>()))
               .Returns((string path) =>
                    new RenamingFile(
                         Path.GetDirectoryName(path)!,
                         Path.GetFileName(path)));

          var batchExecutor = new RenameBatchExecutor(fileSystem.Object);
          var planner = new RenamePlanner(PathComparison.Comparer);

          var service = new RenameService(
               fileSystem.Object,
               ruleFactory,
               fileMapper.Object,
               batchExecutor,
               planner);

          // The file "/photo/abtest.txt" is not in the request: it keeps its name and it
          // occupies the name that the file of the request wants.
          var request = new RenameRequest
          {
               FilePaths = ["/photo/ab__test.txt"],
               Rules =
               [
                    new RuleDto
                    {
                         Options = new RemoveRuleOptions
                         {
                              ModeFrom = RemoveModeFrom.Position,
                              Position = 2,

                              ModeTo = RemoveModeTo.Count,
                              Count = 2
                         },
                         IsEnabled = true
                    }
               ]
          };

          var result = service.Preview(request);

          var item = Assert.Single(result.Items);

          Assert.Equal(RenameStatus.Success, item.Status);
          Assert.Equal(ConflictKind.External, item.Conflict);
     }
     [Fact]
     public void Execute_ThreeFiles_ExecutesOneBatch()
     {
          var fileSystem = new Mock<IFileSystem>();
          
          fileSystem
               .Setup(x => x.FileExists("/photo/test__1.txt"))
               .Returns(true);
          
          fileSystem
               .Setup(x => x.FileExists("/photo/test1.txt"))
               .Returns(false);
     
          fileSystem
               .Setup(x => x.FileExists("/photo/test__2.txt"))
               .Returns(true);
          
          fileSystem
               .Setup(x => x.FileExists("/photo/test2.txt"))
               .Returns(true);
          
          fileSystem
               .Setup(x => x.FileExists("/photo/test__3.txt"))
               .Returns(true);
          
          fileSystem
               .Setup(x => x.FileExists("/photo/test3.txt"))
               .Returns(false);
          
          fileSystem
               .Setup(x => x.MoveFile(
                    It.IsAny<string>(),
                    It.IsAny<string>()));

          var ruleFactory = new RuleFactory();

          var fileMapper = new Mock<IFileMapper>();

          fileMapper
               .Setup(x => x.CreateRenamingFile(It.IsAny<string>()))
               .Returns((string path) =>
                    new RenamingFile(
                         Path.GetDirectoryName(path)!,
                         Path.GetFileName(path)));

          var batchExecutor = new RenameBatchExecutor(fileSystem.Object);
          var planner = new RenamePlanner(PathComparison.Comparer);

          var service = new RenameService(
               fileSystem.Object,
               ruleFactory,
               fileMapper.Object,
               batchExecutor,
               planner);

          var request = CreateRequest("/photo/test__1.txt", "/photo/test__2.txt",  "/photo/test__3.txt");

          var result = service.Execute(request);

          Assert.Equal(2, result.RenamedCount);
          Assert.Equal(1, result.FailedCount);
          Assert.Equal(0, result.SkippedCount);

          Assert.Collection(result.Items,
               e => Assert.Equal(new FileExecutionResult(
                    "/photo/test__1.txt", "/photo/test1.txt", ExecutionStatus.Renamed), e),
               e => Assert.Equal(new FileExecutionResult(
                    "/photo/test__2.txt", "/photo/test__2.txt", ExecutionStatus.Failed, "Batch cannot be executed"), e),
               e => Assert.Equal(new FileExecutionResult(
                    "/photo/test__3.txt", "/photo/test3.txt", ExecutionStatus.Renamed), e));

          fileSystem.Verify(x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
     }
     private static RenameService CreateService(
          Mock<IFileSystem> fileSystem,
          IRenamePlanner? planner = null)
     {
          var ruleFactory = new RuleFactory();

          var fileMapper = new Mock<IFileMapper>();

          fileMapper
               .Setup(x => x.CreateRenamingFile(It.IsAny<string>()))
               .Returns((string path) =>
                    new RenamingFile(
                         Path.GetDirectoryName(path)!,
                         Path.GetFileName(path)));

          return new RenameService(
               fileSystem.Object,
               ruleFactory,
               fileMapper.Object,
               new RenameBatchExecutor(fileSystem.Object),
               planner ?? new RenamePlanner(PathComparison.Comparer));
     }
     [Fact]
     public void Execute_TheFirstMoveOfTheChainFails_TheNextFileIsSkipped()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/abcdXXefg.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.FileExists("/photo/abcdefg.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.MoveFile("/photo/abcdefg.txt", "/photo/abcdg.txt"))
               .Throws(new IOException("in use"));

          var service = CreateService(fileSystem);

          var request = CreateRequest("/photo/abcdXXefg.txt", "/photo/abcdefg.txt");

          var result = service.Execute(request);

          Assert.Equal(0, result.RenamedCount);
          Assert.Equal(1, result.FailedCount);
          Assert.Equal(1, result.SkippedCount);

          Assert.Collection(result.Items,
               e =>
               {
                    Assert.Equal("/photo/abcdXXefg.txt", e.OriginalPath);
                    Assert.Equal("/photo/abcdXXefg.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Skipped, e.Status);
                    Assert.Null(e.ErrorMessage);
               },
               e =>
               {
                    Assert.Equal("/photo/abcdefg.txt", e.OriginalPath);
                    Assert.Equal("/photo/abcdefg.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Failed, e.Status);
                    Assert.Equal("in use", e.ErrorMessage);
               });

          fileSystem.Verify(
               x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()),
               Times.Once);
     }
     [Fact]
     public void Execute_TheChainFailsInTheMiddle_TheCompletedFileKeepsItsNewPath()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/abcdXXefg.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.FileExists("/photo/abcdefg.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.MoveFile("/photo/abcdXXefg.txt", "/photo/abcdefg.txt"))
               .Throws(new IOException("locked"));

          var service = CreateService(fileSystem);

          var request = CreateRequest("/photo/abcdXXefg.txt", "/photo/abcdefg.txt");

          var result = service.Execute(request);

          Assert.Equal(1, result.RenamedCount);
          Assert.Equal(1, result.FailedCount);
          Assert.Equal(0, result.SkippedCount);

          Assert.Collection(result.Items,
               e =>
               {
                    Assert.Equal("/photo/abcdXXefg.txt", e.OriginalPath);
                    Assert.Equal("/photo/abcdXXefg.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Failed, e.Status);
                    Assert.Equal("locked", e.ErrorMessage);
               },
               e =>
               {
                    Assert.Equal("/photo/abcdefg.txt", e.OriginalPath);
                    Assert.Equal("/photo/abcdg.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Renamed, e.Status);
               });

          fileSystem.Verify(
               x => x.MoveFile("/photo/abcdefg.txt", "/photo/abcdg.txt"),
               Times.Once);
     }
     [Fact]
     public void Execute_TheMoveFromTheTemporaryPathFails_TheFileStaysVisibleAtTheTemporaryPath()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/aa.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.FileExists("/photo/bb.txt"))
               .Returns(true);

          fileSystem
               .Setup(x => x.GenerateTemporaryPath(It.IsAny<string>()))
               .Returns("/photo/aa.tmp");

          fileSystem
               .Setup(x => x.MoveFile("/photo/aa.tmp", "/photo/aa.t"))
               .Throws(new IOException("locked"));

          var temp = "/photo/aa.tmp";

          var batch = new RenameBatch(
               new[]
               {
                    new RenameOperation("/photo/aa.txt", temp),
                    new RenameOperation(temp, "/photo/aa.t"),
                    new RenameOperation("/photo/bb.txt", "/photo/bb.t"),
               },
               new[] { "/photo/aa.txt" },
               temp);

          var planner = new Mock<IRenamePlanner>();

          planner
               .Setup(x => x.BuildPlan(
                    It.IsAny<IReadOnlyList<RenameOperation>>(),
                    It.IsAny<Func<string, string>>()))
               .Returns(new[] { batch });

          var service = CreateService(fileSystem, planner.Object);

          var request = CreateRequest("/photo/aa.txt", "/photo/bb.txt");

          var result = service.Execute(request);

          Assert.Equal(0, result.RenamedCount);
          Assert.Equal(1, result.FailedCount);
          Assert.Equal(1, result.SkippedCount);

          Assert.Collection(result.Items,
               e =>
               {
                    Assert.Equal("/photo/aa.txt", e.OriginalPath);
                    Assert.Equal("/photo/aa.tmp", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Failed, e.Status);
                    Assert.Equal("locked", e.ErrorMessage);
               },
               e =>
               {
                    Assert.Equal("/photo/bb.txt", e.OriginalPath);
                    Assert.Equal("/photo/bb.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Skipped, e.Status);
               });
     }
     [Fact]
     public void Execute_TheSourceHasDisappeared_TheChainIsNotExecuted()
     {
          var fileSystem = new Mock<IFileSystem>();

          fileSystem
               .Setup(x => x.FileExists("/photo/abcdefg.txt"))
               .Returns(true);

          var service = CreateService(fileSystem);

          var request = CreateRequest("/photo/abcdXXefg.txt", "/photo/abcdefg.txt");

          var result = service.Execute(request);

          Assert.Equal(0, result.RenamedCount);
          Assert.Equal(1, result.FailedCount);
          Assert.Equal(1, result.SkippedCount);

          Assert.Collection(result.Items,
               e =>
               {
                    Assert.Equal("/photo/abcdXXefg.txt", e.OriginalPath);
                    Assert.Equal("/photo/abcdXXefg.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Failed, e.Status);
                    Assert.Equal("Batch cannot be executed", e.ErrorMessage);
               },
               e =>
               {
                    Assert.Equal("/photo/abcdefg.txt", e.OriginalPath);
                    Assert.Equal("/photo/abcdefg.txt", e.CurrentPath);
                    Assert.Equal(ExecutionStatus.Skipped, e.Status);
               });

          fileSystem.Verify(
               x => x.MoveFile(It.IsAny<string>(), It.IsAny<string>()),
               Times.Never);
     }
}
