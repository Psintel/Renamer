using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests.RuleViewModels;

public class RemoveRuleEditorViewModel_Tests
{
    private static RemoveRuleEditorViewModel CreateEditor()
        => new(new RemoveRuleOptions());

    [Fact]
    public void NewRule_HasErrors_BecausePositionAndCountAreMissing()
    {
        var viewModel = CreateEditor();

        Assert.True(viewModel.HasErrors);

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Position)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Count)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));
    }

    [Fact]
    public void PositionMode_RequiresPositionOnly()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Position;
        viewModel.ModeTo = RemoveModeTo.Count;
        viewModel.Position = 1;
        viewModel.Count = 2;

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void SeparatorMode_RequiresSeparatorAndNotPosition()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Separator;
        viewModel.ModeTo = RemoveModeTo.ToTheEnd;

        Assert.True(viewModel.HasErrors);

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.Separator)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));

        Assert.Empty(viewModel.GetErrors(nameof(viewModel.Position)));

        viewModel.Separator = "[";

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void SeparatorEndMode_RequiresSeparatorTo()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Position;
        viewModel.ModeTo = RemoveModeTo.Separator;
        viewModel.Position = 1;

        Assert.True(viewModel.HasErrors);

        Assert.Contains(
            viewModel.GetErrors(nameof(viewModel.SeparatorTo)),
            error => error.ErrorMessage != null && error.ErrorMessage.Contains("required"));

        viewModel.SeparatorTo = "]";

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void ChangingTheMode_ValidatesTheInputsAgain()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Position;
        viewModel.ModeTo = RemoveModeTo.Count;
        viewModel.Position = 1;
        viewModel.Count = 2;

        Assert.False(viewModel.HasErrors);

        viewModel.ModeFrom = RemoveModeFrom.Separator;

        Assert.True(viewModel.HasErrors);

        viewModel.Separator = "[";

        Assert.False(viewModel.HasErrors);

        viewModel.ModeTo = RemoveModeTo.ToTheEnd;

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void LoadFromOptions_ShowsOneBasedPosition()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 4,
            ModeTo = RemoveModeTo.Count,
            Count = 2
        };

        var viewModel = new RemoveRuleEditorViewModel(options);

        Assert.Equal(5, viewModel.Position);
        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void TheSettings_AreChangedByTheEditor()
    {
        var options = new RemoveRuleOptions();

        var viewModel = new RemoveRuleEditorViewModel(options)
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Count,
            Position = 5,
            Count = 2
        };

        // The position is counted from zero by the rule.
        Assert.Equal(4, options.Position);
        Assert.Equal(2, options.Count);
    }

    [Fact]
    public void ThePositionThatIsNotUsed_StaysEmpty()
    {
        var options = new RemoveRuleOptions();

        var viewModel = new RemoveRuleEditorViewModel(options)
        {
            ModeFrom = RemoveModeFrom.Separator,
            ModeTo = RemoveModeTo.ToTheEnd,
            Separator = "["
        };

        Assert.Null(options.Position);
        Assert.Null(options.Count);
    }

    [Fact]
    public void TheReason_ExplainsWhyApplyIsBlocked()
    {
        var viewModel = CreateEditor();

        Assert.True(viewModel.HasErrors);

        Assert.StartsWith("Apply is blocked", viewModel.ApplyBlockReason);
        Assert.Contains("Start position", viewModel.ApplyBlockReason);
        Assert.Contains("Count", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_IsEmpty_WhenTheRuleIsReady()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Position;
        viewModel.ModeTo = RemoveModeTo.Count;
        viewModel.Position = 1;
        viewModel.Count = 2;

        Assert.False(viewModel.HasErrors);
        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_ChangesWithTheInput()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Position;
        viewModel.ModeTo = RemoveModeTo.Count;
        viewModel.Position = 1;
        viewModel.Count = 2;

        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);

        viewModel.Position = null;

        Assert.Contains("Start position", viewModel.ApplyBlockReason);

        viewModel.Position = 1;

        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_NamesTheFieldOfTheMode()
    {
        var viewModel = CreateEditor();

        viewModel.ModeFrom = RemoveModeFrom.Separator;
        viewModel.ModeTo = RemoveModeTo.Separator;
        viewModel.Separator = "[";

        Assert.True(viewModel.HasErrors);
        Assert.Contains("End separator", viewModel.ApplyBlockReason);
        Assert.DoesNotContain("Start position", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheDescription_FollowsTheSettings()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 2,
            ModeTo = RemoveModeTo.Count,
            Count = 4
        };

        var viewModel = new RemoveRuleEditorViewModel(options);

        Assert.Equal("From position 3, remove 4 chars", viewModel.Description);

        options.Count = 6;

        Assert.Equal("From position 3, remove 6 chars", viewModel.Description);
    }
}
