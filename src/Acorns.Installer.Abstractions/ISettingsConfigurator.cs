using Acorns.Installer.Domain.Configurations;

namespace Acorns.Installer.Abstractions;

public interface ISettingsConfigurator
{
    /// <summary>
    /// Apply changes to a deep copied <see cref="InstallerSettingsConfig"/>
    /// </summary>
    /// <param name="config">A deep copy of the <see cref="InstallerSettingsConfig"/></param>
    public void Apply(InstallerSettingsConfig config);
}
