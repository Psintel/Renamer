using System.Collections.Generic;
using Renamer.Domain.Rules.CaseRule;
using Renamer.Domain.Rules.CaseRule.Modes;

namespace Renamer.App.Services.RuleDescriptions;

public static class CaseRuleDescription
{
    public static string Format(CaseRuleOptions options)
    {
        var action = options.Mode switch
        {
            CaseMode.TitleCase => "Capitalize every word",
            CaseMode.LowerCase => "Make everything lowercase",
            CaseMode.UpperCase => "Make everything uppercase",
            CaseMode.InvertCase => "Invert the case",
            CaseMode.FirstCapital => "Capitalize the first letter",
            CaseMode.ExtensionUpper => "Make the extension uppercase",
            CaseMode.ExtensionLower => "Make the extension lowercase",
            _ => "unknown"
        };

        var modifiers = new List<string>();

        if (options.SkipExtension
            && options.Mode is not (CaseMode.ExtensionUpper or CaseMode.ExtensionLower))
        {
            modifiers.Add("Skip extension");
        }

        if (modifiers.Count > 0)
            action += " · " + string.Join(" · ", modifiers);

        return action;
    }
}
