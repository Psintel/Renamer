using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia.Data.Converters;
using Renamer.App.Models;
using Renamer.App.Services;
using Renamer.App.ViewModels;
using Renamer.Application.Enums;
using Renamer.Application.Models;
using Renamer.Application.Services;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Tests.Renamer.App.Tests;

public class FileListViewModel_Tests
{
    [Fact]
    public void SortingByName_OrdersRowsAscending()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/b.txt"]);
        viewModel.AddFiles(["/tmp/a.txt"]);

        viewModel.SortByCommand.Execute(SortColumns.Name);

        Assert.Equal(
            new[] { Path.GetFullPath("/tmp/a.txt"), Path.GetFullPath("/tmp/b.txt") },
            viewModel.Files.Select(x => x.OriginalPath));

        Assert.Equal(SortColumns.Name, viewModel.SortState.Column);
        Assert.False(viewModel.SortState.Descending);
    }

    [Fact]
    public void SortingByName_OrdersTheFilesOfDifferentFoldersByTheirName()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/b/z.txt"]);
        viewModel.AddFiles(["/tmp/a/a.txt"]);

        viewModel.SortByCommand.Execute(SortColumns.Name);

        Assert.Equal(
            new[] { Path.GetFullPath("/tmp/a/a.txt"), Path.GetFullPath("/tmp/b/z.txt") },
            viewModel.Files.Select(x => x.OriginalPath));
    }

    [Fact]
    public void SortingByTheFolder_OrdersRowsByTheirFolder()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/b/z.txt"]);
        viewModel.AddFiles(["/tmp/a/a.txt"]);

        viewModel.SortByCommand.Execute(SortColumns.Folder);

        Assert.Equal(
            new[] { Path.GetFullPath("/tmp/a/a.txt"), Path.GetFullPath("/tmp/b/z.txt") },
            viewModel.Files.Select(x => x.OriginalPath));

        Assert.Equal(SortColumns.Folder, viewModel.SortState.Column);
    }

    [Fact]
    public void SortingByTheSameColumnTwice_OrdersRowsDescending()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/b.txt"]);
        viewModel.AddFiles(["/tmp/a.txt"]);

        viewModel.SortByCommand.Execute(SortColumns.Name);
        viewModel.SortByCommand.Execute(SortColumns.Name);

        Assert.Equal(
            new[] { Path.GetFullPath("/tmp/b.txt"), Path.GetFullPath("/tmp/a.txt") },
            viewModel.Files.Select(x => x.OriginalPath));

        Assert.True(viewModel.SortState.Descending);
    }

    [Fact]
    public void SortingByAnotherColumn_StartsFromTheBeginning()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/a.txt"]);
        viewModel.AddFiles(["/tmp/b.txt"]);

        viewModel.SortByCommand.Execute(SortColumns.Name);
        viewModel.SortByCommand.Execute(SortColumns.Name);
        viewModel.SortByCommand.Execute(SortColumns.NewName);

        Assert.False(viewModel.SortState.Descending);
        Assert.Equal(SortColumns.NewName, viewModel.SortState.Column);
    }

    [Fact]
    public void AddingAFile_PutsItIntoTheSortedPosition()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/b.txt"]);
        viewModel.AddFiles(["/tmp/c.txt"]);

        viewModel.SortByCommand.Execute(SortColumns.Name);

        viewModel.AddFiles(["/tmp/a.txt"]);

        Assert.Equal(
            new[]
            {
                Path.GetFullPath("/tmp/a.txt"),
                Path.GetFullPath("/tmp/b.txt"),
                Path.GetFullPath("/tmp/c.txt")
            },
            viewModel.Files.Select(x => x.OriginalPath));
    }

    [Fact]
    public void SortingKeepsTheIncludedRows()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles(["/tmp/b.txt"]);
        viewModel.AddFiles(["/tmp/a.txt"]);

        var row = viewModel.Files.First();

        row.IsSelected = false;

        Assert.Equal(1, viewModel.IncludedCount);

        viewModel.SortByCommand.Execute(SortColumns.Name);

        Assert.False(viewModel.Files.Last().IsSelected);
        Assert.Equal(1, viewModel.IncludedCount);
    }

    [Fact]
    public void SortArrowConverter_ShowsTheArrowOfTheSortedColumnOnly()
    {
        IValueConverter converter = SortArrowConverter.Instance;

        var state = new SortState(SortColumns.Name, false);

        Assert.Equal(
            "\u25B2",
            converter.Convert(state, typeof(string), SortColumns.Name, CultureInfo.InvariantCulture));

        Assert.Equal(
            string.Empty,
            converter.Convert(state, typeof(string), SortColumns.NewName, CultureInfo.InvariantCulture));

        var descending = new SortState(SortColumns.Name, true);

        Assert.Equal(
            "\u25BC",
            converter.Convert(descending, typeof(string), SortColumns.Name, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void SortArrowConverter_WorksWithAMultiBinding()
    {
        IMultiValueConverter converter = SortArrowConverter.Instance;

        var values = new List<object?>
        {
            new SortState(SortColumns.Name, false),
            SortColumns.Name
        };

        Assert.Equal(
            "\u25B2",
            converter.Convert(values, typeof(string), null, CultureInfo.InvariantCulture));

        values[1] = SortColumns.NewName;

        Assert.Equal(
            string.Empty,
            converter.Convert(values, typeof(string), null, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void AddFiles_WithAnInvalidPath_IgnoresThePath()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles([""]);
        viewModel.AddFiles([Path.GetFullPath("/photo/test.txt")]);

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(Path.GetFullPath("/photo/test.txt"), row.OriginalPath);
    }

    [Fact]
    public void AddFiles_DeduplicatesThePathTheWayTheDiskOfThePlatformDoes()
    {
        var viewModel = new FileListViewModel();

        var lower = Path.GetFullPath("/photo/case.txt");
        var upper = Path.GetFullPath("/photo/CASE.txt");

        viewModel.AddFiles([lower]);
        viewModel.AddFiles([upper]);

        if (OperatingSystem.IsWindows())
        {
            // The disk of Windows does not know the case of the name: it is the same file.
            Assert.Single(viewModel.Files);
        }
        else
        {
            Assert.Equal(2, viewModel.Files.Count);
        }
    }

    [Fact]
    public void Update_WithConflict_ShowsTheConflictInTheRow()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Success,
                null,
                null,
                ConflictKind.Internal)));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(RowStatus.Conflict, row.RowStatus);
        Assert.Equal(ConflictKind.Internal, row.Conflict);
        Assert.Equal("Another file targets the same name", row.ErrorDescription);
    }

    [Fact]
    public void Update_WithExternalConflict_ShowsTheConflictInTheRow()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Success,
                null,
                null,
                ConflictKind.External)));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(RowStatus.Conflict, row.RowStatus);
        Assert.Equal(ConflictKind.External, row.Conflict);
        Assert.Equal("File already exists", row.ErrorDescription);
    }

    [Fact]
    public void Update_WithRuleError_ShowsTheErrorInTheRow()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Failed,
                "Remove",
                new RuleError(
                    RuleErrorCode.InvalidRange,
                    "End index is outside the valid range"),
                ConflictKind.None)));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(RowStatus.Failed, row.RowStatus);
        Assert.Equal(
            "Remove: End index is outside the valid range",
            row.ErrorDescription);
        Assert.Equal(RuleErrorCode.InvalidRange, row.RuleErrorCode);
    }

    [Fact]
    public void Update_WhenTheErrorIsGone_ClearsTheErrorCode()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Failed,
                "Remove",
                new RuleError(
                    RuleErrorCode.InvalidRange,
                    "End index is outside the valid range"),
                ConflictKind.None)));

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Success,
                null,
                null,
                ConflictKind.None)));

        var row = Assert.Single(viewModel.Files);

        Assert.Null(row.RuleErrorCode);
        Assert.Null(row.ErrorMessage);
    }

    [Fact]
    public void Update_WithoutConflict_ClearsTheConflictOfTheRow()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Success,
                null,
                null,
                ConflictKind.Internal)));

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                path,
                RenameStatus.Success,
                null,
                null,
                ConflictKind.None)));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(RowStatus.Success, row.RowStatus);
        Assert.Equal(ConflictKind.None, row.Conflict);
        Assert.Null(row.ErrorDescription);
    }

    [Fact]
    public void GetIncludedPaths_CarriesOnlyTheCheckedFiles()
    {
        var viewModel = new FileListViewModel();

        var a = Path.GetFullPath("/photo/a.txt");
        var b = Path.GetFullPath("/photo/b.txt");

        viewModel.AddFiles([a]);
        viewModel.AddFiles([b]);

        viewModel.Files.First(x => x.OriginalPath == a).IsSelected = false;

        Assert.Equal(new[] { b }, viewModel.GetIncludedPaths());
    }

    [Fact]
    public void TheExcludedFile_KeepsItsNameAndHasNoError()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        var row = Assert.Single(viewModel.Files);

        row.IsSelected = false;

        Assert.Equal(RowStatus.NotIncluded, row.RowStatus);
        Assert.Equal(row.OriginalPath, row.NewPath);
        Assert.Null(row.ErrorDescription);
        Assert.Equal(ConflictKind.None, row.Conflict);
    }

    [Fact]
    public void Update_WithTheExcludedFile_ShowsTheFileAsNotIncluded()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        var row = Assert.Single(viewModel.Files);

        row.IsSelected = false;

        viewModel.Update(CreatePreview());

        Assert.Equal(RowStatus.NotIncluded, row.RowStatus);
        Assert.Equal(row.OriginalPath, row.NewPath);
        Assert.Null(row.ErrorDescription);
        Assert.Equal(ConflictKind.None, row.Conflict);
    }

    [Fact]
    public void Update_WithoutTheCheckedFile_ShowsTheFileAsPending()
    {
        var viewModel = new FileListViewModel();

        var path = Path.GetFullPath("/photo/test.txt");

        viewModel.AddFiles([path]);

        viewModel.Update(CreatePreview(
            new PreviewItem(
                path,
                Path.GetFullPath("/photo/other.txt"),
                RenameStatus.Success,
                null,
                null,
                ConflictKind.None)));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(RowStatus.Success, row.RowStatus);

        viewModel.Update(CreatePreview());

        Assert.Equal(RowStatus.Pending, row.RowStatus);
    }

    [Fact]
    public void TheIncludedCount_CountsTheCheckedFiles()
    {
        var viewModel = new FileListViewModel();

        var a = Path.GetFullPath("/photo/a.txt");
        var b = Path.GetFullPath("/photo/b.txt");

        viewModel.AddFiles([a]);
        viewModel.AddFiles([b]);

        Assert.Equal(2, viewModel.IncludedCount);

        viewModel.Files.First(x => x.OriginalPath == a).IsSelected = false;

        Assert.Equal(1, viewModel.IncludedCount);
    }

    [Fact]
    public void DeleteSelected_RemovesTheSelectedRowsOnly()
    {
        var viewModel = new FileListViewModel();

        var a = Path.GetFullPath("/photo/a.txt");
        var b = Path.GetFullPath("/photo/b.txt");
        var c = Path.GetFullPath("/photo/c.txt");

        viewModel.AddFiles([a]);
        viewModel.AddFiles([b]);
        viewModel.AddFiles([c]);

        viewModel.SelectedItems.Add(viewModel.Files.First(x => x.OriginalPath == b));

        viewModel.DeleteSelected();

        Assert.Equal(new[] { a, c }, viewModel.Files.Select(x => x.OriginalPath));
    }

    [Fact]
    public void DeleteSelected_NotifiesTheListOnce()
    {
        var viewModel = new FileListViewModel();

        viewModel.AddFiles([Path.GetFullPath("/photo/a.txt")]);
        viewModel.AddFiles([Path.GetFullPath("/photo/b.txt")]);

        viewModel.SelectedItems.Add(viewModel.Files[0]);
        viewModel.SelectedItems.Add(viewModel.Files[1]);

        var notifications = 0;

        viewModel.FilesChanged += (_, _) => notifications++;

        viewModel.DeleteSelected();

        Assert.Equal(1, notifications);
        Assert.Empty(viewModel.Files);
    }

    [Fact]
    public void TheSortingWorksAfterTheDeletion()
    {
        var viewModel = new FileListViewModel();

        var a = Path.GetFullPath("/photo/a.txt");
        var b = Path.GetFullPath("/photo/b.txt");
        var c = Path.GetFullPath("/photo/c.txt");

        viewModel.AddFiles([b]);
        viewModel.AddFiles([c]);
        viewModel.AddFiles([a]);

        viewModel.SelectedItems.Add(viewModel.Files.First(x => x.OriginalPath == c));

        viewModel.DeleteSelected();

        viewModel.SortByCommand.Execute(SortColumns.Name);

        Assert.Equal(new[] { a, b }, viewModel.Files.Select(x => x.OriginalPath));
    }

    [Fact]
    public void UpdateExecution_ContinuesWithTheCurrentPaths()
    {
        var viewModel = new FileListViewModel();

        var oldPath = Path.GetFullPath("/photo/test.txt");
        var newPath = Path.GetFullPath("/photo/renamed.txt");

        viewModel.AddFiles([oldPath]);

        viewModel.UpdateExecution(new ExecutionResult(
            new[]
            {
                new FileExecutionResult(oldPath, newPath, ExecutionStatus.Renamed),
            }));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(newPath, row.OriginalPath);
        Assert.Equal(newPath, row.NewPath);
        Assert.Equal(RowStatus.Success, row.RowStatus);
        Assert.Equal(new[] { newPath }, viewModel.GetIncludedPaths());
    }

    [Fact]
    public void UpdateExecution_KeepsTheInterruptedFileVisibleAtItsCurrentLocation()
    {
        var viewModel = new FileListViewModel();

        var originalPath = Path.GetFullPath("/photo/a.txt");
        var tempPath = Path.GetFullPath("/photo/a.tmp");

        viewModel.AddFiles([originalPath]);

        viewModel.UpdateExecution(new ExecutionResult(
            new[]
            {
                new FileExecutionResult(
                    originalPath,
                    tempPath,
                    ExecutionStatus.Failed,
                    "The rename was interrupted before completion."),
            }));

        var row = Assert.Single(viewModel.Files);

        Assert.Equal(tempPath, row.OriginalPath);
        Assert.Equal(tempPath, row.NewPath);
        Assert.Equal(RowStatus.Failed, row.RowStatus);
        Assert.Equal(new[] { tempPath }, viewModel.GetIncludedPaths());
    }

    [Fact]
    public void SkipConflicts_MarksTheConflictedRowsAsSkipped()
    {
        var viewModel = new FileListViewModel();

        var a = Path.GetFullPath("/photo/a.txt");
        var b = Path.GetFullPath("/photo/b.txt");

        viewModel.AddFiles([a]);
        viewModel.AddFiles([b]);

        viewModel.SkipConflicts(new HashSet<string>(PathComparison.Comparer) { a });

        var row = viewModel.Files.Single(x => x.OriginalPath == a);

        Assert.Equal(RowStatus.Skipped, row.RowStatus);
        Assert.Equal(a, row.NewPath);
        Assert.Equal("The file was not renamed because of the conflict.", row.ErrorMessage);

        var other = viewModel.Files.Single(x => x.OriginalPath == b);

        Assert.Equal(RowStatus.Pending, other.RowStatus);
        Assert.Null(other.ErrorMessage);
    }

    [Fact]
    public void SkipConflicts_MatchesThePathTheWayTheDiskDoes()
    {
        var viewModel = new FileListViewModel();

        var lower = Path.GetFullPath("/photo/case.txt");
        var upper = Path.GetFullPath("/photo/CASE.txt");

        viewModel.AddFiles([lower]);

        viewModel.SkipConflicts(new HashSet<string>(PathComparison.Comparer) { upper });

        var row = Assert.Single(viewModel.Files);

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal(RowStatus.Skipped, row.RowStatus);
        }
        else
        {
            Assert.Equal(RowStatus.Pending, row.RowStatus);
        }
    }

    private static PreviewResult CreatePreview(params PreviewItem[] items)
        => new PreviewResult(items);
}
