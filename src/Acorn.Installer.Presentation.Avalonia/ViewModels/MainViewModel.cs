using Acorn.Installer.Presentation.Avalonia.Bindings.Views;
using Acorn.Installer.Presentation.Avalonia.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acorn.Installer.Presentation.Avalonia.ViewModels;

internal partial class MainViewModel : ViewModelBase, IBindTo<MainWindow>
{
    public MainViewModel(ViewModelBase installationPageLayout)
	{
        CurrentInstallationPageLayout = installationPageLayout;
	}
    public MainViewModel()
    {
        CurrentInstallationPageLayout = new SidebarInstallationPageLayoutViewModel();
    }

    [ObservableProperty]
    public partial ObservableObject CurrentInstallationPageLayout { get; set; }
}
