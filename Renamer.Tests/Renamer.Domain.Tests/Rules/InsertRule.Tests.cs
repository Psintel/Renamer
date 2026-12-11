using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.InsertRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class InsertRule_Tests
{
    private RuleResult ApplyRule(string fileName, InsertRuleOptions options)
    {
        var rule = new InsertRule(options);
        var file = new RenamingFile("/dummy/path", fileName);
        return rule.Apply(file);
    }

    [Fact]
    public void InsertAtThePositionFromTheStart()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromStart,
            Position = 3,
            Text = "-"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Do-cument.docx", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void TheFirstPositionFromTheStart_IsBeforeTheFirstCharacter()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromStart,
            Position = 1,
            Text = "-"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("-Document.docx", result.File.Name);
    }

    [Fact]
    public void TheFirstPositionFromTheEnd_IsAfterTheLastCharacter()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromEnd,
            Position = 1,
            Text = "-",
            SkipExtension = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Document-.docx", result.File.Name);
    }

    [Fact]
    public void ThePositionFromTheEnd_CountsFromTheLastCharacter()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromEnd,
            Position = 3,
            Text = "-",
            SkipExtension = true
        };

        var result = ApplyRule("Document.docx", options);

        // The position is counted from the end: the third position from the end is
        // before the third character from the end.
        Assert.Equal("Docume-nt.docx", result.File.Name);
    }

    [Fact]
    public void InsertAfterTheSeparator()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.After,
            Separator = "-",
            Text = "X"
        };

        var result = ApplyRule("Docu-ment.docx", options);

        Assert.Equal("Docu-Xment.docx", result.File.Name);
    }

    [Fact]
    public void InsertBeforeTheSeparator()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Before,
            Separator = "-",
            Text = "X"
        };

        var result = ApplyRule("Docu-ment.docx", options);

        Assert.Equal("DocuX-ment.docx", result.File.Name);
    }

    [Fact]
    public void TheSeparatorIsAStringAndNotACharacter()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.After,
            Separator = "--",
            Text = "X"
        };

        var result = ApplyRule("Docu--ment.docx", options);

        Assert.Equal("Docu--Xment.docx", result.File.Name);
    }

    [Fact]
    public void TheSeparatorThatIsNotFound_SkipsTheFile()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.After,
            Separator = "[",
            Text = "X"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheEmptySeparator_Fails()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.After,
            Separator = "",
            Text = "X"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidSeparator, result.Error!.Code);
    }

    [Fact]
    public void ThePositionThatIsOutsideTheName_Fails()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromStart,
            Position = 500,
            Text = "X"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidRange, result.Error!.Code);
    }

    [Fact]
    public void ThePositionThatIsNegative_Fails()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = -1,
            Text = "X"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidRange, result.Error!.Code);
    }

    [Fact]
    public void TheEmptyText_SkipsTheFile()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 1,
            Text = ""
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheExtensionIsNotAPartOfTheName()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromEnd,
            Position = 1,
            Text = "-",
            SkipExtension = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Document-.docx", result.File.Name);
    }

    [Fact]
    public void TheExtensionIsAPartOfTheNameWhenItIsNotSkipped()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromEnd,
            Position = 1,
            Text = "-"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Document.docx-", result.File.Name);
    }
}
