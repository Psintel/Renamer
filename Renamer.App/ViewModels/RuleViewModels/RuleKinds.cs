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
    ];

    /// <summary>
    /// Every kind of the rule that the application knows.
    /// </summary>
    public static IReadOnlyList<IRuleKind> All => _kinds;

    /// <summary>
    /// The names of the kinds for the user: the list of the rules offers them.
    /// </summary>
    public static IReadOnlyList<string> Titles => _kinds.Select(x => x.Title).ToList();

    /// <summary>
    /// The kind of the rule with this name.
    /// </summary>
    public static IRuleKind? Find(string key)
        => _kinds.FirstOrDefault(x => x.Key == key);

    /// <summary>
    /// The kind of the rule with this name for the user.
    /// </summary>
    public static IRuleKind? FindByTitle(string title)
        => _kinds.FirstOrDefault(x => x.Title == title);

    /// <summary>
    /// The description of the rule for the list of the rules.
    /// </summary>
    public static string Describe(IRuleOptions options)
        => Find(options.Key)?.Describe(options) ?? string.Empty;
}
