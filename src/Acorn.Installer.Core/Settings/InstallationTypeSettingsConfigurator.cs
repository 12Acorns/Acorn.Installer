using Acorns.Installer.Abstractions.Settings;
using Acorns.Installer.Domain.Configurations;
using Acorns.Installer.Domain.Installation;

namespace Acorn.Installer.Core.Settings;

public sealed class InstallationTypeSettingsConfigurator : ISettingsConfigurator
{
    public InstallationType InstallationType { get; set; }

    public void Apply(InstallationSettingsConfig config)
    {
        config.InstallationType = InstallationType;
    }
}
