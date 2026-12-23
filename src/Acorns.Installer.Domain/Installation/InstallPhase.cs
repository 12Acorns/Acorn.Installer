namespace Acorns.Installer.Domain.Installation;

/// <param name="Id">Id of the phase. Format is: [author].[module].[label] in kebab-case </param>
public sealed record InstallPhase(string Id, int Order, string Label);
