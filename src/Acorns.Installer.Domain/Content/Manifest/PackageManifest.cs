using System.ComponentModel.DataAnnotations;

namespace Acorns.Installer.Domain.Content.Manifest;

public sealed class PackageManifest
{
    [MinLength(1), Required]
    public required IReadOnlyList<PackageManifestResource> ContentUris { get; set; }
}
