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

    /// <param name="rules">
    /// The rules of the rename: the window works with its own copy of them.
    /// </param>
    /// <param name="selectedIndex">
    /// The rule whose settings are shown when the window opens. The rule is not
    /// chosen when the index is not given: the window waits for the user to add
    /// a rule of the chosen kind.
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

            // The catalogue shows the kind of the rule that is being changed: the
            // user sees which kind of the rule the settings belong to.
            SelectedKind = RuleKinds.Find(_rules[selectedIndex.Value].Options.Key);
        }
        else
        {
            // The catalogue always has a chosen kind: the first one of the list.
            SelectedKind = AvailableKinds.FirstOrDefault();
        }
    }

    /// <summary>
    /// The rules of the rename that the window works with. The table of the main
    /// window shows them, the window of the rules changes them.
    /// </summary>
    public ReadOnlyObservableCollection<RuleItemViewModel> Rules { get; }

    /// <summary>
    /// The kinds of the rules that the application knows: the catalogue on the left
    /// offers them, a rule of the chosen kind is added to the rename.
    /// </summary>
    public IReadOnlyList<IRuleKind> AvailableKinds { get; }

    /// <summary>
    /// The kind of the rule that the button of the catalogue adds. The catalogue
    /// always has a chosen kind: the first one of the list when the user has not
    /// chosen any.
    /// </summary>
    public IRuleKind? SelectedKind
    {
        get => _selectedKind;
        set
        {
            // The list can lose its choice when it is filled: the chosen kind stays.
            if (value is null)
                return;

            SetField(ref _selectedKind, value);
        }
    }

    /// <summary>
    /// The rule whose settings are shown on the right.
    /// </summary>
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

    /// <summary>
    /// The description of the rule follows its settings: the window shows the new one.
    /// </summary>
    private void OnSelectedRulePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RuleItemViewModel.Description))
            OnPropertyChanged(nameof(CurrentRuleDescription));
    }

    /// <summary>
    /// The editor of the settings of the selected rule. The panel of the editor is
    /// chosen by the kind of the rule.
    /// </summary>
    public IRuleEditorViewModel? Editor
    {
        get => _editor;
        private set => SetField(ref _editor, value);
    }

    /// <summary>
    /// There is a panel of the settings only when a rule is being changed.
    /// </summary>
    public bool HasEditor => Editor is not null;

    /// <summary>
    /// The name of the kind of the rule that is being changed.
    /// </summary>
    public string CurrentRuleTitle => SelectedRule?.Title ?? string.Empty;

    /// <summary>
    /// The description of the settings of the rule that is being changed. The
    /// description follows the settings: it changes with them.
    /// </summary>
    public string CurrentRuleDescription => SelectedRule?.Description ?? string.Empty;

    /// <summary>
    /// How many rules the rename has.
    /// </summary>
    public string RulesSummary =>
        _rules.Count == 1
            ? "1 rule in the rename"
            : $"{_rules.Count} rules in the rename";

    /// <summary>
    /// Every rule of the rename has to be ready: a rule that is not ready blocks Apply.
    /// </summary>
    public bool CanApply => _rules.All(x => !x.Editor.HasErrors);

    /// <summary>
    /// The reason why Apply is blocked. It is empty when every rule is ready.
    /// </summary>
    public string ApplyBlockReason
    {
        get
        {
            var invalid = _rules.FirstOrDefault(x => x.Editor.HasErrors);

            if (invalid is null)
                return string.Empty;

            var reason = invalid.Editor.ApplyBlockReason;

            return ReferenceEquals(invalid, SelectedRule)
                ? reason
                : $"{invalid.Title}: {reason}";
        }
    }

    /// <summary>
    /// The reason of the blocked Apply is shown only when there is a reason.
    /// </summary>
    public bool HasApplyBlockReason => !string.IsNullOrEmpty(ApplyBlockReason);

    /// <summary>
    /// Adds a rule of the chosen kind to the rename.
    /// </summary>
    public ICommand AddRuleCommand { get; }

    /// <summary>
    /// The rules of the rename for the application: the settings of the rules are copied.
    /// </summary>
    public IReadOnlyList<RuleDto> GetRules()
    {
        return _rules
            .Select(x => x.ToDto())
            .ToList();
    }

    /// <summary>
    /// Adds a rule of the kind to the rename and shows its settings.
    /// </summary>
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

        RaiseApplyBlockReasonChanged();
    }

    private void Add(RuleItemViewModel item)
    {
        item.Editor.PropertyChanged += OnEditorPropertyChanged;
        item.Editor.ErrorsChanged += OnEditorErrorsChanged;

        _rules.Add(item);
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

    /// <summary>
    /// The validators of the settings tell that they have changed through the event
    /// of the errors: the window follows it, so the Apply button is never wrong.
    /// </summary>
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
