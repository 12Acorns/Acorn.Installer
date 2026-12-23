using Acorn.Installer.Avalonia.Bindings.Views;
using Acorns.Installer.Presentation.ViewModels.Phases;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Acorn.Installer.Avalonia.Views;

public partial class InstallationTypePhaseView : ContentPage, IViewFor<InstallationTypePhaseViewModel>
{
    public InstallationTypePhaseView()
    {
        InitializeComponent();
    }
}