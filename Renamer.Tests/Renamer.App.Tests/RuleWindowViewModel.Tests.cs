using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;
using Renamer.Domain.Rules.ReplaceRule;

namespace Renamer.Tests.Renamer.App.Tests;

public class RuleWindowViewModel_Tests
{
    private static RuleDto CreateRemoveRule()
    {
        return new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 0,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            },
            IsEnabled = true
        };
    }

    [Fact]
    public void TheRulesOfTheList_AreTheRulesOfTheWindow()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        Assert.Single(viewModel.Rules);
        Assert.Equal("Remove", viewModel.Rules[0].Title);
    }

    [Fact]
    public void TheSelectedRule_IsTheFirstOne()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        Assert.NotNull(viewModel.SelectedRule);
        Assert.NotNull(viewModel.Editor);
        Assert.True(viewModel.HasEditor);
    }

    [Fact]
    public void AddingARule_AddsTheKindOfTheRule()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule("Insert");

        Assert.Single(viewModel.Rules);
        Assert.Equal("Insert", viewModel.Rules[0].Title);
        Assert.Equal(viewModel.Rules[0], viewModel.SelectedRule);
    }

    [Fact]
    public void EveryKindOfTheRule_CanBeAdded()
    {
        var viewModel = new RuleWindowViewModel([]);

        foreach (var kind in RuleKinds.All)
            viewModel.AddRule(kind.Title);

        Assert.Equal(3, viewModel.Rules.Count);
        Assert.Equal(
            new[] { "Remove", "Insert", "Replace" },
            viewModel.Rules.Select(x => x.Title).ToArray());
    }

    [Fact]
    public void DeletingTheRule_RemovesItFromTheList()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        viewModel.DeleteRuleCommand.Execute(null);

        Assert.Empty(viewModel.Rules);
        Assert.Null(viewModel.SelectedRule);
    }

    [Fact]
    public void TheRules_CanBeMoved()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule("Remove");
        viewModel.AddRule("Insert");

        viewModel.SelectedRule = viewModel.Rules[0];

        Assert.True(viewModel.MoveDownCommand.CanExecute(null));

        viewModel.MoveDownCommand.Execute(null);

        Assert.Equal("Insert", viewModel.Rules[0].Title);
        Assert.Equal("Remove", viewModel.Rules[1].Title);

        viewModel.MoveUpCommand.Execute(null);

        Assert.Equal("Remove", viewModel.Rules[0].Title);
    }

    [Fact]
    public void TheApplyButton_IsBlocked_WhileARuleIsNotReady()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule("Insert");

        Assert.False(viewModel.CanApply);
        Assert.True(viewModel.HasApplyBlockReason);
        Assert.Contains("Apply is blocked", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheApplyButton_IsEnabled_WhenEveryRuleIsReady()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        Assert.True(viewModel.CanApply);
        Assert.False(viewModel.HasApplyBlockReason);
        Assert.Equal(string.Empty, viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheSettingsOfTheRule_AreTheSettingsOfTheList()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Position = 4;

        var rules = viewModel.GetRules();

        Assert.Single(rules);

        var options = Assert.IsType<RemoveRuleOptions>(rules[0].Options);

        Assert.Equal(3, options.Position);
    }

    [Fact]
    public void TheList_WorksWithItsOwnCopyOfTheSettings()
    {
        var rule = CreateRemoveRule();

        var viewModel = new RuleWindowViewModel([rule]);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Position = 4;

        // The rules of the application are not changed by the window.
        Assert.Equal(0, ((RemoveRuleOptions)rule.Options).Position);
    }

    [Fact]
    public void TheDescriptionOfTheRule_FollowsTheSettings()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        Assert.Equal("From position 1, remove 1 chars", viewModel.Rules[0].Description);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Count = 5;

        Assert.Equal("From position 1, remove 5 chars", viewModel.Rules[0].Description);
    }

    [Fact]
    public void TheEditorOfTheSelectedRule_IsThePanelOfTheKind()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule("Replace");

        Assert.IsType<ReplaceRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheNewRuleOfTheInsertKind_IsAnInsertRule()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule("Insert");

        var options = Assert.IsType<InsertRuleOptions>(viewModel.Rules[0].Options);

        Assert.Equal("insert", options.Key);
    }
}
