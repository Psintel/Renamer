using System;
using Moq;
using Renamer.App.Commands;
using Renamer.App.Interfaces;
using Renamer.App.Services;
using Renamer.App.ViewModels;
using Renamer.Application.DTOs;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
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
    public void AddingRule_PreviewsOnce()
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

        viewModel.AddRule(new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 1,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            }
        });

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
        viewModel.AddRule(new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 1,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            }
        });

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
