using Acorn.Installer.Presentation.Avalonia.Bindings.Views;
using Acorn.Installer.Presentation.Avalonia.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acorn.Installer.Presentation.Avalonia.ViewModels;

internal partial class MainViewModel(InstallationViewModelBase installationPageLayout) : ViewModelBase, IBindTo<MainWindow>
{
    [ObservableProperty]
    public partial ObservableObject CurrentInstallationPageLayout { get; set; } = installationPageLayout;
}
