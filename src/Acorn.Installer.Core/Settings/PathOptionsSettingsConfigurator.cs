using Acorns.Installer.Abstractions;
using Acorns.Installer.Domain.Configurations;

namespace Acorn.Installer.Core.Settings;

public sealed class PathOptionsSettingsConfigurator : ISettingsConfigurator
{
    public string InstallationDirectory { get; set; } = "";

    public void Apply(InstallerSettingsConfig config)
    {
        if(InstallationDirectory is null)
        {
            throw new NullReferenceException();
        }
        var installTaggedPath = config.PathOptionsConfiguration.TaggedPaths.Single(x => x.Tag.Equals("install-paths".AsSpan(), StringComparison.Ordinal));
        if(installTaggedPath.Paths.Count != 1)
        {
            throw new Exception();
        }
        installTaggedPath.Paths[0] = InstallationDirectory;
    }
}
