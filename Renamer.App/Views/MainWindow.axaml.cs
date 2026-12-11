using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Renamer.App.ViewModels;
using Renamer.App.ViewModels.RuleViewModels;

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

    /// <summary>
    /// The window of the rules: the list of the rules and the settings of the selected
    /// rule. The rules of the rename change only when the window is closed with Apply.
    /// </summary>
    private async void Rules_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel mainVm)
            return;

        if (mainVm.IsBusy)
            return;

        var viewModel = new RuleWindowViewModel(mainVm.GetRules());

        var window = new RuleWindow(viewModel);

        if (!await window.ShowDialog<bool>(this))
            return;

        mainVm.SetRules(viewModel.GetRules());
    }
}
