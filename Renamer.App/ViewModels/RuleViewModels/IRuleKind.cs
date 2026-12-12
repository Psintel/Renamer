using Renamer.Domain.Rules;

namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// The kind of a rule: it knows the settings of the rule, the editor of the rule and
/// the description of the rule. The list of the rules and the window of the rules work
/// with this contract, so a new kind of the rule does not change them.
/// </summary>
public interface IRuleKind
{
    /// <summary>
    /// The stable name of the kind: "remove", "insert", "replace".
    /// </summary>
    string Key { get; }

    /// <summary>
    /// The name of the kind for the user: "Remove", "Insert", "Replace".
    /// </summary>
    string Title { get; }

    /// <summary>
    /// One line about the kind for the user: what the rule of this kind does.
    /// </summary>
    string Summary { get; }

    /// <summary>
    /// The settings of a new rule of this kind.
    /// </summary>
    IRuleOptions CreateOptions();

    /// <summary>
    /// The editor of the rule with these settings.
    /// </summary>
    IRuleEditorViewModel CreateEditor(IRuleOptions options);

    /// <summary>
    /// The description of the rule for the list of the rules.
    /// </summary>
    string Describe(IRuleOptions options);
}
