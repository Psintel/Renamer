using Renamer.App.Services;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules.RemoveRule;

namespace Renamer.App.ViewModels;

public class RuleRowViewModel : ViewModelBase
{
    public RuleDto Rule { get; private set; }
    
    private bool _isSelected;

    public bool IsSelected
    {
        get => _isSelected; 
        set => SetField(ref  _isSelected, value);
    }

    private bool _isEnabled;
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetField(ref _isEnabled, value);
    }

    public string Name => Rule.Options switch
    {
        RemoveRuleOptions => "Remove",
        _ => "Unknown"
    };

    public string Description => RuleDescriptionFormatter.Format(Rule.Options);

    public RuleRowViewModel(RuleDto rule)
    {
        Rule = rule;
        _isEnabled = rule.IsEnabled;
    }

    public void UpdateRule(RuleDto rule)
    {
        Rule = rule;

        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Description));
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