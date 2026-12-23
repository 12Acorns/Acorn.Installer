namespace Acorns.Installer.Domain.Installation;

public sealed class InstallPhases
{
    private readonly List<InstallPhase> _phases;

    public static InstallPhase PathOptionsPhase { get; } = new("acorns.core.path-options", 100, "Path Options");
    public static InstallPhase PathTypePhase { get; } = new("acorns.core.installation-type", 200, "Installation Type");

    public InstallPhases(IEnumerable<InstallPhase> phases)
    {
        _phases = phases.OrderBy(x => x.Order).ThenBy(x => x.Id, StringComparer.Ordinal).ToList();
    }

    public IReadOnlyList<InstallPhase> Phases => _phases;
}