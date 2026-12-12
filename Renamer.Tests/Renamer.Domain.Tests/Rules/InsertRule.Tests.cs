using System.Linq;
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

    [Fact]
    public void RandomText_InsertsAStringOfTheGivenLength()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 1,
            UseRandomText = true,
            RandomLength = 6,
            RandomLetters = true,
            RandomDigits = false,
            RandomCustom = null
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Success, result.Status);

        var inserted = result.File.Name[..6];

        Assert.Equal(6, inserted.Length);
        Assert.All(inserted, c => Assert.True(c is >= 'a' and <= 'z'));
        Assert.EndsWith("Document.docx", result.File.Name);
    }

    [Fact]
    public void RandomText_UsesOnlyTheDigitsWhenOnlyDigitsAreSelected()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 1,
            UseRandomText = true,
            RandomLength = 4,
            RandomLetters = false,
            RandomDigits = true,
            RandomCustom = null
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Success, result.Status);

        var inserted = result.File.Name[..4];

        Assert.Equal(4, inserted.Length);
        Assert.All(inserted, c => Assert.True(c is >= '0' and <= '9'));
    }

    [Fact]
    public void RandomText_UsesTheCustomCharacters()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 1,
            UseRandomText = true,
            RandomLength = 3,
            RandomLetters = false,
            RandomDigits = false,
            RandomCustom = "XYZ"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Success, result.Status);

        var inserted = result.File.Name[..3];

        Assert.Equal(3, inserted.Length);
        Assert.All(inserted, c => Assert.Contains(c, "XYZ"));
    }

    [Fact]
    public void RandomText_FailsWhenNoCharacterSourceIsSelected()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 1,
            UseRandomText = true,
            RandomLength = 5,
            RandomLetters = false,
            RandomDigits = false,
            RandomCustom = null
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidSearch, result.Error!.Code);
    }

    [Fact]
    public void RandomText_FailsWhenTheLengthIsLessThanOne()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 1,
            UseRandomText = true,
            RandomLength = 0,
            RandomLetters = true,
            RandomDigits = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidRange, result.Error!.Code);
    }

    [Fact]
    public void RandomText_IsInsertedAfterTheSeparator()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.After,
            Separator = "-",
            UseRandomText = true,
            RandomLength = 3,
            RandomLetters = false,
            RandomDigits = true,
            RandomCustom = null
        };

        var result = ApplyRule("Docu-ment.docx", options);

        Assert.Equal(RenameStatus.Success, result.Status);

        var inserted = result.File.Name.Substring("Docu-".Length, 3);
        Assert.Equal(3, inserted.Length);
        Assert.All(inserted, c => Assert.True(c is >= '0' and <= '9'));
    }

    [Fact]
    public void Copy_PreservesTheRandomSettings()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Position = 2,
            Text = "abc",
            UseRandomText = true,
            RandomLength = 10,
            RandomLetters = false,
            RandomDigits = true,
            RandomCustom = "#!",
            SkipExtension = true
        };

        var copy = (InsertRuleOptions)options.Copy();

        Assert.NotSame(options, copy);
        Assert.True(copy.UseRandomText);
        Assert.Equal(10, copy.RandomLength);
        Assert.False(copy.RandomLetters);
        Assert.True(copy.RandomDigits);
        Assert.Equal("#!", copy.RandomCustom);
        Assert.True(copy.SkipExtension);
    }
}
