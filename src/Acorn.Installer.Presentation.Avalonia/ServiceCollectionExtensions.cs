using Acorn.Installer.Core;
using Acorns.Installer.Domain.Installation;
using Acorns.Installer.Presentation.ViewModels;
using Acorns.Installer.Presentation.ViewModels.Phases;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Acorn.Installer.Avalonia;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection collection)
    {
        public IServiceCollection AddCommonServices()
        {
            collection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));
            collection.AddCoreInstaller();
            collection.AddTransient<MainViewModel>();
            collection.AddTransient<InstallationViewModelBase, InstallationPageViewModel>();

            collection.AddPhasePage<PathOptionsPhaseViewModel>(InstallPhases.PathOptionsPhase);
            collection.AddPhasePage<InstallationTypePhaseViewModel>(InstallPhases.PathTypePhase);

            return collection;
        }
        public IServiceCollection AddPhasePage<TViewModel>(InstallPhase phase) where TViewModel : PhasePageBaseViewModel => collection.AddKeyedSingleton<PhasePageBaseViewModel, TViewModel>(phase.Id);
    }
}