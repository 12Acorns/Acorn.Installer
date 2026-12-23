using Acorns.Installer.Domain;
using Acorns.Installer.Domain.Configurations;
using Microsoft.Extensions.DependencyInjection;

namespace Acorn.Installer.Core;

public static class DependencyInjection
{
    extension(IServiceCollection collection)
    {
        public IServiceCollection AddCoreInstaller()
        {
            collection.AddOptionsWithValidateOnStart<InstallerSettingsConfig>("default-settings-config-options");
            collection.AddSingleton(InstallPhases.PathOptionsPhase);
            collection.AddSingleton(InstallPhases.PathTypePhase);
            collection.AddSingleton<InstallPhases>();
            return collection;
        }
    }
}
