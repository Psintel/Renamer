using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.ReplaceRule;
using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class ReplaceRule_Tests
{
    private RuleResult ApplyRule(string fileName, ReplaceRuleOptions options)
    {
        var rule = new ReplaceRule(options);
        var file = new RenamingFile("/dummy/path", fileName);
        return rule.Apply(file);
    }

    [Fact]
    public void ReplaceAllTheTexts()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "o",
            Replace = "0",
            Occurrence = ReplaceOccurrence.All
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("D0cument.d0cx", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void ReplaceTheFirstText()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "o",
            Replace = "0",
            Occurrence = ReplaceOccurrence.First
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("D0cument.docx", result.File.Name);
    }

    [Fact]
    public void ReplaceTheLastText()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "o",
            Replace = "0",
            Occurrence = ReplaceOccurrence.Last
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Document.d0cx", result.File.Name);
    }

    [Fact]
    public void TheCaseMattersWhenItIsMatched()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "DOC",
            Replace = "X",
            MatchCase = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheCaseIsIgnoredWhenItIsNotMatched()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "DOC",
            Replace = "X",
            MatchCase = false,
            SkipExtension = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Xument.docx", result.File.Name);
    }

    [Fact]
    public void TheCaseOfTheLettersIsTheSameOnEverySystem()
    {
        // The comparison of the letters does not depend on the language of the system:
        // the rule works the same everywhere.
        var options = new ReplaceRuleOptions
        {
            Find = "STRASSE",
            Replace = "X",
            MatchCase = false
        };

        var result = ApplyRule("Straße.txt", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
    }

    [Fact]
    public void OnlyTheWholeWordsAreReplaced()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "cat",
            Replace = "dog",
            WholeWord = true
        };

        var result = ApplyRule("catalog cat.txt", options);

        Assert.Equal("catalog dog.txt", result.File.Name);
    }

    [Fact]
    public void ThePartsOfTheWordsAreReplacedWithoutTheWholeWord()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "cat",
            Replace = "dog",
            WholeWord = false
        };

        var result = ApplyRule("catalog cat.txt", options);

        Assert.Equal("dogalog dog.txt", result.File.Name);
    }

    [Fact]
    public void TheEmptyTextRemovesTheFoundText()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "-",
            Replace = ""
        };

        var result = ApplyRule("Docu-ment.docx", options);

        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheTextThatIsNotFound_SkipsTheFile()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "zzz",
            Replace = "X"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheEmptySearch_Fails()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "",
            Replace = "X"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.InvalidSearch, result.Error!.Code);
    }

    [Fact]
    public void TheExtensionIsNotSearchedWhenItIsSkipped()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "docx",
            Replace = "txt",
            SkipExtension = true
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal(RenameStatus.Skipped, result.Status);
        Assert.Equal("Document.docx", result.File.Name);
    }

    [Fact]
    public void TheExtensionIsSearchedWhenItIsNotSkipped()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "docx",
            Replace = "txt"
        };

        var result = ApplyRule("Document.docx", options);

        Assert.Equal("Document.txt", result.File.Name);
    }
}
