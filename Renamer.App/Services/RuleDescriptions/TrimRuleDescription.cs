using System.Collections.Generic;
using System.Linq;
using Renamer.Domain.Rules.TrimRule;

namespace Renamer.App.Services.RuleDescriptions;

public static class TrimRuleDescription
{
    public static string Format(TrimRuleOptions options)
    {
        var actions = new List<string>();

        if (options.TrimSpaces)
            actions.Add("trim spaces");

        if (options.RemoveEmojis)
            actions.Add("remove emojis");

        if (options.ReplaceDiacritics)
            actions.Add("replace diacritics");

        if (actions.Count == 0)
            return "Do nothing";

        var description = string.Join(", ", actions);

        if (options.SkipExtension)
            description += " · Skip extension";

        return description;
    }
}
