using Renamer.App.Services;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests;

/// <summary>
/// The description of a rule in the table of the rules: it follows the mode of the rule,
/// like the editor of the rule does.
/// </summary>
public class RuleDescriptionFormatter_Tests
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
            RuleDescriptionFormatter.Format(options));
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
            RuleDescriptionFormatter.Format(options));
    }

    [Fact]
    public void TheCountThatIsNotSet_IsShownAsAQuestionMark()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 0,
            ModeTo = RemoveModeTo.Count,
            Count = null
        };

        Assert.Equal(
            "From position 1, remove ? chars",
            RuleDescriptionFormatter.Format(options));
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
            RuleDescriptionFormatter.Format(options));
    }

    [Fact]
    public void TheSeparatorsThatAreNotSet_AreShownAsAQuestionMark()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Separator,
            Separator = null,
            ModeTo = RemoveModeTo.Separator,
            SeparatorTo = null
        };

        Assert.Equal(
            "From separator ? to separator ?",
            RuleDescriptionFormatter.Format(options));
    }

    [Fact]
    public void TheEndOfTheName_IsShown()
    {
        var options = new RemoveRuleOptions
        {
            ModeFrom = RemoveModeFrom.Position,
            Position = 1,
            ModeTo = RemoveModeTo.ToTheEnd
        };

        Assert.Equal(
            "From position 2 to the end",
            RuleDescriptionFormatter.Format(options));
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
            RuleDescriptionFormatter.Format(options));
    }
}
