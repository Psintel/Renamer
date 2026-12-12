using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.ExcludeRule;
using Renamer.Domain.Rules.ExcludeRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class ExcludeRule_Tests
{
    private RuleResult ApplyRule(string fileName, ExcludeRuleOptions options)
    {
        var rule = new ExcludeRule(options);
        var file = new RenamingFile("/dummy/path", fileName);
        return rule.Apply(file);
    }

    [Fact]
    public void ExcludeAll_RemovesEveryMatch()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "o",
            Occurrence = ExcludeOccurrence.All
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Dcument.dcx", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void ExcludeFirst_RemovesOnlyTheFirstMatch()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "o",
            Occurrence = ExcludeOccurrence.First
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Dcument.docx", result.File.Name);
    }

    [Fact]
    public void ExcludeLast_RemovesOnlyTheLastMatch()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "o",
            Occurrence = ExcludeOccurrence.Last
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Document.dcx", result.File.Name);
    }

    [Fact]
    public void TheCaseMattersWhenItIsMatched()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "DOC",
            Occurrence = ExcludeOccurrence.All,
            MatchCase = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheCaseIsIgnoredWhenItIsNotMatched()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "doc",
            Occurrence = ExcludeOccurrence.All,
            MatchCase = false
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("ument.x", result.File.Name);
    }

    [Fact]
    public void WholeWord_ExcludesOnlyWholeWords()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "cat",
            Occurrence = ExcludeOccurrence.All,
            WholeWord = true
        };

        var result = ApplyRule("cat-dog.txt", options);

        Assert.Equal("-dog.txt", result.File.Name);
    }

    [Fact]
    public void WholeWord_DoesNotExcludeAWordInsideAnotherWord()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "cat",
            Occurrence = ExcludeOccurrence.All,
            WholeWord = true
        };

        var result = ApplyRule("cat_category.txt", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("cat_category.txt", result.File.Name);
    }

    [Fact]
    public void SkipExtension_LeavesTheExtensionAlone()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "o",
            Occurrence = ExcludeOccurrence.All,
            SkipExtension = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Dcument.docx", result.File.Name);
    }

    [Fact]
    public void ThePatternThatIsNotFound_SkipsTheFile()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "xyz",
            Occurrence = ExcludeOccurrence.All
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheEmptyPattern_Fails()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "",
            Occurrence = ExcludeOccurrence.All
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidSearch, result.Error!.Code);
    }

    [Fact]
    public void ExcludingTheWholeName_LeavesTheExtensionAndFailsWhenItIsEmpty()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "README",
            Occurrence = ExcludeOccurrence.All
        };

        var result = ApplyRule("README", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.EmptyResult, result.Error!.Code);
    }

    [Fact]
    public void Copy_ReturnsAnEqualOptionsObject()
    {
        var options = new ExcludeRuleOptions
        {
            Pattern = "test",
            Occurrence = ExcludeOccurrence.Last,
            MatchCase = false,
            WholeWord = true,
            SkipExtension = true
        };

        var copy = (ExcludeRuleOptions)options.Copy();

        Assert.NotSame(options, copy);
        Assert.Equal("test", copy.Pattern);
        Assert.Equal(ExcludeOccurrence.Last, copy.Occurrence);
        Assert.False(copy.MatchCase);
        Assert.True(copy.WholeWord);
        Assert.True(copy.SkipExtension);
    }
}
