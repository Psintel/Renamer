using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Styling;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

public class ConflictDialogService : IDialogService
{
    private readonly Window _owner;

    public ConflictDialogService(Window owner)
    {
        _owner = owner;
    }

    public void ShowConflicts(IReadOnlyList<string> paths)
    {
        var dialog = new Window
        {
            Title = "Rename conflicts",
            Width = 560,
            Height = 360,
            CanResize = true,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };

        var list = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = 4,
        };

        foreach (var path in paths)
        {
            list.Children.Add(new TextBlock
            {
                Text = path,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            });
        }

        var okButton = new Button
        {
            Content = "OK",
            MinWidth = 80,
            HorizontalAlignment = HorizontalAlignment.Center,
        };

        okButton.Click += (_, _) => dialog.Close();

        dialog.Content = new DockPanel
        {
            LastChildFill = true,
            Children =
            {
                okButton,
                new ScrollViewer
                {
                    Margin = new Avalonia.Thickness(0, 0, 0, 12),
                    Content = list,
                },
            },
        };

        dialog.Show(_owner);
    }
}
