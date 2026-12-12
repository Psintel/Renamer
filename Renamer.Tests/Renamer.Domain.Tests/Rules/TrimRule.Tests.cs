using Renamer.Domain.Enums;
using Renamer.Domain.Models;
using Renamer.Domain.Rules.TrimRule;

namespace Renamer.Tests.Renamer.Domain.Tests.Rules;

public class TrimRule_Tests
{
    private RuleResult ApplyRule(string fileName, TrimRuleOptions options)
    {
        var rule = new TrimRule(options);
        var file = new RenamingFile("/dummy/path", fileName);
        return rule.Apply(file);
    }

    [Fact]
    public void TrimSpaces_CollapsesMultipleSpacesAndTrims()
    {
        var options = new TrimRuleOptions { TrimSpaces = true };

        var result = ApplyRule("  photo   album  .jpg", options);

        Assert.Equal("photo album .jpg", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void RemoveEmojis_StripsEmojiCharacters()
    {
        var options = new TrimRuleOptions { RemoveEmojis = true };

        var result = ApplyRule("photo \U0001F4F7 2024.jpg", options);

        Assert.Equal("photo  2024.jpg", result.File.Name);
    }

    [Fact]
    public void ReplaceDiacritics_ConvertsAccentedToAscii()
    {
        var options = new TrimRuleOptions { ReplaceDiacritics = true };

        var result = ApplyRule("café résumé ñoño.jpg", options);

        Assert.Equal("cafe resume nono.jpg", result.File.Name);
    }

    [Fact]
    public void AllThreeOperations_AreAppliedTogether()
    {
        var options = new TrimRuleOptions
        {
            TrimSpaces = true,
            RemoveEmojis = true,
            ReplaceDiacritics = true
        };

        var result = ApplyRule("  café \U0001F600 résumé  .jpg", options);

        Assert.Equal("cafe resume .jpg", result.File.Name);
    }

    [Fact]
    public void SkipExtension_LeavesTheExtensionAlone()
    {
        var options = new TrimRuleOptions
        {
            TrimSpaces = true,
            SkipExtension = true
        };

        var result = ApplyRule("  photo   .JPG", options);

        Assert.Equal("photo.JPG", result.File.Name);
    }

    [Fact]
    public void NoOptionsSelected_ReturnsTheNameUnchanged()
    {
        var options = new TrimRuleOptions();

        var result = ApplyRule("photo album.jpg", options);

        Assert.Equal("photo album.jpg", result.File.Name);
        Assert.Equal(RenameStatus.Success, result.Status);
    }

    [Fact]
    public void Copy_ReturnsAnEqualOptionsObject()
    {
        var options = new TrimRuleOptions
        {
            TrimSpaces = true,
            RemoveEmojis = true,
            ReplaceDiacritics = true,
            SkipExtension = true
        };

        var copy = (TrimRuleOptions)options.Copy();

        Assert.NotSame(options, copy);
        Assert.True(copy.TrimSpaces);
        Assert.True(copy.RemoveEmojis);
        Assert.True(copy.ReplaceDiacritics);
        Assert.True(copy.SkipExtension);
    }
}
