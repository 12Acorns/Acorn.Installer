using Acorns.Installer.Abstractions.Content;
using Acorns.Installer.Domain.Content;
using Acorns.Installer.Domain.Content.Manifest;

namespace Acorns.Installer.GitHub.Content;

public sealed class GitHubInstaller : IContentDownloader
{
    public async Task<PackageManifest> GetManifestAsync(ContentSource source, CancellationToken cancellationToken = default)
    {
        // tmp
        return new PackageManifest() { ContentUris = [] };
    }
}
