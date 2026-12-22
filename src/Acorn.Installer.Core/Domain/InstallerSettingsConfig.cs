namespace Acorn.Installer.Core.Domain;

public sealed class InstallerSettingsConfig
{
    public PathOptionsConfiguration PathOptionsConfiguration { get; set; } = new();
    public InstallationType InstallationType { get; set; } = InstallationType.Install;
}
public sealed class PathOptionsConfiguration
{
    public List<TaggedPaths> TaggedPaths { get; set; } = [];
}
public sealed record TaggedPaths(string Tag, List<string> Paths);
