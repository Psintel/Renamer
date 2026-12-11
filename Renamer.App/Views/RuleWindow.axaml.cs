using Avalonia.Controls;
using Avalonia.Interactivity;
using Renamer.App.ViewModels.RuleViewModels;

namespace Renamer.App.Views;

public partial class RuleWindow : Window
{
    public RuleWindow(RuleWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}
