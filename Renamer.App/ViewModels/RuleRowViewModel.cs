using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Application.DTOs;

namespace Renamer.App.ViewModels;

public class RuleRowViewModel : ViewModelBase
{
    public RuleDto Rule { get; }

    private bool _isEnabled;
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetField(ref _isEnabled, value);
    }

    /// <summary>
    /// The name of the kind of the rule: "Remove", "Insert", "Replace". The settings of
    /// the rule know their kind, so the row does not know the kinds at all.
    /// </summary>
    public string Name => Rule.Options.Title;

    /// <summary>
    /// The description of the settings of the rule.
    /// </summary>
    public string Description => RuleKinds.Describe(Rule.Options);

    public RuleRowViewModel(RuleDto rule)
    {
        Rule = rule;
        _isEnabled = rule.IsEnabled;
    }

    public RuleDto ToDto()
    {
        return new RuleDto
        {
            Options = Rule.Options.Copy(),
            IsEnabled = IsEnabled
        };
    }
}
