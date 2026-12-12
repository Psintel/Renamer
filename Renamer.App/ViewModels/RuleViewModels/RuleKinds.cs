using System.Collections.Generic;
using System.Linq;
using Renamer.App.ViewModels.RuleViewModels.Kinds;
using Renamer.Domain.Rules;

namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// The list of the kinds of the rules. It is the one place that knows every kind of the
/// rule: a new kind of the rule is added here and nowhere else.
/// </summary>
public static class RuleKinds
{
    private static readonly IRuleKind[] _kinds =
    [
        new RemoveRuleKind(),
        new InsertRuleKind(),
        new ReplaceRuleKind(),
        new CaseRuleKind(),
        new ExcludeRuleKind(),
        new TrimRuleKind(),
        new DateRuleKind(),
    ];

    public static IReadOnlyList<IRuleKind> All => _kinds;

    public static IReadOnlyList<string> Titles => _kinds.Select(x => x.Title).ToList();

    public static IRuleKind? Find(string key)
        => _kinds.FirstOrDefault(x => x.Key == key);

    public static IRuleKind? FindByTitle(string title)
        => _kinds.FirstOrDefault(x => x.Title == title);

    public static string Describe(IRuleOptions options)
        => Find(options.Key)?.Describe(options) ?? string.Empty;
}
