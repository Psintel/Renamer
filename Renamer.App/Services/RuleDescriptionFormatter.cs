using System.Collections.Generic;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.App.Services;

public static class RuleDescriptionFormatter
{
    public static string Format(IRuleOptions options)
    {
        return options switch
        {
            RemoveRuleOptions remove => FormatRemove(remove),
            _ => string.Empty
        };
    }

    private static string FormatRemove(RemoveRuleOptions options)
    {
        var from = options.ModeFrom switch
        {
            RemoveModeFrom.Position =>
                FormatPosition(options.Position),

            RemoveModeFrom.Separator =>
                FormatSeparator(options.Separator),

            _ => "unknown"
        };

        var description = options.ModeTo switch
        {
            RemoveModeTo.Count =>
                $"From {from}, remove {FormatCount(options.Count)} chars",

            RemoveModeTo.Separator =>
                $"From {from} to {FormatSeparator(options.SeparatorTo)}",

            RemoveModeTo.ToTheEnd =>
                $"From {from} to the end",

            _ => "unknown"
        };

        var modifiers = new List<string>();

        if (options.ReverseCounter)
            modifiers.Add("Reverse");

        if (options.SkipExtension)
            modifiers.Add("Skip extension");

        if (options.DontRemoveSeparators)
            modifiers.Add("Keep separators");

        if (modifiers.Count > 0)
            description += " · " + string.Join(" · ", modifiers);

        return description;
    }

    private static string FormatPosition(int? position)
        => position is null
            ? "position ?"
            : $"position {position.Value + 1}";

    private static string FormatCount(int? count)
        => count is null
            ? "?"
            : count.Value.ToString();

    private static string FormatSeparator(string? separator)
        => string.IsNullOrEmpty(separator)
            ? "separator ?"
            : $"\"{separator}\"";
}
