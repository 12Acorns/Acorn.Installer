using Acorn.Installer.Core.Domain.Configurations;
using Microsoft.Extensions.DependencyInjection;

namespace Acorn.Installer.Core;

public static class DependencyInjection
{
    extension(IServiceCollection collection)
    {
        public IServiceCollection AddCoreInstaller()
        {
            collection.AddOptionsWithValidateOnStart<InstallerSettingsConfig>("default-settings-config-options");

            return collection;
        }
    }
}
