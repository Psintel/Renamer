using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.DateRule;
using Renamer.Domain.Rules.DateRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class DateRule_Tests
{
    private RuleResult ApplyRule(string fileName, DateRuleOptions options)
    {
        var rule = new DateRule(options);
        var file = new RenamingFile("/dummy/path", fileName);
        return rule.Apply(file);
    }

    [Fact]
    public void ReformatsAnIsoDateToEuropean()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY"
        };

        var result = ApplyRule("Photo 2023-12-25.jpg", options);

        Assert.Equal("Photo 25.12.2023.jpg", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void ReformatsACompactDate()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYYMMDD",
            ReplacePattern = "DD-MM-YYYY"
        };

        var result = ApplyRule("IMG_20231225_001.jpg", options);

        Assert.Equal("IMG_25-12-2023_001.jpg", result.File.Name);
    }

    [Fact]
    public void HandlesTwoDigitYear()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YY-MM-DD",
            ReplacePattern = "YYYYMMDD"
        };

        var result = ApplyRule("photo 23-05-10.jpg", options);

        Assert.Equal("photo 20230510.jpg", result.File.Name);
    }

    [Fact]
    public void FirstOccurrence_ReplacesOnlyTheFirstDate()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY",
            Occurrence = DateOccurrence.First
        };

        var result = ApplyRule("2023-01-15 to 2023-02-20.jpg", options);

        Assert.Equal("15.01.2023 to 2023-02-20.jpg", result.File.Name);
    }

    [Fact]
    public void LastOccurrence_ReplacesOnlyTheLastDate()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY",
            Occurrence = DateOccurrence.Last
        };

        var result = ApplyRule("2023-01-15 to 2023-02-20.jpg", options);

        Assert.Equal("2023-01-15 to 20.02.2023.jpg", result.File.Name);
    }

    [Fact]
    public void AllOccurrences_ReplacesEveryDate()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY",
            Occurrence = DateOccurrence.All
        };

        var result = ApplyRule("2023-01-15 to 2023-02-20.jpg", options);

        Assert.Equal("15.01.2023 to 20.02.2023.jpg", result.File.Name);
    }

    [Fact]
    public void WholeWord_OnlyReplacesDatesSurroundedByBoundaries()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYYMMDD",
            ReplacePattern = "DD-MM-YYYY",
            WholeWord = true
        };

        var result = ApplyRule("IMG_20231225_001.jpg", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
    }

    [Fact]
    public void SkipExtension_LeavesTheExtensionAlone()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY",
            SkipExtension = true
        };

        var result = ApplyRule("2023-12-25.jpg", options);

        Assert.Equal("25.12.2023.jpg", result.File.Name);
    }

    [Fact]
    public void EmptyReplacePattern_RemovesTheDate()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = ""
        };

        var result = ApplyRule("Photo 2023-12-25.jpg", options);

        Assert.Equal("Photo .jpg", result.File.Name);
    }

    [Fact]
    public void NoMatch_SkipsTheFile()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY"
        };

        var result = ApplyRule("photo album.jpg", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("photo album.jpg", result.File.Name);
    }

    [Fact]
    public void InvalidDate_SkipsTheMatch()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY"
        };

        var result = ApplyRule("2023-13-45.jpg", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
    }

    [Fact]
    public void EmptyFindPattern_Fails()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "",
            ReplacePattern = "DD.MM.YYYY"
        };

        var result = ApplyRule("photo 2023-12-25.jpg", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidSearch, result.Error!.Code);
    }

    [Fact]
    public void FindPatternWithoutDay_Fails()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM",
            ReplacePattern = "MM.YYYY"
        };

        var result = ApplyRule("2023-12.jpg", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidSearch, result.Error!.Code);
    }

    [Fact]
    public void Copy_ReturnsAnEqualOptionsObject()
    {
        var options = new DateRuleOptions
        {
            FindPattern = "YYYY-MM-DD",
            ReplacePattern = "DD.MM.YYYY",
            Occurrence = DateOccurrence.All,
            WholeWord = true,
            SkipExtension = true
        };

        var copy = (DateRuleOptions)options.Copy();

        Assert.NotSame(options, copy);
        Assert.Equal("YYYY-MM-DD", copy.FindPattern);
        Assert.Equal("DD.MM.YYYY", copy.ReplacePattern);
        Assert.Equal(DateOccurrence.All, copy.Occurrence);
        Assert.True(copy.WholeWord);
        Assert.True(copy.SkipExtension);
    }
}
