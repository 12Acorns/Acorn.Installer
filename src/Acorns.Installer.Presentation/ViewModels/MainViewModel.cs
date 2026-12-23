using CommunityToolkit.Mvvm.ComponentModel;

namespace Acorns.Installer.Presentation.ViewModels;

public partial class MainViewModel(InstallationViewModelBase installationPageLayout) : ViewModelBase
{

    [ObservableProperty]
    public partial ObservableObject CurrentInstallationPageLayout { get; set; } = installationPageLayout;
}
