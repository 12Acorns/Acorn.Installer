using Microsoft.Extensions.DependencyInjection;

namespace Acorns.Installer.Abstractions.Installation;

public interface IInstallerModule
{
    public IServiceCollection Register(IServiceCollection collection);
}
