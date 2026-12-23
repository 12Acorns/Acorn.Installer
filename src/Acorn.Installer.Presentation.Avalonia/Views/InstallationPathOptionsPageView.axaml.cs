using Acorn.Installer.Avalonia.Bindings.Views;
using Acorn.Installer.Avalonia.ViewModels;
using Avalonia.Controls;

namespace Acorn.Installer.Avalonia.Views;

public partial class InstallationPathOptionsPageView : ContentPage, IViewFor<InstallationPathOptionsPageViewModel>
{
    public InstallationPathOptionsPageView()
    {
        InitializeComponent();
    }
}