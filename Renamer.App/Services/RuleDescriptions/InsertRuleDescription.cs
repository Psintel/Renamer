using System.Collections.Generic;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.InsertRule.Modes;

namespace Renamer.App.Services.RuleDescriptions;

public static class InsertRuleDescription
{
    public static string Format(InsertRuleOptions options)
    {
        var where = options.Mode switch
        {
            InsertMode.Position => options.Direction == PositionDirection.FromEnd
                ? $"at position {options.Position} from the end"
                : $"at position {options.Position}",

            InsertMode.After => $"after {FormatSeparator(options.Separator)}",

            InsertMode.Before => $"before {FormatSeparator(options.Separator)}",

            _ => "unknown"
        };

        var what = options.UseRandomText
            ? FormatRandom(options)
            : FormatText(options.Text);

        var description = $"Insert {what} {where}";

        var modifiers = new List<string>();

        if (options.SkipExtension)
            modifiers.Add("Skip extension");

        if (modifiers.Count > 0)
            description += " · " + string.Join(" · ", modifiers);

        return description;
    }

    private static string FormatRandom(InsertRuleOptions options)
    {
        var sources = new List<string>();

        if (options.RandomLetters)
            sources.Add("letters");

        if (options.RandomDigits)
            sources.Add("digits");

        if (!string.IsNullOrEmpty(options.RandomCustom))
            sources.Add($"\"{options.RandomCustom}\"");

        var sourceText = sources.Count > 0
            ? string.Join(", ", sources)
            : "no characters";

        return $"a random text of {options.RandomLength} characters ({sourceText})";
    }

    private static string FormatText(string? text)
        => string.IsNullOrEmpty(text)
            ? "\"\""
            : $"\"{text}\"";

    private static string FormatSeparator(string? separator)
        => string.IsNullOrEmpty(separator)
            ? "separator ?"
            : $"\"{separator}\"";
}
