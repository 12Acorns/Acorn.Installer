using Acorn.Installer.Avalonia.Bindings.Views;
using Acorn.Installer.Avalonia.ViewModels;
using Acorn.Installer.Core;
using Acorn.Installer.Core.Domain;
using Acorn.Installer.Presentation.Avalonia.ViewModels;
using Acorn.Installer.Presentation.Avalonia.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Acorn.Installer.Avalonia;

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

        var provider = serviceCollection.BuildServiceProvider();

        DataTemplates.Add(new TaggedViewLocator(provider));

        var mainWindowViewModel = provider.GetRequiredService<MainViewModel>();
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
            collection.AddTransient(provider => InstallPhases.Default);
            collection.AddTransient<MainViewModel>();
            collection.AddTransient<InstallationViewModelBase, SidebarInstallationPageLayoutViewModel>();
            return collection;
        }
    }
}