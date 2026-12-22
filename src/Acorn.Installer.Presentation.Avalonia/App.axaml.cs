using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Acorn.Installer.Presentation.Avalonia.ViewModels;
using Acorn.Installer.Presentation.Avalonia.Views;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Acorn.Installer.Core;

namespace Acorn.Installer.Presentation.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddCommonServices();

        var collection = serviceCollection.BuildServiceProvider();

        var mainWindowViewModel = collection.GetRequiredService<MainViewModel>();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainWindowViewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection collection)
    {
        public IServiceCollection AddCommonServices()
        {
            collection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));
            collection.AddCoreInstaller();
            collection.AddTransient<MainViewModel>();
            collection.AddTransient<InstallationViewModelBase, SidebarInstallationPageLayoutViewModel>();
            return collection;
        }
    }
}