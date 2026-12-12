using System.Collections.Generic;
using Renamer.Domain.Rules.ExcludeRule;
using Renamer.Domain.Rules.ExcludeRule.Modes;

namespace Renamer.App.Services.RuleDescriptions;

public static class ExcludeRuleDescription
{
    public static string Format(ExcludeRuleOptions options)
    {
        var occurrence = options.Occurrence switch
        {
            ExcludeOccurrence.All => "all",

            ExcludeOccurrence.First => "the first",

            ExcludeOccurrence.Last => "the last",

            _ => "unknown"
        };

        var description = $"Exclude {occurrence} {FormatText(options.Pattern)}";

        var modifiers = new List<string>();

        if (!options.MatchCase)
            modifiers.Add("Ignore case");

        if (options.WholeWord)
            modifiers.Add("Whole word");

        if (options.SkipExtension)
            modifiers.Add("Skip extension");

        if (modifiers.Count > 0)
            description += " · " + string.Join(" · ", modifiers);

        return description;
    }

    private static string FormatText(string? text)
        => string.IsNullOrEmpty(text)
            ? "\"\""
            : $"\"{text}\"";
}
