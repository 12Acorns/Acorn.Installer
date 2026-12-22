using Acorn.Installer.Presentation.Avalonia.Bindings.Views;
using Acorn.Installer.Presentation.Avalonia.Views;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;

namespace Acorn.Installer.Presentation.Avalonia.ViewModels;

internal partial class SidebarInstallationPageLayoutViewModel : ViewModelBase, IBindTo<SidebarInstallationPageLayoutView>
{
    private int _selectedIndex = 0;

    public SidebarInstallationPageLayoutViewModel()
    {
        InstallationPhases = [new("Path Options", Brushes.White), new("Installation Type", Brushes.Gray)];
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
            if(i <= index)
            {
                InstallationPhases[i] = InstallationPhases[i] with {
                    Stroke = Brushes.White
                };
                continue;
            }
            InstallationPhases[i] = InstallationPhases[i] with {
                Stroke = Brushes.Gray
            };
        }
    }

    public sealed record InstallPhaseItem(string Label, IBrush Stroke);
}
internal partial class InstallationPathOptionsPageViewModel : ViewModelBase, IBindTo<InstallationPathOptionsPageView>
{

}