using Acorns.Installer.Domain.Installation;

namespace Acorns.Installer.Domain.Configurations;

public sealed class InstallationSettingsConfig
{
    public PathOptionsConfiguration PathOptions { get; set; } = new();
    public InstallationType InstallationType { get; set; }
}
