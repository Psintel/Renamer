using System;
using System.ComponentModel;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules;

namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// One rule of the list of the rules: its settings, its editor and the name that the
/// list shows. The editor changes the settings of the rule, so the description of the
/// rule in the list changes with them.
/// </summary>
public class RuleItemViewModel : ViewModelBase
{
    private bool _isEnabled;

    public RuleItemViewModel(RuleDto rule)
    {
        // The list works with its own copy of the settings: the rules of the application
        // are not changed until the window of the rules is closed with Apply.
        Options = rule.Options.Copy();

        _isEnabled = rule.IsEnabled;

        var kind = RuleKinds.Find(Options.Key)
            ?? throw new NotSupportedException(
                $"The rule {Options.Key} is not supported");

        Editor = kind.CreateEditor(Options);

        Editor.PropertyChanged += OnEditorPropertyChanged;
    }

    /// <summary>
    /// The settings of the rule.
    /// </summary>
    public IRuleOptions Options { get; }

    /// <summary>
    /// The editor of the settings of the rule.
    /// </summary>
    public IRuleEditorViewModel Editor { get; }

    /// <summary>
    /// The name of the kind of the rule: "Remove", "Insert", "Replace".
    /// </summary>
    public string Title => Options.Title;

    /// <summary>
    /// The description of the settings of the rule.
    /// </summary>
    public string Description => Editor.Description;

    /// <summary>
    /// The rule works only when it is enabled.
    /// </summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetField(ref _isEnabled, value);
    }

    /// <summary>
    /// The rule for the application: the settings of the rule are copied, so the list
    /// and the application do not share them.
    /// </summary>
    public RuleDto ToDto()
    {
        return new RuleDto
        {
            Options = Options.Copy(),
            IsEnabled = IsEnabled
        };
    }

    private void OnEditorPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(IRuleEditorViewModel.Description))
            OnPropertyChanged(nameof(Description));
    }
}
