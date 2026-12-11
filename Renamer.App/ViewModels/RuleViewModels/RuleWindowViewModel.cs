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
/// The window of the rules: the list of the rules on the left, the settings of the
/// selected rule on the right. The window knows the kinds of the rules through the
/// contract of the kind, so a new kind of the rule does not change it.
/// </summary>
public class RuleWindowViewModel : ViewModelBase
{
    private readonly ObservableCollection<RuleItemViewModel> _rules = new();

    private RuleItemViewModel? _selectedRule;

    private IRuleEditorViewModel? _editor;

    private string? _selectedKindTitle;

    public RuleWindowViewModel(IEnumerable<RuleDto> rules)
    {
        Rules = new ReadOnlyObservableCollection<RuleItemViewModel>(_rules);

        AvailableKinds = RuleKinds.Titles;

        _selectedKindTitle = AvailableKinds.FirstOrDefault();

        AddRuleCommand = new RelayCommand(() => AddRule(_selectedKindTitle));
        DeleteRuleCommand = new RelayCommand(DeleteSelectedRule, () => SelectedRule is not null);
        MoveUpCommand = new RelayCommand(() => MoveSelectedRule(-1), () => CanMoveSelectedRule(-1));
        MoveDownCommand = new RelayCommand(() => MoveSelectedRule(1), () => CanMoveSelectedRule(1));

        foreach (var rule in rules)
            Add(new RuleItemViewModel(rule));

        if (_rules.Count > 0)
            SelectedRule = _rules[0];
    }

    /// <summary>
    /// The rules of the list.
    /// </summary>
    public ReadOnlyObservableCollection<RuleItemViewModel> Rules { get; }

    /// <summary>
    /// The names of the kinds of the rules: the list offers them when a rule is added.
    /// </summary>
    public IReadOnlyList<string> AvailableKinds { get; }

    /// <summary>
    /// The kind of the rule that the button of the list adds.
    /// </summary>
    public string? SelectedKindTitle
    {
        get => _selectedKindTitle;
        set => SetField(ref _selectedKindTitle, value);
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

            OnPropertyChanged(nameof(HasEditor));
            RaiseApplyBlockReasonChanged();

            RaiseCommandsChanged();
        }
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
    /// There is a panel of the settings only when a rule is selected.
    /// </summary>
    public bool HasEditor => Editor is not null;

    /// <summary>
    /// Every rule of the list has to be ready: a rule that is not ready blocks Apply.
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

    public ICommand AddRuleCommand { get; }
    public ICommand DeleteRuleCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    /// <summary>
    /// The rules of the list for the application: the settings of the rules are copied.
    /// </summary>
    public IReadOnlyList<RuleDto> GetRules()
    {
        return _rules
            .Select(x => x.ToDto())
            .ToList();
    }

    /// <summary>
    /// Adds a rule of the kind with this name for the user and selects it.
    /// </summary>
    public void AddRule(string? kindTitle)
    {
        var kind = RuleKinds.FindByTitle(kindTitle ?? string.Empty)
            ?? RuleKinds.All.FirstOrDefault();

        if (kind is null)
            return;

        var item = new RuleItemViewModel(new RuleDto
        {
            Options = kind.CreateOptions(),
            IsEnabled = true
        });

        Add(item);

        SelectedRule = item;
    }

    private void Add(RuleItemViewModel item)
    {
        item.Editor.PropertyChanged += OnEditorPropertyChanged;

        _rules.Add(item);

        RaiseApplyBlockReasonChanged();
    }

    private void DeleteSelectedRule()
    {
        var rule = SelectedRule;

        if (rule is null)
            return;

        var index = _rules.IndexOf(rule);

        rule.Editor.PropertyChanged -= OnEditorPropertyChanged;

        _rules.Remove(rule);

        SelectedRule = _rules.Count == 0
            ? null
            : _rules[Math.Min(index, _rules.Count - 1)];

        RaiseApplyBlockReasonChanged();
    }

    private bool CanMoveSelectedRule(int offset)
    {
        var rule = SelectedRule;

        if (rule is null)
            return false;

        var index = _rules.IndexOf(rule);

        var target = index + offset;

        return index >= 0 && target >= 0 && target < _rules.Count;
    }

    private void MoveSelectedRule(int offset)
    {
        var rule = SelectedRule;

        if (rule is null)
            return;

        var index = _rules.IndexOf(rule);

        var target = index + offset;

        if (index < 0 || target < 0 || target >= _rules.Count)
            return;

        _rules.Move(index, target);

        SelectedRule = rule;

        RaiseCommandsChanged();
    }

    private void OnEditorPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(INotifyDataErrorInfo.HasErrors) &&
            e.PropertyName != nameof(IRuleEditorViewModel.ApplyBlockReason))
        {
            return;
        }

        RaiseApplyBlockReasonChanged();
    }

    private void RaiseApplyBlockReasonChanged()
    {
        OnPropertyChanged(nameof(CanApply));
        OnPropertyChanged(nameof(ApplyBlockReason));
        OnPropertyChanged(nameof(HasApplyBlockReason));
    }

    private void RaiseCommandsChanged()
    {
        (DeleteRuleCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (MoveUpCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (MoveDownCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }
}
