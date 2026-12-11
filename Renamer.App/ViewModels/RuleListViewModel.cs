using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Renamer.Application.DTOs;

namespace Renamer.App.ViewModels;

/// <summary>
/// The rules of the rename: the table of the main window shows them, the window of
/// the rules changes them.
/// </summary>
public class RuleListViewModel : ViewModelBase
{
    /// <summary>
    /// The rules of the rename have changed: the preview of the files is calculated again.
    /// </summary>
    public event EventHandler? RulesChanged;

    private readonly ObservableCollection<RuleRowViewModel> _rules = new();

    private RuleRowViewModel? _selectedRule;

    public RuleListViewModel()
    {
        Rules = new ReadOnlyObservableCollection<RuleRowViewModel>(_rules);
    }

    /// <summary>
    /// The rules of the rename: every row of the table of the main window.
    /// </summary>
    public ReadOnlyObservableCollection<RuleRowViewModel> Rules { get; }

    /// <summary>
    /// The rule that is chosen in the table: the window of the rules shows its settings.
    /// </summary>
    public RuleRowViewModel? SelectedRule
    {
        get => _selectedRule;
        set => SetField(ref _selectedRule, value);
    }

    /// <summary>
    /// Adds a rule to the rename.
    /// </summary>
    public void Add(RuleDto rule)
    {
        _rules.Add(CreateRow(rule));

        RulesChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Replaces every rule of the rename with the rules of the window of the rules.
    /// The chosen rule keeps its place in the list.
    /// </summary>
    public void SetRules(IEnumerable<RuleDto> rules)
    {
        var selectedIndex = SelectedRule is null
            ? -1
            : _rules.IndexOf(SelectedRule);

        foreach (var row in _rules)
            row.PropertyChanged -= OnRulePropertyChanged;

        _rules.Clear();

        foreach (var rule in rules)
            _rules.Add(CreateRow(rule));

        // The chosen rule keeps its place: the rows are new, the place is the same.
        // When the place is gone (the rules of the window are fewer), the choice is
        // cleared: an old row is never left chosen.
        SelectedRule = selectedIndex >= 0 && selectedIndex < _rules.Count
            ? _rules[selectedIndex]
            : null;

        RulesChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// The place of the rule in the list: the window of the rules needs it to show
    /// the settings of the chosen rule.
    /// </summary>
    public int IndexOf(RuleRowViewModel rule)
        => _rules.IndexOf(rule);

    /// <summary>
    /// Chooses the rule at this place of the list.
    /// </summary>
    public void Select(int index)
    {
        if (index < 0 || index >= _rules.Count)
            return;

        SelectedRule = _rules[index];
    }

    /// <summary>
    /// Removes the chosen rule from the rename.
    /// </summary>
    public void DeleteSelected()
    {
        var row = SelectedRule;

        if (row is null)
            return;

        row.PropertyChanged -= OnRulePropertyChanged;

        _rules.Remove(row);

        SelectedRule = null;

        RulesChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Moves the rule one place up in the list.
    /// </summary>
    public void MoveUp(RuleRowViewModel rule)
    {
        var index = _rules.IndexOf(rule);

        if (index <= 0)
            return;

        Move(index, index - 1);
    }

    /// <summary>
    /// Moves the rule one place down in the list.
    /// </summary>
    public void MoveDown(RuleRowViewModel rule)
    {
        var index = _rules.IndexOf(rule);

        if (index < 0 || index >= _rules.Count - 1)
            return;

        Move(index, index + 1);
    }

    /// <summary>
    /// The rules of the rename for the pipeline: every rule keeps its own copy of the
    /// settings.
    /// </summary>
    public IReadOnlyList<RuleDto> GetRules()
    {
        return _rules
            .Select(x => x.ToDto())
            .ToList();
    }

    private RuleRowViewModel CreateRow(RuleDto rule)
    {
        var row = new RuleRowViewModel(rule);

        row.PropertyChanged += OnRulePropertyChanged;

        return row;
    }

    private void Move(int oldIndex, int newIndex)
    {
        if (oldIndex == newIndex)
            return;

        if (oldIndex < 0 || oldIndex >= _rules.Count)
            return;

        var selected = SelectedRule;

        _rules.Move(oldIndex, newIndex);

        SelectedRule = selected;

        RulesChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnRulePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RuleRowViewModel.IsEnabled))
        {
            RulesChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
