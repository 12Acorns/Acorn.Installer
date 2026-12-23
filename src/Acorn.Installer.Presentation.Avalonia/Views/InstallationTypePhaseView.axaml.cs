using Acorn.Installer.Avalonia.Bindings.Views;
using Acorns.Installer.Presentation.ViewModels.Phases;
using Avalonia.Controls;

namespace Acorn.Installer.Avalonia.Views;

public partial class InstallationTypePhaseView : ContentPage, IViewFor<InstallationTypePhaseViewModel>
{
    public InstallationTypePhaseView()
    {
        InitializeComponent();
    }
}