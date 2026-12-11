using System;
using System.IO;
using System.Linq;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Moq;
using Renamer.App.Interfaces;
using Renamer.App.ViewModels;
using Renamer.App.Views;
using Renamer.Application.Enums;
using Renamer.Application.Interfaces;
using Renamer.Application.Models;
using AvaloniaApplication = Avalonia.Application;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Tests.Renamer.App.Tests;

[Collection(AvaloniaCollection.Name)]
public class MainWindow_Tests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public MainWindow_Tests(HeadlessAvaloniaFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void TheTableOfTheFiles_SelectsSeveralRows()
    {
        Run(() =>
        {
            var (window, viewModel) = CreateWindow();

            var table = window.FindControl<TableView>("FilesTable");

            Assert.NotNull(table);
            Assert.Equal(SelectionMode.Multiple, table!.SelectionMode);

            AddFiles(viewModel);

            table.Selection.Select(0);
            table.Selection.Select(2);

            var selected = viewModel.FileList.SelectedItems.OfType<FileRowViewModel>().ToList();

            Assert.Equal(2, selected.Count);
            Assert.Same(viewModel.FileList.Files[0], selected[0]);
            Assert.Same(viewModel.FileList.Files[2], selected[1]);
        });
    }

    [Fact]
    public void TheRemoveButton_RemovesTheSelectedRowsOnly()
    {
        Run(() =>
        {
            var (window, viewModel) = CreateWindow();

            var table = window.FindControl<TableView>("FilesTable")!;

            AddFiles(viewModel);

            var b = viewModel.FileList.Files[1].OriginalPath;

            table.Selection.Select(1);

            var button = window.FindControl<Button>("RemoveFilesButton");

            Assert.NotNull(button);

            button!.Command!.Execute(null);

            Assert.Equal(2, viewModel.FileList.Files.Count);
            Assert.DoesNotContain(viewModel.FileList.Files, x => x.OriginalPath == b);
            Assert.Empty(viewModel.FileList.SelectedItems);
            Assert.Empty(table.SelectedItems!);
        });
    }

    [Fact]
    public void TheRemoveButton_KeepsTheRowsThatAreNotSelected()
    {
        Run(() =>
        {
            var (window, viewModel) = CreateWindow();

            var table = window.FindControl<TableView>("FilesTable")!;

            AddFiles(viewModel);

            var a = viewModel.FileList.Files[0].OriginalPath;

            table.Selection.Select(1);

            viewModel.FileList.Files[0].IsSelected = false;

            window.FindControl<Button>("RemoveFilesButton")!.Command!.Execute(null);

            Assert.Equal(2, viewModel.FileList.Files.Count);
            Assert.Contains(viewModel.FileList.Files, x => x.OriginalPath == a);
        });
    }

    [Fact]
    public void TheConflictedRow_IsHighlightedInTheTable()
    {
        Run(() =>
        {
            var (window, _) = CreateWindowWithPreview(new[]
            {
                new PreviewItem(
                    Path.GetFullPath("/photo/a.txt"),
                    Path.GetFullPath("/photo/a.txt"),
                    RenameStatus.Success,
                    null,
                    null,
                    ConflictKind.Internal),
                new PreviewItem(
                    Path.GetFullPath("/photo/b.txt"),
                    Path.GetFullPath("/photo/b.txt"),
                    RenameStatus.Success,
                    null,
                    null,
                    ConflictKind.None),
            });

            var marks = window.GetVisualDescendants()
                .OfType<TextBlock>()
                .Where(x => x.Classes.Contains("conflict"))
                .Select(x => x.Text)
                .ToList();

            Assert.Contains(Path.GetFullPath("/photo/a.txt"), marks);
            Assert.DoesNotContain(Path.GetFullPath("/photo/b.txt"), marks);
        });
    }

    [Fact]
    public void TheFailedRow_IsHighlightedInTheTable()
    {
        Run(() =>
        {
            var (window, _) = CreateWindowWithPreview(new[]
            {
                new PreviewItem(
                    Path.GetFullPath("/photo/a.txt"),
                    Path.GetFullPath("/photo/a.txt"),
                    RenameStatus.Failed,
                    "Remove",
                    new RuleError(
                        RuleErrorCode.InvalidRange,
                        "End index is outside the valid range"),
                    ConflictKind.None),
                new PreviewItem(
                    Path.GetFullPath("/photo/b.txt"),
                    Path.GetFullPath("/photo/b.txt"),
                    RenameStatus.Success,
                    null,
                    null,
                    ConflictKind.None),
            });

            var marks = window.GetVisualDescendants()
                .OfType<TextBlock>()
                .Where(x => x.Classes.Contains("failed"))
                .Select(x => x.Text)
                .ToList();

            Assert.Contains(Path.GetFullPath("/photo/a.txt"), marks);
            Assert.DoesNotContain(Path.GetFullPath("/photo/b.txt"), marks);
        });
    }

    [Fact]
    public void TheThemeButton_SwitchesTheThemeOfTheApplication()
    {
        Run(() =>
        {
            var (window, viewModel) = CreateWindow();

            var button = window.FindControl<Button>("ThemeButton");

            Assert.NotNull(button);

            var before = AvaloniaApplication.Current!.ActualThemeVariant;
            var nameBefore = viewModel.ThemeName;

            button!.Command!.Execute(null);

            Assert.NotEqual(before, AvaloniaApplication.Current!.ActualThemeVariant);
            Assert.NotEqual(nameBefore, viewModel.ThemeName);
        });
    }

    private void Run(Action action)
    {
        _fixture.Session
            .Dispatch(action, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    private static (MainWindow Window, MainWindowViewModel ViewModel) CreateWindow()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        return CreateWindow(renameService.Object);
    }

    private static (MainWindow Window, MainWindowViewModel ViewModel) CreateWindowWithPreview(
        PreviewItem[] items)
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(items));

        return CreateWindow(renameService.Object);
    }

    private static (MainWindow Window, MainWindowViewModel ViewModel) CreateWindow(
        IRenameService renameService)
    {
        var fileDialogService = new Mock<IFileDialogService>();

        var viewModel = new MainWindowViewModel(
            renameService,
            fileDialogService.Object,
            new ImmediatePreviewScheduler());

        var window = new MainWindow
        {
            DataContext = viewModel
        };

        window.Show();

        Dispatcher.UIThread.RunJobs();

        viewModel.FileList.AddFiles(
        [
            Path.GetFullPath("/photo/a.txt"),
            Path.GetFullPath("/photo/b.txt"),
            Path.GetFullPath("/photo/c.txt")
        ]);

        Dispatcher.UIThread.RunJobs();

        return (window, viewModel);
    }

    private static void AddFiles(MainWindowViewModel viewModel)
    {
        viewModel.FileList.AddFiles(
        [
            Path.GetFullPath("/photo/a.txt"),
            Path.GetFullPath("/photo/b.txt"),
            Path.GetFullPath("/photo/c.txt")
        ]);

        Dispatcher.UIThread.RunJobs();
    }

    private sealed class ImmediatePreviewScheduler : IPreviewScheduler
    {
        public void Schedule(Action action)
        {
            action();
        }
    }
}
