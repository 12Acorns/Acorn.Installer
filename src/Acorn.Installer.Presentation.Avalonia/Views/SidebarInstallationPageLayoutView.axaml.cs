using Acorn.Installer.Avalonia.Bindings.Views;
using Acorns.Installer.Presentation.ViewModels;
using Avalonia.Controls;

namespace Acorn.Installer.Avalonia.Views;

public partial class SidebarInstallationPageLayoutView : ContentPage, IViewFor<InstallationPageViewModel>
{
    public SidebarInstallationPageLayoutView()
    {
        InitializeComponent();
    }
}