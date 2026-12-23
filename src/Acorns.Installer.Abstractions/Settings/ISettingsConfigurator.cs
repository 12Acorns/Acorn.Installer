using Acorns.Installer.Domain.Configurations;

namespace Acorns.Installer.Abstractions.Settings;

public interface ISettingsConfigurator
{
    /// <summary>
    /// Apply changes to a deep copied <see cref="InstallationSettingsConfig"/>
    /// </summary>
    /// <param name="config">A deep copy of the <see cref="InstallationSettingsConfig"/></param>
    public void Apply(InstallationSettingsConfig config);
}
