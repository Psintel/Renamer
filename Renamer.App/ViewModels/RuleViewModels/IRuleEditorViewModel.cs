using System.ComponentModel;
using Renamer.Domain.Rules;

namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// The editor of one rule: it changes the settings of the rule and tells why the rule
/// is not ready yet. Every kind of the rule has its own editor, the window of the rules
/// knows only this contract.
/// </summary>
public interface IRuleEditorViewModel : INotifyDataErrorInfo, INotifyPropertyChanged
{
    /// <summary>
    /// The settings of the rule that the editor changes.
    /// </summary>
    IRuleOptions Options { get; }

    /// <summary>
    /// The description of the rule for the list of the rules.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// The reason why the rule is not ready. It is empty when the rule is ready.
    /// </summary>
    string ApplyBlockReason { get; }
}
