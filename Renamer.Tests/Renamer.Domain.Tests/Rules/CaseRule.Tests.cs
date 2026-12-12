using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.CaseRule;
using Renamer.Domain.Rules.CaseRule.Modes;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class CaseRule_Tests
{
    private RuleResult ApplyRule(string fileName, CaseRuleOptions options)
    {
        var rule = new CaseRule(options);
        var file = new RenamingFile("/dummy/path", fileName);
        return rule.Apply(file);
    }

    [Fact]
    public void TitleCase_CapitalizesEveryWordOfTheWholeName()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.TitleCase };

        var result = ApplyRule("photo album 2024.txt", options);

        Assert.Equal("Photo Album 2024.Txt", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void TitleCase_KeepsTheExtensionWhenItIsSkipped()
    {
        var options = new CaseRuleOptions
        {
            Mode = CaseMode.TitleCase,
            SkipExtension = true
        };

        var result = ApplyRule("photo album 2024.txt", options);

        Assert.Equal("Photo Album 2024.txt", result.File.Name);
    }

    [Fact]
    public void TitleCase_TreatsNonLettersAsWordBoundaries()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.TitleCase };

        var result = ApplyRule("my-album_v2.PNG", options);

        Assert.Equal("My-Album_V2.PNG", result.File.Name);
    }

    [Fact]
    public void LowerCase_LowercasesTheWholeName()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.LowerCase };

        var result = ApplyRule("Photo.JPG", options);

        Assert.Equal("photo.jpg", result.File.Name);
    }

    [Fact]
    public void LowerCase_KeepsTheExtensionWhenItIsSkipped()
    {
        var options = new CaseRuleOptions
        {
            Mode = CaseMode.LowerCase,
            SkipExtension = true
        };

        var result = ApplyRule("Photo.JPG", options);

        Assert.Equal("photo.JPG", result.File.Name);
    }

    [Fact]
    public void UpperCase_UppercasesTheWholeName()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.UpperCase };

        var result = ApplyRule("photo album.jpg", options);

        Assert.Equal("PHOTO ALBUM.JPG", result.File.Name);
    }

    [Fact]
    public void InvertCase_SwapsTheCaseOfEveryLetter()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.InvertCase };

        var result = ApplyRule("Photo-2024.JPG", options);

        Assert.Equal("pHOTO-2024.jpg", result.File.Name);
    }

    [Fact]
    public void FirstCapital_CapitalizesOnlyTheFirstLetter()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.FirstCapital };

        var result = ApplyRule("photo ALBUM.jpg", options);

        Assert.Equal("Photo ALBUM.jpg", result.File.Name);
    }

    [Fact]
    public void ExtensionUpper_UppercasesOnlyTheExtension()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.ExtensionUpper };

        var result = ApplyRule("photo album.jpg", options);

        Assert.Equal("photo album.JPG", result.File.Name);
    }

    [Fact]
    public void ExtensionLower_LowercasesOnlyTheExtension()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.ExtensionLower };

        var result = ApplyRule("PHOTO ALBUM.JPG", options);

        Assert.Equal("PHOTO ALBUM.jpg", result.File.Name);
    }

    [Fact]
    public void ExtensionUpper_LeavesANameWithoutAnExtensionAlone()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.ExtensionUpper };

        var result = ApplyRule("README", options);

        Assert.Equal("README", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void SkipExtension_KeepsTheLastExtensionOfADoubleExtension()
    {
        var options = new CaseRuleOptions
        {
            Mode = CaseMode.TitleCase,
            SkipExtension = true
        };

        var result = ApplyRule("my photo.tar.gz", options);

        Assert.Equal("My Photo.Tar.gz", result.File.Name);
    }

    [Fact]
    public void AnEmptyNameFails()
    {
        var options = new CaseRuleOptions { Mode = CaseMode.LowerCase };

        var result = ApplyRule(string.Empty, options);

        Assert.Equal(RenameStatus.Failed, result.Status);
        Assert.Equal(RuleErrorCode.EmptyResult, result.Error!.Code);
    }

    [Fact]
    public void Copy_ReturnsAnEqualOptionsObject()
    {
        var options = new CaseRuleOptions
        {
            Mode = CaseMode.InvertCase,
            SkipExtension = true
        };

        var copy = (CaseRuleOptions)options.Copy();

        Assert.NotSame(options, copy);
        Assert.Equal(CaseMode.InvertCase, copy.Mode);
        Assert.True(copy.SkipExtension);
    }
}
