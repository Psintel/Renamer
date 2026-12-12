using System.Linq;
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

    private static RuleDto CreateInsertRule()
    {
        return new RuleDto
        {
            Options = new InsertRuleOptions
            {
                Position = 1,
                Text = "-"
            },
            IsEnabled = true
        };
    }

    [Fact]
    public void TheRulesOfTheRename_AreTheRulesOfTheWindow()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        Assert.Single(viewModel.Rules);
        Assert.Equal("Remove", viewModel.Rules[0].Title);
    }

    [Fact]
    public void TheListOfTheAvailableRules_OffersEveryKind()
    {
        var viewModel = new RuleWindowViewModel([]);

        Assert.Equal(
            new[] { "Remove", "Insert", "Replace", "Case", "Exclude", "Trim", "Date" },
            viewModel.AvailableKinds.Select(x => x.Title).ToArray());
    }

    [Fact]
    public void WithoutTheIndex_NoRuleIsBeingChanged()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()]);

        Assert.Null(viewModel.SelectedRule);
        Assert.Null(viewModel.Editor);
        Assert.False(viewModel.HasEditor);
        Assert.Equal(string.Empty, viewModel.CurrentRuleTitle);
        Assert.Equal(string.Empty, viewModel.CurrentRuleDescription);
    }

    [Fact]
    public void TheRuleOfTheIndex_IsTheRuleThatIsBeingChanged()
    {
        var viewModel = new RuleWindowViewModel(
            [CreateRemoveRule(), CreateInsertRule()],
            1);

        Assert.NotNull(viewModel.SelectedRule);
        Assert.Equal("Insert", viewModel.SelectedRule!.Title);
        Assert.IsType<InsertRuleEditorViewModel>(viewModel.Editor);
        Assert.True(viewModel.HasEditor);
        Assert.Equal("Insert", viewModel.CurrentRuleTitle);
    }

    [Fact]
    public void TheCatalogue_AlwaysHasAChosenKind()
    {
        var viewModel = new RuleWindowViewModel([]);

        Assert.NotNull(viewModel.SelectedKind);
        Assert.Equal("Remove", viewModel.SelectedKind!.Title);
    }

    [Fact]
    public void TheCatalogue_ShowsTheKindOfTheRuleThatIsBeingChanged()
    {
        var viewModel = new RuleWindowViewModel(
            [CreateRemoveRule(), CreateInsertRule()],
            1);

        Assert.NotNull(viewModel.SelectedKind);
        Assert.Equal("Insert", viewModel.SelectedKind!.Title);
    }

    [Fact]
    public void PickingAnotherKind_AddsANewRuleOfThatKind()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

        viewModel.SelectedKind = RuleKinds.FindByTitle("Replace");

        Assert.Equal(2, viewModel.Rules.Count);
        Assert.Equal("Replace", viewModel.SelectedRule!.Title);
        Assert.IsType<ReplaceRuleEditorViewModel>(viewModel.Editor);

        Assert.Equal("Remove", viewModel.Rules[0].Title);
    }

    [Fact]
    public void TheKindWithoutAName_DoesNotBreakTheCatalogue()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.SelectedKind = null;

        Assert.NotNull(viewModel.SelectedKind);
        Assert.Equal("Remove", viewModel.SelectedKind!.Title);
    }

    [Fact]
    public void PickingAKind_AddsARuleOfThatKind()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.SelectedKind = RuleKinds.FindByTitle("Insert");

        Assert.Single(viewModel.Rules);
        Assert.Equal("Insert", viewModel.Rules[0].Title);
        Assert.Same(viewModel.Rules[0], viewModel.SelectedRule);
    }

    [Fact]
    public void TheSameKind_CanBeAddedMoreThanOnce()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Remove"));
        viewModel.AddRule(RuleKinds.FindByTitle("Remove"));

        Assert.Equal(2, viewModel.Rules.Count);
    }

    [Fact]
    public void TheApplyButton_IsBlocked_WhileARuleIsNotReady()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Insert"));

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
    public void TheApplyButton_IsBlocked_Again_WhenTheSettingsBecomeWrong()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

        Assert.True(viewModel.CanApply);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Position = null;

        Assert.False(viewModel.CanApply);
        Assert.True(viewModel.HasApplyBlockReason);
        Assert.Contains("Apply is blocked", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheApplyButton_IsBlocked_WhenThereAreNoRules()
    {
        var viewModel = new RuleWindowViewModel([]);

        Assert.False(viewModel.CanApply);
        Assert.True(viewModel.HasApplyBlockReason);
        Assert.Equal("Pick a kind on the left to add a rule", viewModel.ApplyBlockReason);
    }

    [Fact]
    public void TheSelectorOfTheRules_IsAvailableOnlyWhenThereAreRules()
    {
        var viewModel = new RuleWindowViewModel([]);

        Assert.False(viewModel.HasRules);

        viewModel.AddRule(RuleKinds.FindByTitle("Remove"));

        Assert.True(viewModel.HasRules);
    }

    [Fact]
    public void TheSettingsOfTheRule_AreTheSettingsOfTheList()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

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

        var viewModel = new RuleWindowViewModel([rule], 0);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Position = 4;

        Assert.Equal(0, ((RemoveRuleOptions)rule.Options).Position);
    }

    [Fact]
    public void TheDescriptionOfTheRule_FollowsTheSettings()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

        Assert.Equal("From position 1, remove 1 chars", viewModel.Rules[0].Description);
        Assert.Equal("From position 1, remove 1 chars", viewModel.CurrentRuleDescription);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Count = 5;

        Assert.Equal("From position 1, remove 5 chars", viewModel.Rules[0].Description);
        Assert.Equal("From position 1, remove 5 chars", viewModel.CurrentRuleDescription);
    }

    [Fact]
    public void TheDescriptionOfTheRuleThatIsNotChanged_StaysTheSame()
    {
        var viewModel = new RuleWindowViewModel(
            [CreateRemoveRule(), CreateInsertRule()],
            0);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Count = 5;

        Assert.Equal("From position 1, remove 5 chars", viewModel.CurrentRuleDescription);
    }

    [Fact]
    public void TheEditorOfTheRule_IsThePanelOfItsKind()
    {
        var viewModel = new RuleWindowViewModel([CreateInsertRule()], 0);

        Assert.IsType<InsertRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheNewRuleOfTheInsertKind_IsAnInsertRule()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Insert"));

        var options = Assert.IsType<InsertRuleOptions>(viewModel.Rules[0].Options);

        Assert.Equal("insert", options.Key);
    }

    [Fact]
    public void TheSummary_TellsHowManyRulesTheRenameHas()
    {
        var viewModel = new RuleWindowViewModel([]);

        Assert.Equal("0 rules in the rename", viewModel.RulesSummary);

        viewModel.AddRule(RuleKinds.FindByTitle("Remove"));

        Assert.Equal("1 rule in the rename", viewModel.RulesSummary);

        viewModel.AddRule(RuleKinds.FindByTitle("Remove"));

        Assert.Equal("2 rules in the rename", viewModel.RulesSummary);
    }

    [Fact]
    public void EveryKindOfTheRule_CanBeAdded()
    {
        var viewModel = new RuleWindowViewModel([]);

        foreach (var kind in RuleKinds.All)
            viewModel.AddRule(kind);

        Assert.Equal(7, viewModel.Rules.Count);
        Assert.Equal(
            new[] { "Remove", "Insert", "Replace", "Case", "Exclude", "Trim", "Date" },
            viewModel.Rules.Select(x => x.Title).ToArray());
    }

    [Fact]
    public void TheEditorOfTheReplaceKind_IsThePanelOfTheReplace()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Replace"));

        Assert.IsType<ReplaceRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheEditorOfTheCaseKind_IsThePanelOfTheCase()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Case"));

        Assert.IsType<CaseRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheEditorOfTheExcludeKind_IsThePanelOfTheExclude()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Exclude"));

        Assert.IsType<ExcludeRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheEditorOfTheTrimKind_IsThePanelOfTheTrim()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Trim"));

        Assert.IsType<TrimRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheEditorOfTheDateKind_IsThePanelOfTheDate()
    {
        var viewModel = new RuleWindowViewModel([]);

        viewModel.AddRule(RuleKinds.FindByTitle("Date"));

        Assert.IsType<DateRuleEditorViewModel>(viewModel.Editor);
    }

    [Fact]
    public void TheRuleThatIsBeingChanged_CanBeChosen()
    {
        var viewModel = new RuleWindowViewModel(
            [CreateRemoveRule(), CreateInsertRule()]);

        viewModel.SelectedRule = viewModel.Rules[1];

        Assert.IsType<InsertRuleEditorViewModel>(viewModel.Editor);
        Assert.True(viewModel.HasEditor);
        Assert.Equal("Insert", viewModel.CurrentRuleTitle);
    }

    [Fact]
    public void TheRuleThatIsBeingChanged_CanBeUnchosen()
    {
        var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

        viewModel.SelectedRule = null;

        Assert.Null(viewModel.Editor);
        Assert.False(viewModel.HasEditor);
        Assert.Equal(string.Empty, viewModel.CurrentRuleTitle);
    }

    [Fact]
    public void TheRulesOfTheApplication_AreNotChangedByTheWindow()
    {
        var rule = CreateRemoveRule();

        var viewModel = new RuleWindowViewModel([rule], 0);

        var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

        editor.Position = 4;

        var rules = viewModel.GetRules();

        Assert.NotSame(rule.Options, rules[0].Options);
        Assert.Equal(0, ((RemoveRuleOptions)rule.Options).Position);
        Assert.Equal(3, ((RemoveRuleOptions)rules[0].Options).Position);
    }
}
