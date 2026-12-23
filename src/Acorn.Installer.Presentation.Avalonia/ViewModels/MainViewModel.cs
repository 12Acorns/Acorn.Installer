using Acorn.Installer.Avalonia.ViewModels;
using Acorn.Installer.Core.Domain;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acorn.Installer.Presentation.Avalonia.ViewModels;

internal partial class MainViewModel(InstallationViewModelBase installationPageLayout) : ViewModelBase
{
    // For design view
    public MainViewModel() : this(new SidebarInstallationPageLayoutViewModel(InstallPhases.Default)) { }

    [ObservableProperty]
    public partial ObservableObject CurrentInstallationPageLayout { get; set; } = installationPageLayout;
}
