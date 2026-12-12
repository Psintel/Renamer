using System.Collections.Generic;
using Renamer.Domain.Rules.DateRule;
using Renamer.Domain.Rules.DateRule.Modes;

namespace Renamer.App.Services.RuleDescriptions;

public static class DateRuleDescription
{
    public static string Format(DateRuleOptions options)
    {
        var find = string.IsNullOrEmpty(options.FindPattern)
            ? "?"
            : options.FindPattern;

        var replace = string.IsNullOrEmpty(options.ReplacePattern)
            ? "(remove)"
            : options.ReplacePattern;

        var description = $"Date: {find} → {replace}";

        var modifiers = new List<string>();

        if (options.Occurrence == DateOccurrence.All)
            modifiers.Add("All");
        else if (options.Occurrence == DateOccurrence.Last)
            modifiers.Add("Last");

        if (options.WholeWord)
            modifiers.Add("Whole word");

        if (options.SkipExtension)
            modifiers.Add("Skip extension");

        if (modifiers.Count > 0)
            description += " · " + string.Join(" · ", modifiers);

        return description;
    }
}
