using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Input;
using Avalonia.Automation.Peers;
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

            // The cell of the row shows the name of the file, not the whole path.
            Assert.Contains("a.txt", marks);
            Assert.DoesNotContain("b.txt", marks);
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

            // The cell of the row shows the name of the file, not the whole path.
            Assert.Contains("a.txt", marks);
            Assert.DoesNotContain("b.txt", marks);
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

    [Fact]
    public void TheTableOfTheFiles_ShowsTheNameAndTheFolderOfEveryFile()
    {
        Run(() =>
        {
            var (window, _) = CreateWindow();

            var path = Path.GetFullPath("/photo/b.txt");
            var name = Path.GetFileName(path);
            var folder = Path.GetDirectoryName(path)!;

            var texts = window.GetVisualDescendants()
                .OfType<TextBlock>()
                .Select(x => x.Text)
                .OfType<string>()
                .ToList();

            // The name of the file and its folder are in the table, the whole path is not:
            // the path never changes, the name is the only part the rules work with.
            Assert.Contains(name, texts);
            Assert.Contains(folder, texts);

            Assert.DoesNotContain(texts, x => x.Contains(path));
        });
    }

    [Fact]
    public void EveryCommandOfTheViewModel_IsBoundToARealButtonOfTheWindow()
    {
        Run(() =>
        {
            var (window, viewModel) = CreateWindow();

            var commands = GetCommandsOfTheViewModel(viewModel);

            // The list of the commands of the window: it is a contract between the view model
            // and the buttons of the window.
            Assert.Equal(
                new[]
                {
                    "AddFileCommand",
                    "AddFolderCommand",
                    "DeleteRuleCommand",
                    "ExecuteCommand",
                    "MoveRuleDownCommand",
                    "MoveRuleUpCommand",
                    "RemoveFilesCommand",
                    "ToggleThemeCommand"
                },
                commands.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray());

            var bound = window.GetVisualDescendants()
                .OfType<Button>()
                .Select(x => (Button: x, Command: x.Command))
                .Where(x => x.Command is not null)
                .ToList();

            foreach (var (name, command) in commands)
            {
                var buttons = bound
                    .Where(x => ReferenceEquals(x.Command, command))
                    .Select(x => x.Button)
                    .ToList();

                Assert.True(
                    buttons.Count > 0,
                    $"The command {name} of the view model is not bound to any button of the window.");

                var button = Assert.Single(buttons);

                Assert.True(button.IsEffectivelyEnabled, $"The button of the command {name} is disabled.");

                Assert.True(command.CanExecute(null), $"The command {name} cannot be executed.");

                if (ExpectedContents.TryGetValue(name, out var content))
                    Assert.Equal(content, Assert.IsType<string>(button.Content));
                else
                    Assert.Same(window.FindControl<Button>("ThemeButton"), button);
            }

            // Every command of the view model has its own button and no button of the window
            // serves two commands of the view model.
            var buttonsOfTheViewModel = bound
                .Count(x => commands.Values.Any(y => ReferenceEquals(y, x.Command)));

            Assert.Equal(commands.Count, buttonsOfTheViewModel);
        });
    }

    [Fact]
    public void TheRemoveButton_WhenItIsClicked_RemovesTheSelectedRows()
    {
        Run(() =>
        {
            var (window, viewModel) = CreateWindow();

            var table = window.FindControl<TableView>("FilesTable")!;

            var removed = viewModel.FileList.Files[1].OriginalPath;

            table.Selection.Select(1);

            var button = window.FindControl<Button>("RemoveFilesButton")!;

            // The click of the real button: the same path as a click of the mouse.
            new ButtonAutomationPeer(button).Invoke();

            Assert.Equal(2, viewModel.FileList.Files.Count);
            Assert.DoesNotContain(viewModel.FileList.Files, x => x.OriginalPath == removed);
        });
    }

    [Fact]
    public void TheAddFilesButton_WhenItIsClicked_AddsTheChosenFiles()
    {
        Run(() =>
        {
            var chosen = Path.GetFullPath("/photo/chosen.txt");

            var fileDialogService = new Mock<IFileDialogService>();

            fileDialogService
                .Setup(x => x.OpenFilesAsync())
                .ReturnsAsync(new[] { chosen });

            var fileEnumerator = new Mock<IFileEnumerator>();

            fileEnumerator
                .Setup(x => x.Enumerate(It.IsAny<IEnumerable<string>>()))
                .Returns(new[] { chosen });

            var (window, viewModel) = CreateWindow(
                CreateRenameService(),
                fileDialogService.Object,
                fileEnumerator.Object);

            var button = window.GetVisualDescendants()
                .OfType<Button>()
                .Single(x => x.Content is string content && content == "Add Files");

            // The click of the real button: the same path as a click of the mouse.
            new ButtonAutomationPeer(button).Invoke();

            Dispatcher.UIThread.RunJobs();

            Assert.Contains(viewModel.FileList.Files, x => x.OriginalPath == chosen);
        });
    }

    private void Run(Action action)
    {
        _fixture.Session
            .Dispatch(action, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    /// <summary>
    /// The commands of the view model and the titles of the buttons that carry them.
    /// The theme button is not in the list: its title is the name of the theme.
    /// </summary>
    private static readonly Dictionary<string, string> ExpectedContents = new(StringComparer.Ordinal)
    {
        ["AddFileCommand"] = "Add Files",
        ["AddFolderCommand"] = "Add Folder",
        ["RemoveFilesCommand"] = "Remove File",
        ["ExecuteCommand"] = "Rename",
        ["DeleteRuleCommand"] = "Delete",
        ["MoveRuleUpCommand"] = "Up",
        ["MoveRuleDownCommand"] = "Down"
    };

    /// <summary>
    /// The public commands of the view model and the command that every property returns.
    /// </summary>
    private static Dictionary<string, ICommand> GetCommandsOfTheViewModel(MainWindowViewModel viewModel)
    {
        var commands = new Dictionary<string, ICommand>(StringComparer.Ordinal);

        var properties = typeof(MainWindowViewModel)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => typeof(ICommand).IsAssignableFrom(x.PropertyType))
            .OrderBy(x => x.Name, StringComparer.Ordinal);

        foreach (var property in properties)
        {
            commands.Add(
                property.Name,
                Assert.IsAssignableFrom<ICommand>(property.GetValue(viewModel)));
        }

        return commands;
    }

    private static (MainWindow Window, MainWindowViewModel ViewModel) CreateWindow()
    {
        return CreateWindow(CreateRenameService());
    }

    private static IRenameService CreateRenameService()
    {
        var renameService = new Mock<IRenameService>();

        renameService
            .Setup(x => x.Preview(It.IsAny<RenameRequest>()))
            .Returns(new PreviewResult(Array.Empty<PreviewItem>()));

        return renameService.Object;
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

        return CreateWindow(renameService, fileDialogService.Object, null);
    }

    private static (MainWindow Window, MainWindowViewModel ViewModel) CreateWindow(
        IRenameService renameService,
        IFileDialogService fileDialogService,
        IFileEnumerator? fileEnumerator)
    {
        var viewModel = new MainWindowViewModel(
            renameService,
            fileDialogService,
            new ImmediatePreviewScheduler(),
            fileEnumerator: fileEnumerator);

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
