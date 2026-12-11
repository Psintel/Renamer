using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests.RuleViewModels;

public class RemoveRuleEditorViewModel_Tests
{
    [Fact]
    public void NewRule_HasErrors_BecausePositionAndCountAreMissing()
    {
        var viewModel = new RemoveRuleEditorViewModel();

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
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Count,
            Position = 1,
            Count = 2
        };

        Assert.False(viewModel.HasErrors);
    }

    [Fact]
    public void SeparatorMode_RequiresSeparatorAndNotPosition()
    {
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Separator,
            ModeTo = RemoveModeTo.ToTheEnd
        };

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
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Separator,
            Position = 1
        };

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
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Count,
            Position = 1,
            Count = 2
        };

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
    public void CreateRuleDto_ConvertsPositionToZeroBased()
    {
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Count,
            Position = 5,
            Count = 2
        };

        var options = Assert.IsType<RemoveRuleOptions>(viewModel.CreateRuleDto().Options);

        Assert.Equal(4, options.Position);
        Assert.Equal(2, options.Count);
    }

    [Fact]
    public void CreateRuleDto_KeepsPositionEmpty_WhenItIsNotUsed()
    {
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Separator,
            ModeTo = RemoveModeTo.ToTheEnd,
            Separator = "["
        };

        var options = Assert.IsType<RemoveRuleOptions>(viewModel.CreateRuleDto().Options);

        Assert.Null(options.Position);
        Assert.Null(options.Count);
    }

    [Fact]
    public void TheReason_ExplainsWhyApplyIsBlocked()
    {
        var viewModel = new RemoveRuleEditorViewModel();

        Assert.True(viewModel.HasErrors);

        Assert.StartsWith("Apply is blocked", viewModel.ApplyBlockReason);
        Assert.Contains("Start position", viewModel.ApplyBlockReason);
        Assert.Contains("Count", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_IsEmpty_WhenTheRuleIsReady()
    {
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Count,
            Position = 1,
            Count = 2
        };

        Assert.False(viewModel.HasErrors);
        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_ChangesWithTheInput()
    {
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Position,
            ModeTo = RemoveModeTo.Count,
            Position = 1,
            Count = 2
        };

        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);

        viewModel.Position = null;

        Assert.Contains("Start position", viewModel.ApplyBlockReason);

        viewModel.Position = 1;

        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheReason_NamesTheFieldOfTheMode()
    {
        var viewModel = new RemoveRuleEditorViewModel
        {
            ModeFrom = RemoveModeFrom.Separator,
            ModeTo = RemoveModeTo.Separator,
            Separator = "["
        };

        Assert.True(viewModel.HasErrors);
        Assert.Contains("End separator", viewModel.ApplyBlockReason);
        Assert.DoesNotContain("Start position", viewModel.ApplyBlockReason);
    }
}
