using Acorns.Installer.Domain.Installation;
using Acorns.Installer.Presentation.ViewModels.Phases;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Acorns.Installer.Presentation.ViewModels;

public partial class InstallationPageViewModel : InstallationViewModelBase
{
    private readonly IServiceProvider _provider;
    private int _selectedIndex = 0;

    public InstallationPageViewModel(InstallPhases installPhases, IServiceProvider provider)
    {
        _provider = provider; 
        Phases = new(installPhases.Phases.Select((phase, index) => new InstallPhaseViewModel(phase, index == 0)));
        SelectedPhaseMenu = _provider.GetRequiredKeyedService<PhasePageBaseViewModel>(Phases[0].Phase.Id);
    }

    public ObservableCollection<InstallPhaseViewModel> Phases { get; set; }
    [ObservableProperty]
    public partial string NextPhaseText { get; private set; } = "Next";
    [ObservableProperty]
    public partial PhasePageBaseViewModel SelectedPhaseMenu { get; private set; }

    [RelayCommand]
    private void OnInstallPhaseItemClicked(InstallPhaseViewModel? clickedItem)
    {
        if(clickedItem is null) return;
        var index = Phases.IndexOf(clickedItem);
        if(index == -1) return;
        _selectedIndex = index;
        GoTo(_selectedIndex);
    }
    [RelayCommand]
    private void OnNextPhaseClicked() => GoTo(_selectedIndex + 1);
    [RelayCommand]
    private void OnBackPhaseClicked() => GoTo(_selectedIndex - 1);
    [MemberNotNull(nameof(SelectedPhaseMenu))]
    private void GoTo(int index)
    {
        _selectedIndex = Math.Clamp(index, 0, Phases.Count - 1);
        SelectedPhaseMenu = _provider.GetRequiredKeyedService<PhasePageBaseViewModel>(Phases[_selectedIndex].Phase.Id);

        for(var i = 0; i < Phases.Count; i++)
        {
            Phases[i].IsReached = i <= _selectedIndex;
        }

        NextPhaseText = _selectedIndex == Phases.Count - 1 ? "Finish" : "Next";
    }
}
