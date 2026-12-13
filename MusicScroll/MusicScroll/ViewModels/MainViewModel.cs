using CommunityToolkit.Mvvm.ComponentModel;

namespace MusicScroll.ViewModels;

public class MainViewModel : ViewModelBase
{
    public RecommendationsViewModel RecommendationsVm { get; }
    public LibraryViewModel LibraryVm { get; }
    public PreferencesViewModel PreferencesVm { get; }
    public MainViewModel()
    {
        RecommendationsVm = new RecommendationsViewModel();
        LibraryVm = new LibraryViewModel();
        PreferencesVm = new PreferencesViewModel();
    }
}
