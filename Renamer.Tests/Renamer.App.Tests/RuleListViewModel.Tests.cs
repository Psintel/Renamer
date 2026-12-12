using Renamer.App.ViewModels;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests;

/// <summary>
/// The tests of the table of the rules of the main window.
/// </summary>
public class RuleListViewModel_Tests
{
    private static RuleDto CreateRemoveRule(int position = 0)
    {
        return new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = position,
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
    public void TheNewList_HasNoRules()
    {
        var list = new RuleListViewModel();

        Assert.Empty(list.Rules);
        Assert.Null(list.SelectedRule);
    }

    [Fact]
    public void AddingARule_ShowsItInTheTable()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        Assert.Single(list.Rules);
        Assert.Equal("Remove", list.Rules[0].Name);
    }

    [Fact]
    public void AddingARule_TellsThatTheRulesHaveChanged()
    {
        var list = new RuleListViewModel();

        var changed = 0;

        list.RulesChanged += (_, _) => changed++;

        list.Add(CreateRemoveRule());

        Assert.Equal(1, changed);
    }

    [Fact]
    public void TheRow_ShowsTheNameAndTheDescriptionOfTheRule()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        var row = list.Rules[0];

        Assert.Equal("Remove", row.Name);
        Assert.Equal("From position 1, remove 1 chars", row.Description);
    }

    [Fact]
    public void TheRow_CanBeDisabled()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        var changed = 0;

        list.RulesChanged += (_, _) => changed++;

        list.Rules[0].IsEnabled = false;

        Assert.Equal(1, changed);
        Assert.False(list.GetRules()[0].IsEnabled);
    }

    [Fact]
    public void ChoosingARule_ShowsIt()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.Select(1);

        Assert.NotNull(list.SelectedRule);
        Assert.Equal("Insert", list.SelectedRule!.Name);
    }

    [Fact]
    public void ChoosingAPlaceThatIsNotThere_KeepsTheChoice()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        list.Select(0);

        list.Select(-1);

        Assert.NotNull(list.SelectedRule);
        Assert.Equal("Remove", list.SelectedRule!.Name);
    }

    [Fact]
    public void SettingTheRules_ReplacesTheRulesOfTheTable()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        list.SetRules([CreateInsertRule(), CreateRemoveRule()]);

        Assert.Equal(2, list.Rules.Count);
        Assert.Equal("Insert", list.Rules[0].Name);
        Assert.Equal("Remove", list.Rules[1].Name);
    }

    [Fact]
    public void SettingTheRules_KeepsTheChosenRuleAtItsPlace()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.Select(1);

        list.SetRules([CreateRemoveRule(), CreateInsertRule()]);

        Assert.NotNull(list.SelectedRule);
        Assert.Equal("Insert", list.SelectedRule!.Name);
        Assert.Equal(1, list.IndexOf(list.SelectedRule!));
    }

    [Fact]
    public void SettingTheRules_ClearsTheChoice_WhenTheChosenRuleIsGone()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.Select(1);

        list.SetRules([CreateRemoveRule()]);

        // The old row is never left chosen: it is not in the table anymore.
        Assert.Null(list.SelectedRule);
    }

    [Fact]
    public void SettingTheRules_ClearsTheChoice_WhenTheTableBecomesEmpty()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        list.Select(0);

        list.SetRules([]);

        Assert.Null(list.SelectedRule);
        Assert.Empty(list.Rules);
    }

    [Fact]
    public void SettingTheRules_TellsThatTheRulesHaveChanged()
    {
        var list = new RuleListViewModel();

        var changed = 0;

        list.RulesChanged += (_, _) => changed++;

        list.SetRules([CreateRemoveRule()]);

        Assert.Equal(1, changed);
    }

    [Fact]
    public void DeletingTheChosenRule_RemovesItFromTheTable()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.Select(0);

        list.DeleteSelected();

        Assert.Single(list.Rules);
        Assert.Equal("Insert", list.Rules[0].Name);
        Assert.Null(list.SelectedRule);
    }

    [Fact]
    public void DeletingWithoutAChoice_ChangesNothing()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        list.DeleteSelected();

        Assert.Single(list.Rules);
    }

    [Fact]
    public void MovingTheRuleUp_PutsItBeforeTheOtherOne()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.MoveUp(list.Rules[1]);

        Assert.Equal("Insert", list.Rules[0].Name);
        Assert.Equal("Remove", list.Rules[1].Name);
    }

    [Fact]
    public void MovingTheFirstRuleUp_ChangesNothing()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.MoveUp(list.Rules[0]);

        Assert.Equal("Remove", list.Rules[0].Name);
    }

    [Fact]
    public void MovingTheRuleDown_PutsItAfterTheOtherOne()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.MoveDown(list.Rules[0]);

        Assert.Equal("Insert", list.Rules[0].Name);
        Assert.Equal("Remove", list.Rules[1].Name);
    }

    [Fact]
    public void MovingTheLastRuleDown_ChangesNothing()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.MoveDown(list.Rules[1]);

        Assert.Equal("Remove", list.Rules[0].Name);
    }

    [Fact]
    public void MovingTheRule_KeepsTheChoice()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());
        list.Add(CreateInsertRule());

        list.Select(0);

        list.MoveDown(list.Rules[0]);

        Assert.NotNull(list.SelectedRule);
        Assert.Equal("Remove", list.SelectedRule!.Name);
        Assert.Equal(1, list.IndexOf(list.SelectedRule!));
    }

    [Fact]
    public void TheRulesForThePipeline_AreTheRulesOfTheTable()
    {
        var list = new RuleListViewModel();

        list.Add(CreateRemoveRule());

        var rules = list.GetRules();

        Assert.Single(rules);

        var options = Assert.IsType<RemoveRuleOptions>(rules[0].Options);

        Assert.Equal(0, options.Position);
    }

    [Fact]
    public void TheRulesForThePipeline_AreCopies()
    {
        var list = new RuleListViewModel();

        var rule = CreateRemoveRule();

        list.Add(rule);

        var rules = list.GetRules();

        Assert.NotSame(rule.Options, rules[0].Options);
    }
}
