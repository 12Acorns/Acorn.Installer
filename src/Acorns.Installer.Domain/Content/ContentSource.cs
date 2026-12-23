namespace Acorns.Installer.Domain.Content;

public sealed class ContentSource
{
    /// <summary>
    /// cabab-case
    /// </summary>
    public required string Tag { get; set; }
    /// <summary>
    /// Content Provider platform (IE GitHub)
    /// </summary>
    public required string Provider { get; set; }
    public required Uri Location { get; set; }
}
