using System.Collections.Generic;
using Renamer.App.ViewModels;
using Renamer.Application.Enums;

namespace Renamer.Tests.Renamer.App.Tests;

/// <summary>
/// The "Error" column of the table shows the description of the row: the error of the rule
/// and the conflict of the name of the file.
/// </summary>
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
}
