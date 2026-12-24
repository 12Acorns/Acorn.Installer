using Acorns.Installer.Domain.Configurations;
using Acorns.Installer.Domain.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Acorn.Installer.Core;

public static class DependencyInjection
{
    extension(IServiceCollection collection)
    {
        public IServiceCollection AddCoreInstaller()
        {
            collection.AddOptionsWithValidateOnStart<InstallerLaunchSettingsConfig>()
                .Validate(c => c.SchemaVersion is not null && c.Sources is not null,
                    "SchemaVersion and Sources are required")
                .Validate(c => c.DefaultPathOptions?.TaggedPaths
                        .Where(t => t.Tag == "install-path").ToList() is [{ Paths.Count: 1 }],
                    "Exactly one 'install-path' entry with one path is required")
                .Validate(c => c.DefaultPathOptions?.TaggedPaths.All(p => p.Paths.Count > 0) == true,
                    "All tagged paths need at-least one path");
            collection.AddSingleton(InstallPhases.PathOptionsPhase);
            collection.AddSingleton(InstallPhases.PathTypePhase);
            collection.AddSingleton<InstallPhases>();

            var launchConfiguration = new ConfigurationBuilder()
               .SetBasePath(AppContext.BaseDirectory)
               .AddJsonFile("installer-config.json", false)
               .Build();

            collection.AddOptions<InstallerLaunchSettingsConfig>().Bind(launchConfiguration);
            collection.AddOptions<InstallationSettingsConfig>()
                .Configure<IOptions<InstallerLaunchSettingsConfig>>((user, launch) => 
                    user.PathOptions = new() { TaggedPaths = [.. launch.Value.DefaultPathOptions.TaggedPaths.Select(t => new TaggedPaths(t.Tag, [.. t.Paths]))] });

            return collection;
        }
    }
}
