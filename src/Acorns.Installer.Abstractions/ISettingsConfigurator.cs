using Acorn.Installer.Core.Domain.Configurations;

namespace Acorns.Installer.Abstractions;

public interface ISettingsConfigurator
{
    /// <summary>
    /// Apply changes to a copied <see cref="InstallerSettingsConfig"/>
    /// </summary>
    /// <param name="config">A copy of the <see cref="InstallerSettingsConfig"/></param>
    public void Apply(InstallerSettingsConfig config);
}
