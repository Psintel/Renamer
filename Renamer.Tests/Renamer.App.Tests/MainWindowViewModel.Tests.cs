using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Renamer.App.Commands;
using Renamer.App.Interfaces;
using Renamer.App.Models;
using Renamer.App.Services;
using Renamer.App.ViewModels;
using Renamer.Application.DTOs;
using Renamer.Application.Enums;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests;

public class MainWindowViewModel_Tests
{
    [Fact]
    public void AddingFile_PreviewsOnce()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/file.txt"]);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);
    }

    [Fact]
    public void SettingTheRules_PreviewsOnce()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.SetRules([new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 1,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            }
        }]);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);
    }

    [Fact]
    public void TheChangesOfTheLists_ArePreviewedOnce()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);
        viewModel.FileList.AddFiles(["/tmp/b.txt"]);
        viewModel.SetRules([new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 1,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            }
        }]);

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Never);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);
    }

    [Fact]
    public void TheRequest_CarriesOnlyTheCheckedFiles()
    {
        var renameService = new Mock<IRenameService>();

        RenameRequest? request = null;

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns((RenameRequest r) =>
            {
                request = r;

                return new PreviewResult(Array.Empty<PreviewItem>());
            });

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);
        viewModel.FileList.AddFiles(["/tmp/b.txt"]);

        scheduler.RunPending();

        viewModel.FileList
            .Files
            .First(x => x.OriginalPath.EndsWith("a.txt"))
            .IsSelected = false;

        scheduler.RunPending();

        Assert.NotNull(request);
        Assert.Equal(new[] { Path.GetFullPath("/tmp/b.txt") }, request.FilePaths);
    }

    [Fact]
    public void TheChangeOfACheckbox_RecalculatesThePreview()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);

        viewModel.FileList.Files[0].IsSelected = false;

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Exactly(2));
    }

    [Fact]
    public void TheDeletion_RecalculatesThePreviewOnce()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);

        viewModel.FileList.SelectedItems.Add(viewModel.FileList.Files[0]);

        viewModel.RemoveFilesCommand.Execute(null);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task TheAddFolder_AddsTheFilesOfTheFolder()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        fileDialogService
            .Setup(x => x.OpenFolderAsync())
            .ReturnsAsync("/tmp/photo");

        var enumerator = new FakeFileEnumerator();

        enumerator.ResultByFolder["/tmp/photo"] =
            new[] { "/tmp/photo/a.txt", "/tmp/photo/b.txt" };

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            null,
            null,
            enumerator);

        await ((RelayCommandAsync)viewModel.AddFolderCommand).ExecuteAsync(null);

        scheduler.RunPending();

        Assert.Equal(
            new[] { "/tmp/photo/a.txt", "/tmp/photo/b.txt" },
            viewModel.FileList.Files.Select(x => x.OriginalPath));

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);
    }

    [Fact]
    public async Task TheAddFolder_WhenTheDialogIsCancelled_AddsNothing()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        fileDialogService
            .Setup(x => x.OpenFolderAsync())
            .ReturnsAsync((string?)null);

        var enumerator = new FakeFileEnumerator();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            null,
            null,
            enumerator);

        await ((RelayCommandAsync)viewModel.AddFolderCommand).ExecuteAsync(null);

        scheduler.RunPending();

        Assert.Empty(viewModel.FileList.Files);

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task TheAddFolder_WhenTheEnumerationFails_IsReportedToTheUser()
    {
        var renameService = new Mock<IRenameService>();

        var fileDialogService = new Mock<IFileDialogService>();

        fileDialogService
            .Setup(x => x.OpenFolderAsync())
            .ReturnsAsync("/tmp/photo");

        var enumerator = new FakeFileEnumerator
        {
            Throw = new IOException("locked")
        };

        var notifier = new FakeErrorNotifier();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            notifier,
            null,
            enumerator);

        await ((RelayCommandAsync)viewModel.AddFolderCommand).ExecuteAsync(null);

        Assert.Equal("The files could not be read.", viewModel.LastError);
        Assert.Contains("locked", viewModel.LastErrorDetails);
        Assert.True(viewModel.HasError);
        Assert.True(viewModel.AddFolderCommand.CanExecute(null));
    }

    [Fact]
    public void TheDrop_AddsTheFilesAndTheFolders()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var enumerator = new FakeFileEnumerator();

        enumerator.ResultByFolder["/tmp/folder"] = new[] { "/tmp/folder/a.txt" };

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            null,
            null,
            enumerator);

        viewModel.AddDropped(new[] { "/tmp/file.txt", "/tmp/folder" });

        scheduler.RunPending();

        Assert.Equal(
            new[] { "/tmp/file.txt", "/tmp/folder/a.txt" },
            viewModel.FileList.Files.Select(x => x.OriginalPath));

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);
    }

    [Fact]
    public async Task TheFailureOfTheDialog_IsReportedToTheUser()
    {
        var renameService = new Mock<IRenameService>();

        var fileDialogService = new Mock<IFileDialogService>();

        fileDialogService
            .Setup(x => x.OpenFilesAsync())
            .ThrowsAsync(new FileDialogFailedException(new Exception("aborted")));

        var notifier = new FakeErrorNotifier();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            null,
            notifier);

        await ((RelayCommandAsync)viewModel.AddFileCommand).ExecuteAsync(null);

        Assert.Equal("The file dialog could not be opened.", viewModel.LastError);
        Assert.Contains("aborted", viewModel.LastErrorDetails);
        Assert.True(viewModel.HasError);
        Assert.True(viewModel.AddFileCommand.CanExecute(null));
    }

    [Fact]
    public void TheFailureOfThePreview_IsReportedToTheUser()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Throws(new InvalidOperationException("disk is gone"));

        var fileDialogService = new Mock<IFileDialogService>();

        var notifier = new FakeErrorNotifier();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            notifier);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);

        scheduler.RunPending();

        Assert.Equal("The preview failed.", viewModel.LastError);
        Assert.Contains("disk is gone", viewModel.LastErrorDetails);
        Assert.True(viewModel.HasError);
    }

    [Fact]
    public async Task TheExecute_RunsOnTheSameRequestTheUserSees()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        renameService
            .Setup(x => x.Execute(It.IsAny<RenameRequest>()))
            .Returns(new ExecutionResult(Array.Empty<FileExecutionResult>()));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);
        viewModel.FileList.AddFiles(["/tmp/b.txt"]);

        scheduler.RunPending();

        viewModel.FileList
            .Files
            .First(x => x.OriginalPath.EndsWith("a.txt"))
            .IsSelected = false;

        scheduler.RunPending();

        RenameRequest? request = null;

        renameService
            .Setup(x => x.Execute(It.IsAny<RenameRequest>()))
            .Returns(new ExecutionResult(Array.Empty<FileExecutionResult>()))
            .Callback<RenameRequest>(r => request = r);

        await ((RelayCommandAsync)viewModel.ExecuteCommand).ExecuteAsync(null);

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Exactly(3));

        renameService.Verify(
            x => x.Execute(It.IsAny<RenameRequest>()),
            Times.Once);

        Assert.NotNull(request);
        Assert.Equal(new[] { Path.GetFullPath("/tmp/b.txt") }, request!.FilePaths);
    }

    [Fact]
    public async Task TheExecute_ShowsTheSummaryWithTheCounts()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        renameService
            .Setup(x => x.Execute(It.IsAny<RenameRequest>()))
            .Returns(new ExecutionResult(new[]
            {
                new FileExecutionResult("/tmp/a.txt", "/tmp/1.txt", ExecutionStatus.Renamed),
                new FileExecutionResult("/tmp/b.txt", "/tmp/2.txt", ExecutionStatus.Renamed),
                new FileExecutionResult("/tmp/c.txt", "/tmp/c.txt", ExecutionStatus.Skipped),
                new FileExecutionResult("/tmp/d.txt", "/tmp/d.txt", ExecutionStatus.Failed, "in use"),
            }));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        await ((RelayCommandAsync)viewModel.ExecuteCommand).ExecuteAsync(null);

        Assert.Equal("Renamed: 2, skipped: 1, failed: 1.", viewModel.LastSummary);
        Assert.True(viewModel.HasSummary);
        Assert.False(viewModel.HasError);
    }

    [Fact]
    public async Task TheExecute_KeepsTheErrorsOfTheFailedFiles()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        renameService
            .Setup(x => x.Execute(It.IsAny<RenameRequest>()))
            .Returns(new ExecutionResult(new[]
            {
                new FileExecutionResult("/tmp/a.txt", "/tmp/a.txt", ExecutionStatus.Failed, "in use"),
            }));

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);

        scheduler.RunPending();

        await ((RelayCommandAsync)viewModel.ExecuteCommand).ExecuteAsync(null);

        var row = viewModel.FileList.Files.Single(x => x.OriginalPath.EndsWith("a.txt"));

        Assert.Equal(RowStatus.Failed, row.RowStatus);
        Assert.Equal("in use", row.ErrorMessage);
        Assert.Equal("in use", row.ErrorDescription);
    }

    [Fact]
    public async Task TheExecute_DoesNotStartWhenThePreviewHasConflicts()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(new[]
            {
                new PreviewItem(
                    "/tmp/a.txt",
                    "/tmp/b.txt",
                    RenameStatus.Success,
                    null,
                    null,
                    ConflictKind.External),
            }));

        var fileDialogService = new Mock<IFileDialogService>();

        var dialogService = new FakeDialogService();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            null,
            dialogService);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);

        scheduler.RunPending();

        await ((RelayCommandAsync)viewModel.ExecuteCommand).ExecuteAsync(null);

        renameService.Verify(
            x => x.Execute(It.IsAny<RenameRequest>()),
            Times.Never);

        Assert.Null(viewModel.LastSummary);
        Assert.True(viewModel.IsBusy == false);
        Assert.Contains(
            "/tmp/a.txt -> /tmp/b.txt (a file already exists)",
            dialogService.ConflictPaths);
    }

    [Fact]
    public async Task TheExecute_ContinuesWithoutTheConflictedFiles()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(new[]
            {
                new PreviewItem(
                    "/tmp/a.txt",
                    "/tmp/b.txt",
                    RenameStatus.Success,
                    null,
                    null,
                    ConflictKind.External),
                new PreviewItem(
                    "/tmp/c.txt",
                    "/tmp/d.txt",
                    RenameStatus.Success,
                    null,
                    null,
                    ConflictKind.None),
            }));

        RenameRequest? request = null;

        renameService
            .Setup(x => x.Execute(It.IsAny<RenameRequest>()))
            .Returns(new ExecutionResult(Array.Empty<FileExecutionResult>()))
            .Callback<RenameRequest>(r => request = r);

        var fileDialogService = new Mock<IFileDialogService>();

        var dialogService = new FakeDialogService { Proceed = true };

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler,
            null,
            dialogService);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);
        viewModel.FileList.AddFiles(["/tmp/c.txt"]);

        scheduler.RunPending();

        await ((RelayCommandAsync)viewModel.ExecuteCommand).ExecuteAsync(null);

        renameService.Verify(
            x => x.Execute(It.IsAny<RenameRequest>()),
            Times.Once);

        Assert.NotNull(request);
        Assert.Equal(new[] { Path.GetFullPath("/tmp/c.txt") }, request!.FilePaths);

        var conflicted = viewModel.FileList.Files.Single(x => x.OriginalPath.EndsWith("a.txt"));

        Assert.Equal(RowStatus.Skipped, conflicted.RowStatus);
        Assert.Equal("The file was not renamed because of the conflict.", conflicted.ErrorMessage);
        Assert.Equal(Path.GetFullPath("/tmp/a.txt"), conflicted.NewPath);

        var renamed = viewModel.FileList.Files.Single(x => x.OriginalPath.EndsWith("c.txt"));

        Assert.NotEqual(RowStatus.Skipped, renamed.RowStatus);

        Assert.Equal(
            "Renamed: 0, skipped: 0, failed: 0. Conflicts skipped: 1.",
            viewModel.LastSummary);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task TheExecute_BlocksTheDangerousActionsWhileItRuns()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var entered = new ManualResetEventSlim(false);

        var gate = new ManualResetEventSlim(false);

        renameService
            .Setup(x => x.Execute(It.IsAny<RenameRequest>()))
            .Returns(() =>
            {
                entered.Set();

                gate.Wait(5000);

                return new ExecutionResult(Array.Empty<FileExecutionResult>());
            });

        var fileDialogService = new Mock<IFileDialogService>();

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object,
            scheduler);

        var run = ((RelayCommandAsync)viewModel.ExecuteCommand).ExecuteAsync(null);

        Assert.True(entered.Wait(5000));

        Assert.True(viewModel.IsBusy);
        Assert.False(viewModel.ExecuteCommand.CanExecute(null));
        Assert.False(viewModel.AddFileCommand.CanExecute(null));
        Assert.False(viewModel.RemoveFilesCommand.CanExecute(null));

        gate.Set();

        await run;

        Assert.False(viewModel.IsBusy);
        Assert.True(viewModel.ExecuteCommand.CanExecute(null));
        Assert.True(viewModel.RemoveFilesCommand.CanExecute(null));
    }

    [Fact]
    public void AddingARule_ShowsItInTheTable()
    {
        var viewModel = CreateViewModel(out _, out _);

        viewModel.AddRule(CreateRemoveRule());

        Assert.Single(viewModel.RuleList.Rules);
        Assert.Equal("Remove", viewModel.RuleList.Rules[0].Name);
    }

    [Fact]
    public void TheRulesOfTheRename_AreTheRulesOfTheTable()
    {
        var viewModel = CreateViewModel(out _, out _);

        viewModel.AddRule(CreateRemoveRule());

        var rules = viewModel.GetRules();

        Assert.Single(rules);
        Assert.Equal("remove", rules[0].Options.Key);
    }

    [Fact]
    public void TheDeleteCommand_RemovesTheChosenRule()
    {
        var viewModel = CreateViewModel(out _, out _);

        viewModel.AddRule(CreateRemoveRule());
        viewModel.AddRule(CreateRemoveRule());

        viewModel.RuleList.Select(0);

        viewModel.DeleteRuleCommand.Execute(null);

        Assert.Single(viewModel.RuleList.Rules);
        Assert.Equal("Insert", viewModel.RuleList.Rules[0].Name);
        Assert.Single(viewModel.GetRules());
    }

    [Fact]
    public void TheUpCommand_MovesTheChosenRuleUp()
    {
        var viewModel = CreateViewModel(out _, out _);

        viewModel.AddRule(CreateRemoveRule());
        viewModel.AddRule(CreateInsertRule());

        viewModel.RuleList.Select(1);

        viewModel.MoveRuleUpCommand.Execute(null);

        Assert.Equal("Insert", viewModel.RuleList.Rules[0].Name);
    }

    [Fact]
    public void TheDownCommand_MovesTheChosenRuleDown()
    {
        var viewModel = CreateViewModel(out _, out _);

        viewModel.AddRule(CreateRemoveRule());
        viewModel.AddRule(CreateInsertRule());

        viewModel.RuleList.Select(0);

        viewModel.MoveRuleDownCommand.Execute(null);

        Assert.Equal("Insert", viewModel.RuleList.Rules[0].Name);
    }

    [Fact]
    public void TheChangeOfTheRules_RecalculatesThePreview()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        var scheduler = new ManualPreviewScheduler();

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            new Mock<IFileDialogService>().Object,
            scheduler);

        viewModel.FileList.AddFiles(["/tmp/a.txt"]);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);

        viewModel.AddRule(CreateRemoveRule());

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Exactly(2));
    }

    private static RuleDto CreateRemoveRule()
    {
        return new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 1,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            },
            IsEnabled = true
        };
    }

    private static RuleDto CreateInsertRule()
    {
        return new RuleDto
        {
            Options = new InsertRuleOptions
            {
                Position = 1,
                Text = "-"
            },
            IsEnabled = true
        };
    }

    private static MainWindowViewModel CreateViewModel(
        out Mock<IRenameService> renameService,
        out ManualPreviewScheduler scheduler)
    {
        renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        scheduler = new ManualPreviewScheduler();

        return new MainWindowViewModel(
            renameService.Object,
            new Mock<IFileDialogService>().Object,
            scheduler);
    }

    private sealed class FakeFileEnumerator : IFileEnumerator
    {
        public Dictionary<string, IReadOnlyList<string>> ResultByFolder { get; } = new();

        public IOException? Throw { get; set; }

        public IReadOnlyList<string> Enumerate(IEnumerable<string> paths)
        {
            if (Throw is not null)
                throw Throw;

            var files = new List<string>();

            foreach (var path in paths)
            {
                if (ResultByFolder.TryGetValue(path, out var ofFolder))
                    files.AddRange(ofFolder);
                else
                    files.Add(path);
            }

            return files;
        }
    }

    private sealed class FakeErrorNotifier : IErrorNotifier
    {
        public string? Message { get; private set; }
        public Exception? Exception { get; private set; }

        public event EventHandler<ErrorNotification>? ErrorNotified;

        public void Notify(string message, Exception? exception = null)
        {
            Message = message;
            Exception = exception;

            ErrorNotified?.Invoke(this, new ErrorNotification(message, exception));
        }
    }

    private sealed class FakeDialogService : IDialogService
    {
        public IReadOnlyList<string> ConflictPaths { get; private set; } = Array.Empty<string>();

        public bool Proceed { get; set; }

        public Task<bool> ShowConflictsAsync(IReadOnlyList<string> paths)
        {
            ConflictPaths = paths;

            return Task.FromResult(Proceed);
        }
    }

    private sealed class ManualPreviewScheduler : IPreviewScheduler
    {
        private Action? _pending;

        public void Schedule(Action action)
        {
            _pending = action;
        }

        public void RunPending()
        {
            var action = _pending;

            _pending = null;

            action?.Invoke();
        }
    }
}
