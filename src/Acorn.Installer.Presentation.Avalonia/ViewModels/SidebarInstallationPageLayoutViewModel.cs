using Acorn.Installer.Core.Domain;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Acorn.Installer.Avalonia.ViewModels;

internal partial class SidebarInstallationPageLayoutViewModel : InstallationViewModelBase
{
    private int _selectedIndex = 0;

    public SidebarInstallationPageLayoutViewModel(InstallPhases installPhases)
    {
        InstallationPhases = new(installPhases.Phases.Select((phase, index) => new InstallPhaseItem(phase.Label, index == 0)));
        SelectedPhaseMenu = new InstallationPathOptionsPageViewModel();
    }

    public ObservableCollection<InstallPhaseItem> InstallationPhases { get; set; }
    [ObservableProperty]
    public partial string NextPhaseText { get; private set; } = "Next";
    [ObservableProperty]
    public partial ObservableObject SelectedPhaseMenu { get; private set; }

    [RelayCommand]
    private void OnInstallPhaseItemClicked(InstallPhaseItem? clickedItem)
    {
        if(clickedItem is null) return;
        var index = InstallationPhases.IndexOf(clickedItem);
        if(index == -1) return;
        _selectedIndex = index;
        UpdateBrushColourToIndex(_selectedIndex);
        UpdateNextPhaseButtonText();
    }
    [RelayCommand]
    private void OnNextPhaseClicked()
    {
        _selectedIndex = Math.Min(_selectedIndex + 1, InstallationPhases.Count - 1);
        UpdateBrushColourToIndex(_selectedIndex);
        UpdateNextPhaseButtonText();
    }
    [RelayCommand]
    private void OnBackPhaseClicked()
    {
        _selectedIndex = Math.Max(_selectedIndex - 1, 0);
        UpdateBrushColourToIndex(_selectedIndex);
        UpdateNextPhaseButtonText();
    }
    private void UpdateNextPhaseButtonText()
    {
        NextPhaseText = _selectedIndex == InstallationPhases.Count - 1 ? "Finish" : "Next";
    }
    private void UpdateBrushColourToIndex(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, InstallationPhases.Count);

        for(int i = 0; i < InstallationPhases.Count; i++)
        {
            InstallationPhases[i].IsReached = i <= index;
        }
    }

}
internal sealed partial class InstallPhaseItem(string label, bool isReached) : ObservableObject
{
    public string Label { get; } = label;
    [ObservableProperty]
    public partial bool IsReached { get; set; } = isReached;
}
