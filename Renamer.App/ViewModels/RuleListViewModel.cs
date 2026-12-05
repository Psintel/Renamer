using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Renamer.Application.DTOs;

namespace Renamer.App.ViewModels;

public class RuleListViewModel : ViewModelBase
{
    public event EventHandler? RulesChanged;
    
    private readonly ObservableCollection<RuleRowViewModel> _rules = new();
    
    public ReadOnlyObservableCollection<RuleRowViewModel> Rules { get; }

    private RuleRowViewModel? _selectedRule;

    public RuleRowViewModel? SelectedRule
    {
        get => _selectedRule;
        set => SetField(ref _selectedRule, value);
    }
    public RuleListViewModel()
    {
        Rules = new ReadOnlyObservableCollection<RuleRowViewModel>(_rules);
    }

    public void Add(RuleDto rule)
    {
        var ruleRow = new RuleRowViewModel(rule);

        ruleRow.PropertyChanged += OnRulePropertyChanged;
        
        _rules.Add(ruleRow);
        
        RulesChanged?.Invoke(this, EventArgs.Empty);
    }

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
    public IReadOnlyList<RuleDto> GetRules()
    {
        return _rules
            .Select(x => x.ToDto())
            .ToList();
    }
    public void MoveUp(RuleRowViewModel rule)
    {
        var index = _rules.IndexOf(rule);

        if (index <= 0)
            return;

        Move(index, index - 1);
    }
    public void MoveDown(RuleRowViewModel rule)
    {
        var index = _rules.IndexOf(rule);

        if (index < 0 || index >= _rules.Count - 1)
            return;

        Move(index, index + 1);
    }
    private void Move(int oldIndex, int newIndex)
    {
        if (oldIndex == newIndex)
            return;

        // Avalonia DataGrid currently does not refresh reliably
        // on ObservableCollection.Move, so emit Remove + Add instead.

        var selected = SelectedRule;

        if (selected is null)
        {
            return;
        }

        _rules.RemoveAt(oldIndex);
        _rules.Insert(newIndex, selected);

        SelectedRule = selected;
        
        RulesChanged?.Invoke(this, EventArgs.Empty);
    }

    public void UpdateRule(RuleRowViewModel row, RuleDto newRule)
    {
        if (!_rules.Contains(row))
            return;

        row.UpdateRule(newRule);
        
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