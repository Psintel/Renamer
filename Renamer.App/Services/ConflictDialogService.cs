using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

public class ConflictDialogService : IDialogService
{
    private readonly Window _owner;

    public ConflictDialogService(Window owner)
    {
        _owner = owner;
    }

    public async Task<bool> ShowConflictsAsync(IReadOnlyList<string> paths)
    {
        var dialog = new Window
        {
            Title = "Rename conflicts",
            Width = 560,
            Height = 360,
            CanResize = true,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };

        var proceed = false;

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

        var cancelButton = new Button
        {
            Content = "Cancel",
            MinWidth = 80,
        };

        var renameButton = new Button
        {
            Content = "Rename the rest",
            MinWidth = 120,
        };

        cancelButton.Click += (_, _) => dialog.Close();

        renameButton.Click += (_, _) =>
        {
            proceed = true;
            dialog.Close();
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
        };

        buttons.Children.Add(cancelButton);
        buttons.Children.Add(renameButton);

        DockPanel.SetDock(buttons, Dock.Bottom);

        dialog.Content = new DockPanel
        {
            LastChildFill = true,
            Children =
            {
                buttons,
                new ScrollViewer
                {
                    Margin = new Avalonia.Thickness(0, 0, 0, 12),
                    Content = list,
                },
            },
        };

        await dialog.ShowDialog(_owner);

        return proceed;
    }
}
