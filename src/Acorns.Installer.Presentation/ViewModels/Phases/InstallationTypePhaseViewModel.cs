using Acorns.Installer.Domain.Installation;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace Acorns.Installer.Presentation.ViewModels.Phases;

public sealed partial class InstallationTypePhaseViewModel([ServiceKey] string id) : PhasePageBaseViewModel(id)
{
    [ObservableProperty]
    public partial InstallationType InstallationType { get; set; } = InstallationType.Install;
}
