using Acorn.Installer.Avalonia.Bindings.Views;
using Acorn.Installer.Avalonia.Views;
using Acorns.Installer.Domain.Configurations;
using Acorns.Installer.Domain.Installation;
using Acorns.Installer.Presentation.ViewModels;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.IO;

namespace Acorn.Installer.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        var launchConfiguration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("installer-config.json", false)
            .Build();

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddCommonServices();
        serviceCollection.AddOptions<InstallerLaunchSettingsConfig>().Bind(launchConfiguration);
        serviceCollection.Configure<InstallationSettingsConfig>(config => {
            config.InstallationType = InstallationType.Install;
        });
        var provider = serviceCollection.BuildServiceProvider();

        await provider.GetRequiredService<IAsyncStartupValidator>().ValidateAsync();

        var installationConfig = provider.GetRequiredService<IOptions<InstallationSettingsConfig>>();
        var installerLaunchConfig = provider.GetRequiredService<IOptions<InstallerLaunchSettingsConfig>>();
        installationConfig.Value.PathOptions = installerLaunchConfig.Value.DefaultPathOptions;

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
