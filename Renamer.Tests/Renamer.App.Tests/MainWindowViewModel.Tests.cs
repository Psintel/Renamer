using System;
using Moq;
using Renamer.App.Interfaces;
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

        // The preview is not run on every change, it is scheduled: the changes that come
        // while the preview is pending are one preview.
        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Never);

        scheduler.RunPending();

        renameService.Verify(
            x => x.Preview(It.IsAny<RenameRequest>()),
            Times.Once);
    }

    /// <summary>
    /// The scheduler of the preview that does nothing until it is told to: the pending action
    /// replaces the previous one, like the scheduler of the application does.
    /// </summary>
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
