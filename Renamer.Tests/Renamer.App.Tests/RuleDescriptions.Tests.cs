using Renamer.App.Services.RuleDescriptions;
using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.InsertRule.Modes;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;
using Renamer.Domain.Rules.ReplaceRule;
using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests;

public class RuleDescriptions_Tests
{
    [Fact]
    public void ThePosition_IsShownFromOne()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 2,
            ModeTo = RemoveModeTo.Count,
            Count = 4
        };

        Assert.Equal(
            "From position 3, remove 4 chars",
            RemoveRuleDescription.Format(options));
    }

    [Fact]
    public void ThePositionThatIsNotSet_IsShownAsAQuestionMark()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = null,
            ModeTo = RemoveModeTo.Count,
            Count = 2
        };

        Assert.Equal(
            "From position ?, remove 2 chars",
            RemoveRuleDescription.Format(options));
    }

    [Fact]
    public void TheSeparators_AreShown()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = "_",
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = "-"
        };

        Assert.Equal(
            "From \"_\" to \"-\"",
            RemoveRuleDescription.Format(options));
    }

    [Fact]
    public void TheModifiers_AreShown()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 0,
            ModeTo = RemoveModeTo.Count,
            Count = 2,
            ReverseCounter = true,
            SkipExtension = true,
            DontRemoveSeparators = true
        };

        Assert.Equal(
            "From position 1, remove 2 chars · Reverse · Skip extension · Keep separators",
            RemoveRuleDescription.Format(options));
    }

    [Fact]
    public void TheInsert_ShowsTheTextAndThePlace()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromStart,
            Position = 3,
            Text = "-"
        };

        Assert.Equal(
            "Insert \"-\" at position 3",
            InsertRuleDescription.Format(options));
    }

    [Fact]
    public void TheInsert_ShowsThePositionFromTheEnd()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Position,
            Direction = PositionDirection.FromEnd,
            Position = 2,
            Text = "-"
        };

        Assert.Equal(
            "Insert \"-\" at position 2 from the end",
            InsertRuleDescription.Format(options));
    }

    [Fact]
    public void TheInsert_ShowsTheSeparator()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.After,
            Separator = "_",
            Text = "-"
        };

        Assert.Equal(
            "Insert \"-\" after \"_\"",
            InsertRuleDescription.Format(options));
    }

    [Fact]
    public void TheReplace_ShowsTheTextAndTheOccurrence()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "a",
            Replace = "b",
            Occurrence = ReplaceOccurrence.First
        };

        Assert.Equal(
            "Replace the first \"a\" with \"b\"",
            ReplaceRuleDescription.Format(options));
    }

    [Fact]
    public void TheReplace_ShowsTheModifiers()
    {
        var options = new ReplaceRuleOptions
        {
            Find = "a",
            Replace = "b",
            Occurrence = ReplaceOccurrence.All,
            MatchCase = false,
            WholeWord = true,
            SkipExtension = true
        };

        Assert.Equal(
            "Replace all \"a\" with \"b\" · Ignore case · Whole word · Skip extension",
            ReplaceRuleDescription.Format(options));
    }

    [Fact]
    public void TheDescriptionOfTheRule_IsFoundByTheKindOfTheRule()
    {
        var options = new InsertRuleOptions
        {
            Mode = InsertMode.Before,
            Separator = "_",
            Text = "-"
        };

        Assert.Equal(
            "Insert \"-\" before \"_\"",
            RuleKinds.Describe(options));
    }

    [Fact]
    public void EveryKindOfTheRule_KnowsItsEditorAndItsSettings()
    {
        foreach (var kind in RuleKinds.All)
        {
            var options = kind.CreateOptions();

            Assert.Equal(kind.Key, options.Key);
            Assert.Equal(kind.Title, options.Title);

            var editor = kind.CreateEditor(options);

            Assert.NotNull(editor);
            Assert.Same(options, editor.Options);
        }
    }
}
