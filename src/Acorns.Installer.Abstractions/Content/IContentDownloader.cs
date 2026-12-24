using Acorns.Installer.Domain.Content;
using Acorns.Installer.Domain.Content.Manifest;

namespace Acorns.Installer.Abstractions.Content;

public interface IContentDownloader
{
    // TODO implement paramaters required
    public Task<PackageManifest> GetManifestAsync(ContentSource source, CancellationToken cancellationToken = default);
}
