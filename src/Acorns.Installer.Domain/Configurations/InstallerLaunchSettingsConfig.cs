using Acorns.Installer.Domain.Content;
using System.ComponentModel.DataAnnotations;

namespace Acorns.Installer.Domain.Configurations;

public sealed class InstallerLaunchSettingsConfig
{
    [Required]
    public required Version SchemaVersion { get; set; }
    [Required]
    public required PathOptionsConfiguration DefaultPathOptions { get; set; }
    [Required]
    public required List<ContentSource> Sources { get; set; }
}
