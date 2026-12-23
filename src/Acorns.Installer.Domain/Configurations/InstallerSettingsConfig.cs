using System.ComponentModel.DataAnnotations;

namespace Acorns.Installer.Domain.Configurations;

public sealed class InstallerSettingsConfig
{
    public PathOptionsConfiguration PathOptionsConfiguration { get; set; } = new();
    public InstallationType InstallationType { get; set; } = InstallationType.Install;
}
