using Acorns.Installer.Abstractions.Content;
using Acorns.Installer.Domain.Content.Manifest;

namespace Acorns.Installer.GitHub.Installer;

public sealed class GitHubInstaller : IContentDownloader
{
    public string Author { get; }

    public GitHubInstaller(string author)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        Author = author;
    }

    public async Task<PackageManifest> GetManifestAsync()
    {
        // tmp
        return new PackageManifest() { ContentUris = [] };
    }
}
