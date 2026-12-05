using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Logging;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Renamer.App.Interfaces;
using Renamer.App.Services;
using Renamer.App.ViewModels;
using Renamer.App.Views;
using Renamer.Application.Interfaces;
using Renamer.Application.Services;
using Renamer.Infrastructure.FileSystem;

namespace Renamer.App;

public partial class App : Avalonia.Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var mainWindow = new MainWindow();
        
        var services = new ServiceCollection();

        ConfigureServices(services, mainWindow);

        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            mainWindow.DataContext =
                Services.GetRequiredService<MainWindowViewModel>();

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ConfigureServices(IServiceCollection services,  MainWindow mainWindow)
    {
        services.AddSingleton<IRenameService, RenameService>();
        services.AddSingleton<IRuleFactory, RuleFactory>();
        services.AddSingleton<IFileMapper, FileMapper>();
        services.AddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<RenameBatchExecutor, RenameBatchExecutor>();
        services.AddSingleton<RenamePlanner, RenamePlanner>();
        services.AddSingleton(PathComparison.Comparer);
        
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<IFileDialogService>(
            new FileDialogService(mainWindow));
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace(LogEventLevel.Warning, LogArea.Binding);
}