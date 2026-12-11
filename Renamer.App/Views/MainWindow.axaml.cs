using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Renamer.App.ViewModels;
using Renamer.App.ViewModels.RuleViewModels;
using Renamer.Domain.Rules.RemoveRule;

namespace Renamer.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DragDrop.AddDragOverHandler(this, OnDragOver);
        DragDrop.AddDropHandler(this, OnDrop);
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.DataTransfer.Contains(DataFormat.File)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private void OnDrop(object? sender, DragEventArgs e)
    {
        if (DataContext is not MainWindowViewModel mainVm || mainVm.IsBusy)
            return;

        var files = e.DataTransfer.TryGetFiles()?.ToList();

        if (files is null || files.Count == 0)
            return;

        mainVm.AddDropped(files.Select(x => x.Path.LocalPath));

        e.Handled = true;
    }

    private async void AddRule_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel mainVm)
            return;

        if (mainVm.IsBusy)
            return;

        var editor = new RemoveRuleEditorViewModel();
        var window = new RuleWindow(editor);

        var accepted = await window.ShowDialog<bool>(this);

        if (!accepted)
            return;

        mainVm.AddRule(editor.CreateRuleDto());
    }
    private async void EditRule_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel mainVm)
            return;

        if (mainVm.IsBusy)
            return;

        var selected = mainVm.RuleList.SelectedRule;

        if (selected == null)
        {
            return;
        }

        if (selected.Rule.Options is not RemoveRuleOptions options)
        {
            return;
        }
        
        var editor = new RemoveRuleEditorViewModel(options);
        var window = new RuleWindow(editor);

        if (!await window.ShowDialog<bool>(this))
        {
            return;
        }

        mainVm.UpdateRule(selected, editor.CreateRuleDto());
    }
}
