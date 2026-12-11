using System.Collections.Generic;
using Renamer.App.Models;
using Renamer.App.ViewModels;
using Renamer.Application.Enums;

namespace Renamer.Tests.Renamer.App.Tests;

public class FileRowViewModel_Tests
{
    [Fact]
    public void ErrorDescription_WithoutErrorAndConflict_IsEmpty()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        Assert.Null(row.ErrorDescription);
    }

    [Fact]
    public void ErrorDescription_WithRuleError_ShowsTheMessage()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.ErrorMessage = "Removing the range would leave an empty name";

        Assert.Equal("Removing the range would leave an empty name", row.ErrorDescription);
    }

    [Fact]
    public void ErrorDescription_WithFailedRule_ShowsTheRuleAndTheMessage()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.FailedRule = "Remove";
        row.ErrorMessage = "End index is outside the valid range";

        Assert.Equal("Remove: End index is outside the valid range", row.ErrorDescription);
    }

    [Fact]
    public void ErrorDescription_WithInternalConflict_ShowsTheConflict()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.Conflict = ConflictKind.Internal;

        Assert.Equal("Another file targets the same name", row.ErrorDescription);
    }

    [Fact]
    public void ErrorDescription_WithExternalConflict_ShowsTheConflict()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.Conflict = ConflictKind.External;

        Assert.Equal("File already exists", row.ErrorDescription);
    }

    [Fact]
    public void ErrorDescription_WithRuleErrorAndConflict_ShowsBoth()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.FailedRule = "Remove";
        row.ErrorMessage = "End index is outside the valid range";
        row.Conflict = ConflictKind.External;

        Assert.Equal(
            "Remove: End index is outside the valid range; File already exists",
            row.ErrorDescription);
    }

    [Fact]
    public void Conflict_KeepsTheValue()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.Conflict = ConflictKind.Internal;

        Assert.Equal(ConflictKind.Internal, row.Conflict);
    }

    [Fact]
    public void Conflict_NotifiesAboutTheDescription()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        var changed = new List<string?>();

        row.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        row.Conflict = ConflictKind.Internal;

        Assert.Contains(nameof(FileRowViewModel.ErrorDescription), changed);
    }

    [Fact]
    public void TheStatus_FlagsTheRowForTheHighlight()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        Assert.False(row.IsConflicted);
        Assert.False(row.IsFailed);

        var changed = new List<string?>();

        row.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        row.RowStatus = RowStatus.Conflict;

        Assert.True(row.IsConflicted);
        Assert.False(row.IsFailed);
        Assert.Contains(nameof(FileRowViewModel.IsConflicted), changed);

        row.RowStatus = RowStatus.Failed;

        Assert.False(row.IsConflicted);
        Assert.True(row.IsFailed);
        Assert.Contains(nameof(FileRowViewModel.IsFailed), changed);
    }

    [Fact]
    public void TheRow_SplitsThePathIntoTheNameAndTheFolder()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        Assert.Equal("test.txt", row.OriginalName);
        Assert.Equal("test.txt", row.NewName);
        Assert.Equal("/photo", row.Directory);
    }

    [Fact]
    public void TheRow_FollowsTheNewNameOfTheFile()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        row.NewPath = "/photo/renamed.txt";

        Assert.Equal("renamed.txt", row.NewName);
    }

    [Fact]
    public void TheRow_NotifiesAboutTheNameAndTheFolder()
    {
        var row = new FileRowViewModel("/photo/test.txt");

        var changed = new List<string?>();

        row.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        row.NewPath = "/photo/renamed.txt";

        Assert.Contains(nameof(FileRowViewModel.NewName), changed);

        row.OriginalPath = "/other/test.txt";

        Assert.Contains(nameof(FileRowViewModel.OriginalName), changed);
        Assert.Contains(nameof(FileRowViewModel.Directory), changed);
    }
}
