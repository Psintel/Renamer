using System.Collections.Generic;
using Renamer.Domain.Rules.ReplaceRule;
using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.App.Services.RuleDescriptions;

public static class ReplaceRuleDescription
{
    public static string Format(ReplaceRuleOptions options)
    {
        var occurrence = options.Occurrence switch
        {
            ReplaceOccurrence.All => "all",

            ReplaceOccurrence.First => "the first",

            ReplaceOccurrence.Last => "the last",

            _ => "unknown"
        };

        var description =
            $"Replace {occurrence} {FormatText(options.Find)} with {FormatText(options.Replace)}";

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
