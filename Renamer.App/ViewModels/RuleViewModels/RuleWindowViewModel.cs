using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Renamer.App.Commands;
using Renamer.Application.DTOs;

namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// The window of the rules: the catalogue of the kinds of the rules that the
/// application knows on the left, the settings of the rule that is being changed on
/// the right. The window knows the kinds of the rules through the contract of the
/// kind, so a new kind of the rule does not change it.
/// </summary>
public class RuleWindowViewModel : ViewModelBase
{
    private readonly ObservableCollection<RuleItemViewModel> _rules = new();

    private RuleItemViewModel? _selectedRule;

    /// <summary>
    /// The rule whose events the window listens to: the old rule is unsubscribed
    /// before the new one is subscribed.
    /// </summary>
    private RuleItemViewModel? _ruleWithEvents;

    private IRuleEditorViewModel? _editor;

    private IRuleKind? _selectedKind;

    private bool _isInitialized;

    /// <param name="rules">
    /// The rules of the rename: the window works with its own copy of them.
    /// </param>
    /// <param name="selectedIndex">
    /// The rule whose settings are shown when the window opens. The rule is not
    /// chosen when the index is not given: the window waits for the user to pick
    /// a kind on the left.
    /// </param>
    public RuleWindowViewModel(IEnumerable<RuleDto> rules, int? selectedIndex = null)
    {
        Rules = new ReadOnlyObservableCollection<RuleItemViewModel>(_rules);

        AvailableKinds = RuleKinds.All;

        AddRuleCommand = new RelayCommand(AddSelectedKind);

        foreach (var rule in rules)
            Add(new RuleItemViewModel(rule));

        if (selectedIndex is not null &&
            selectedIndex >= 0 &&
            selectedIndex < _rules.Count)
        {
            SelectedRule = _rules[selectedIndex.Value];

            SelectedKind = RuleKinds.Find(_rules[selectedIndex.Value].Options.Key);
        }
        else
        {
            SelectedKind = AvailableKinds.FirstOrDefault();
        }

        _isInitialized = true;
    }

    public ReadOnlyObservableCollection<RuleItemViewModel> Rules { get; }

    public IReadOnlyList<IRuleKind> AvailableKinds { get; }

    /// <summary>
    /// The kind of the rule that the catalogue on the left shows. Picking a kind
    /// adds a rule of that kind to the rename right away: there is no separate
    /// Add button. The catalogue always has a chosen kind.
    /// </summary>
    public IRuleKind? SelectedKind
    {
        get => _selectedKind;
        set
        {
            if (value is null)
                return;

            if (!SetField(ref _selectedKind, value))
                return;

            if (_isInitialized)
                AddRule(value);
        }
    }

    public RuleItemViewModel? SelectedRule
    {
        get => _selectedRule;
        set
        {
            if (!SetField(ref _selectedRule, value))
                return;

            Editor = value?.Editor;

            if (_ruleWithEvents is not null)
                _ruleWithEvents.PropertyChanged -= OnSelectedRulePropertyChanged;

            _ruleWithEvents = value;

            if (value is not null)
                value.PropertyChanged += OnSelectedRulePropertyChanged;

            OnPropertyChanged(nameof(HasEditor));
            OnPropertyChanged(nameof(CurrentRuleTitle));
            OnPropertyChanged(nameof(CurrentRuleDescription));

            RaiseApplyBlockReasonChanged();
        }
    }

    private void OnSelectedRulePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RuleItemViewModel.Description))
            OnPropertyChanged(nameof(CurrentRuleDescription));
    }

    public IRuleEditorViewModel? Editor
    {
        get => _editor;
        private set => SetField(ref _editor, value);
    }

    public bool HasEditor => Editor is not null;

    /// <summary>
    /// There is at least one rule in the rename. The selector of the rules is
    /// available only when there is a rule to choose.
    /// </summary>
    public bool HasRules => _rules.Count > 0;

    public string CurrentRuleTitle => SelectedRule?.Title ?? string.Empty;

    public string CurrentRuleDescription => SelectedRule?.Description ?? string.Empty;

    public string RulesSummary =>
        _rules.Count == 1
            ? "1 rule in the rename"
            : $"{_rules.Count} rules in the rename";

    /// <summary>
    /// Every rule of the rename has to be ready: a rule that is not ready blocks Apply.
    /// The rename has to have at least one rule.
    /// </summary>
    public bool CanApply => _rules.Count > 0 && _rules.All(x => !x.Editor.HasErrors);

    public string ApplyBlockReason
    {
        get
        {
            if (_rules.Count == 0)
                return "Pick a kind on the left to add a rule";

            var invalid = _rules.FirstOrDefault(x => x.Editor.HasErrors);

            if (invalid is null)
                return string.Empty;

            var reason = invalid.Editor.ApplyBlockReason;

            return ReferenceEquals(invalid, SelectedRule)
                ? reason
                : $"{invalid.Title}: {reason}";
        }
    }

    public bool HasApplyBlockReason => !string.IsNullOrEmpty(ApplyBlockReason);

    public ICommand AddRuleCommand { get; }

    public IReadOnlyList<RuleDto> GetRules()
    {
        return _rules
            .Select(x => x.ToDto())
            .ToList();
    }

    public void AddRule(IRuleKind? kind)
    {
        if (kind is null)
            return;

        var item = new RuleItemViewModel(new RuleDto
        {
            Options = kind.CreateOptions(),
            IsEnabled = true
        });

        Add(item);

        SelectedRule = item;

        OnPropertyChanged(nameof(RulesSummary));
        OnPropertyChanged(nameof(HasRules));

        RaiseApplyBlockReasonChanged();
    }

    private void Add(RuleItemViewModel item)
    {
        item.Editor.PropertyChanged += OnEditorPropertyChanged;
        item.Editor.ErrorsChanged += OnEditorErrorsChanged;

        _rules.Add(item);

        OnPropertyChanged(nameof(HasRules));
    }

    private void AddSelectedKind()
    {
        AddRule(SelectedKind);
    }

    private void OnEditorPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IRuleEditorViewModel.ApplyBlockReason))
            return;

        RaiseApplyBlockReasonChanged();
    }

    private void OnEditorErrorsChanged(
        object? sender,
        DataErrorsChangedEventArgs e)
    {
        RaiseApplyBlockReasonChanged();
    }

    private void RaiseApplyBlockReasonChanged()
    {
        OnPropertyChanged(nameof(CanApply));
        OnPropertyChanged(nameof(ApplyBlockReason));
        OnPropertyChanged(nameof(HasApplyBlockReason));
    }
}
