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
                .Validate(c => c.DefaultPathOptions.TaggedPaths.Count > 0,
                    "No tagged paths found")
                .Validate(c => c.DefaultPathOptions.TaggedPaths.All(t => t.Paths.Count > 0),
                    "Every tag needs at least one path")
                .Validate(c => {
                    try
                    {
                        return c.DefaultPathOptions.TaggedPaths.SingleOrDefault(x => x.Tag.Equals("install-path".AsSpan(), StringComparison.Ordinal)) is not null;
                    }
                    catch
                    {
                        return false;
                    }
                }, "Required tag 'instal-path' is missing. Follow Getting Started to view example config setup. ")
                .Validate(c => c.DefaultPathOptions.TaggedPaths.First(x => x.Tag.Equals("install-path".AsSpan(), StringComparison.Ordinal)).Paths.Count == 1, "Only one path can be included under the 'install-path' tag");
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
