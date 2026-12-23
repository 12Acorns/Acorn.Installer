namespace Acorn.Installer.Core.Domain;

public sealed class InstallPhases
{
    private readonly SortedList<int, InstallPhase> _orderedPhases;

    public static InstallPhases Default { get; } = new([
        (0, new("Path Options")),
        (1, new("Installation Type"))
    ]);

    public InstallPhases(IEnumerable<(int Order, InstallPhase Phase)> phases)
    {
        var uniqueOrderSet = new HashSet<int>();
        if(!phases.All(x => uniqueOrderSet.Add(x.Order)))
        {
            throw new ArgumentException($"{nameof(phases)} cannot contain duplicate order");
        }
        _orderedPhases = [with(phases.ToDictionary())];
    }

    public IReadOnlyList<InstallPhase> Phases => _orderedPhases.Values.AsReadOnly();
}