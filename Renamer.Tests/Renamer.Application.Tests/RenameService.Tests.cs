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
}
