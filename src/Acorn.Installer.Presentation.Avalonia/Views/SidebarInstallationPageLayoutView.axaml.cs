using Acorn.Installer.Avalonia.Bindings.Views;
using Acorn.Installer.Avalonia.ViewModels;
using Avalonia.Controls;

namespace Acorn.Installer.Avalonia.Views;

public partial class SidebarInstallationPageLayoutView : ContentPage, IViewFor<SidebarInstallationPageLayoutViewModel>
{
    public SidebarInstallationPageLayoutView()
    {
        InitializeComponent();
    }
}