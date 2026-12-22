using Acorn.Installer.Core.Domain;

namespace Acorns.Installer.Abstractions;

public interface ISettingsConfigurator
{
    public void Apply(InstallerSettingsConfig);
}
