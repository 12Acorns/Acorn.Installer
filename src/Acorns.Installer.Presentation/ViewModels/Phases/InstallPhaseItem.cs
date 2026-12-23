using Acorns.Installer.Domain.Installation;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Acorns.Installer.Presentation.ViewModels;

public sealed partial class InstallPhaseViewModel(InstallPhase phase, bool isReached) : ObservableObject
{
    public InstallPhase Phase { get; } = phase;
    [ObservableProperty]
    public partial bool IsReached { get; set; } = isReached;
}
