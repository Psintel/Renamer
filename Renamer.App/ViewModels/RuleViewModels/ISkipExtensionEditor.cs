namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// The contract of the editors whose rule can leave the extension alone. The panel of
/// the option is the same for every kind of the rule, so it is written once.
/// </summary>
public interface ISkipExtensionEditor
{
    bool SkipExtension { get; set; }
}
