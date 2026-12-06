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

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object);

        viewModel.FileList.AddFiles(new List<string>{"/tmp/file.txt"});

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

        var viewModel = new MainWindowViewModel(
            renameService.Object,
            fileDialogService.Object);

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
            Times.Once);
    }
}
