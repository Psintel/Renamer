using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.InsertRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests.RuleViewModels;

public class InsertRuleEditorViewModel_Tests
{
    private static InsertRuleEditorViewModel CreateEditor()
        => new(new InsertRuleOptions());

    [Fact]
    public void NewRule_HasErrors_BecauseThePositionAndTheTextAreMissing()
    {
        var viewModel = CreateEditor();

        Assert.True(viewModel.HasErrors);

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Position)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Text)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));
    }

    [Fact]
    public void ThePositionMode_RequiresThePositionAndNotTheSeparator()
    {
        var viewModel = CreateEditor();

        viewModel.Text = "-";
        viewModel.Position = 1;

        Assert.False(viewModel.HasErrors);
        Assert.Empty(viewModel.GetErrors(nameof(viewModel.Separator)));
    }

    [Fact]
    public void TheSeparatorMode_RequiresTheSeparatorAndNotThePosition()
    {
        var viewModel = CreateEditor();

        viewModel.Text = "-";
        viewModel.Mode = InsertMode.After;

        Assert.True(viewModel.HasErrors);

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Separator)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));

        Assert.Empty(viewModel.GetErrors(nameof(viewModel.Position)));

        viewModel.Separator = "_";

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void ChangingTheMode_ValidatesTheInputsAgain()
    {
        var viewModel = CreateEditor();

        viewModel.Text = "-";
        viewModel.Position = 1;

        Assert.False(viewModel.HasErrors);

        viewModel.Mode = InsertMode.Before;

        Assert.True(viewModel.HasErrors);

        viewModel.Separator = "_";

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void TheSettings_AreChangedByTheEditor()
    {
        var options = new InsertRuleOptions();

        var viewModel = new InsertRuleEditorViewModel(options)
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromEnd,
            Position = 2,
            Text = "-",
            SkipExtension = true
        };

        Assert.Equal(InsertMode.Position, options.Mode);
        Assert.Equal(PositionDirection.FromEnd, options.Direction);
        Assert.Equal(2, options.Position);
        Assert.Equal("-", options.Text);
        Assert.True(options.SkipExtension);
    }

    [Fact]
    public void TheReason_ExplainsWhyApplyIsBlocked()
    {
        var viewModel = CreateEditor();

        Assert.True(viewModel.HasErrors);

        Assert.StartsWith("Apply is blocked", viewModel.ApplyBlockReason);
        Assert.Contains("Position", viewModel.ApplyBlockReason);
        Assert.Contains("Text to insert", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_IsEmpty_WhenTheRuleIsReady()
    {
        var viewModel = CreateEditor();

        viewModel.Text = "-";
        viewModel.Position = 1;

        Assert.False(viewModel.HasErrors);
        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheDescription_FollowsTheSettings()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromStart,
            Position = 3,
            Text = "-"
        };

        var viewModel = new InsertRuleEditorViewModel(options);

        Assert.Equal("Insert \"-\" at position 3", viewModel.Description);

        options.Mode = InsertMode.After;
        options.Separator = "_";

        Assert.Equal("Insert \"-\" after \"_\"", viewModel.Description);
    }
}
