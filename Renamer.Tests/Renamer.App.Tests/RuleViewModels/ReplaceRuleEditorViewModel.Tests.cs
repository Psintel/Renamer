using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Domain.Rules.ReplaceRule;
using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests.RuleViewModels;

public class ReplaceRuleEditorViewModel_Tests
{
    private static ReplaceRuleEditorViewModel CreateEditor()
        => new(new ReplaceRuleOptions());

    [Fact]
    public void NewRule_HasErrors_BecauseTheSearchedTextIsMissing()
    {
        var viewModel = CreateEditor();

        Assert.True(viewModel.HasErrors);

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Find)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));
    }

    [Fact]
    public void TheEmptyTextToReplaceWith_IsAllowed()
    {
        var viewModel = CreateEditor();

        viewModel.Find = "a";
        viewModel.Replace = "";

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void TheSettings_AreChangedByTheEditor()
    {
        var options = new ReplaceRuleOptions();

        var viewModel = new ReplaceRuleEditorViewModel(options)
        {
            Find = "a",
            Replace = "b",
            Occurrence = ReplaceOccurrence.Last,
            MatchCase = false,
            WholeWord = true,
            SkipExtension = true
        };

        Assert.Equal("a", options.Find);
        Assert.Equal("b", options.Replace);
        Assert.Equal(ReplaceOccurrence.Last, options.Occurrence);
        Assert.False(options.MatchCase);
        Assert.True(options.WholeWord);
        Assert.True(options.SkipExtension);
    }

    [Fact]
    public void TheReason_ExplainsWhyApplyIsBlocked()
    {
        var viewModel = CreateEditor();

        Assert.True(viewModel.HasErrors);

        Assert.StartsWith("Apply is blocked", viewModel.ApplyBlockReason);
        Assert.Contains("Text to search for", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_IsEmpty_WhenTheRuleIsReady()
    {
        var viewModel = CreateEditor();

        viewModel.Find = "a";

        Assert.False(viewModel.HasErrors);
        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheOccurrence_IsShownByItsOwnButton()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "a",
            Occurrence = ReplaceOccurrence.All
        };

        var viewModel = new ReplaceRuleEditorViewModel(options);

        Assert.True(viewModel.ReplaceAll);
        Assert.False(viewModel.ReplaceFirst);
        Assert.False(viewModel.ReplaceLast);

        viewModel.ReplaceLast = true;

        Assert.Equal(ReplaceOccurrence.Last, options.Occurrence);
        Assert.True(viewModel.ReplaceLast);
    }

    [Fact]
    public void TheDescription_FollowsTheSettings()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "a",
            Replace = "b",
            Occurrence = ReplaceOccurrence.All
        };

        var viewModel = new ReplaceRuleEditorViewModel(options);

        Assert.Equal("Replace all \"a\" with \"b\"", viewModel.Description);

        options.Occurrence = ReplaceOccurrence.First;

        Assert.Equal("Replace the first \"a\" with \"b\"", viewModel.Description);
    }
}
