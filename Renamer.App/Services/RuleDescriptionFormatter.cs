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
                $"position {options.Position + 1}",

            RemoveModeFrom.Separator =>
                $"\"{options.Separator}\"",

            _ => "unknown"
        };

        var to = options.ModeTo switch
        {
            RemoveModeTo.Count =>
                $"count {options.Count}",

            RemoveModeTo.Separator =>
                $"\"{options.SeparatorTo}\"",

            RemoveModeTo.ToTheEnd =>
                "end",

            _ => "unknown"
        };

        var description = options.ModeTo == RemoveModeTo.Count
            ? $"From {from}, remove {options.Count} chars"
            : $"From {from} to {to}";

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
}