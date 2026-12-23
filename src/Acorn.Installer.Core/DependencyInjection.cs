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
            collection.AddOptionsWithValidateOnStart<InstallerSettingsConfig>()
                .Validate(c => c.PathOptionsConfiguration.TaggedPaths.Count > 0,
                    "No tagged paths found")
                .Validate(c => c.PathOptionsConfiguration.TaggedPaths.All(t => t.Paths.Count > 0),
                    "Every tag needs at least one path")
                .Validate(c => {
                    try
                    {
                        return c.PathOptionsConfiguration.TaggedPaths.SingleOrDefault(x => x.Tag.Equals("install-path".AsSpan(), StringComparison.Ordinal)) is not null;
                    }
                    catch
                    {
                        return false;
                    }
                }, "Required tag 'instal-path' is missing. Follow Getting Started to view example config setup. ")
                .Validate(c => c.PathOptionsConfiguration.TaggedPaths.First(x => x.Tag.Equals("install-path".AsSpan(), StringComparison.Ordinal)).Paths.Count == 1, "Only one path can be included under the 'install-path' tag");
            collection.AddSingleton(InstallPhases.PathOptionsPhase);
            collection.AddSingleton(InstallPhases.PathTypePhase);
            collection.AddSingleton<InstallPhases>();
            return collection;
        }
    }
}
