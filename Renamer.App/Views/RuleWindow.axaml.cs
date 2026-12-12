using Avalonia.Controls;
using Avalonia.Interactivity;
using Renamer.App.ViewModels.RuleViewModels;

namespace Renamer.App.Views;

public partial class RuleWindow : Window
{
    // Parameterless constructor is required so the XAML resource stays reachable
    // via the runtime loader (Avalonia warning AVLN3001). Instances are always
    // created with a view model explicitly from code.
    public RuleWindow()
    {
        InitializeComponent();
    }

    public RuleWindow(RuleWindowViewModel viewModel)
        : this()
    {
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
