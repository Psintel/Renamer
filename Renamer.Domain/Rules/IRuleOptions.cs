namespace Renamer.Domain.Rules;

/// <summary>
/// The settings of a rule. Every kind of the rule has its own class: the settings of
/// the rule are read by the rule itself and by the editor of the rule, so the two
/// always speak the same language.
/// </summary>
public interface IRuleOptions
{
    /// <summary>
    /// The stable name of the kind of the rule: "remove", "insert", "replace".
    /// It is the key of the rule in the lists and in the settings of the application.
    /// </summary>
    string Key { get; }

    /// <summary>
    /// The name of the kind of the rule for the user: "Remove", "Insert", "Replace".
    /// </summary>
    string Title { get; }

    /// <summary>
    /// Creates the rule that works with these settings. The settings know their rule:
    /// a new kind of the rule does not change the places that create the rules.
    /// </summary>
    IRenameRule CreateRule();

    /// <summary>
    /// Creates the copy of the settings: the list of the rules and the editor of a rule
    /// work with their own copy of the settings.
    /// </summary>
    IRuleOptions Copy();
}
