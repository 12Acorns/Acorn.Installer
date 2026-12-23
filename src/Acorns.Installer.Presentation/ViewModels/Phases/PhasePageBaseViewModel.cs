namespace Acorns.Installer.Presentation.ViewModels.Phases;

public abstract class PhasePageBaseViewModel(string id) : ViewModelBase
{
    public string Id { get; } = id;
}