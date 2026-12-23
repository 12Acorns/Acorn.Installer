using Acorns.Installer.Abstractions;
using Acorns.Installer.Domain;
using Acorns.Installer.Domain.Configurations;

namespace Acorn.Installer.Core.Settings;

public sealed class InstallationTypeSettingsConfigurator : ISettingsConfigurator
{
    public InstallationType InstallationType { get; set; }

    public void Apply(InstallerSettingsConfig config)
    {
        config.InstallationType = InstallationType;
    }
}
