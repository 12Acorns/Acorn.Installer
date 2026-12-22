using Avalonia;
using Avalonia.Controls.Primitives;

namespace Acorn.Installer.Presentation.Avalonia.Themes.BulletedItems;

internal sealed class BulletedCollectionItem : TemplatedControl
{
    public static readonly StyledProperty<string> LabelTextProperty = AvaloniaProperty.Register<BulletedCollectionItem, string>(nameof(LabelText), string.Empty);

    public string LabelText
    {
        get => GetValue(LabelTextProperty);
        set => SetValue(LabelTextProperty, value);
    }
}