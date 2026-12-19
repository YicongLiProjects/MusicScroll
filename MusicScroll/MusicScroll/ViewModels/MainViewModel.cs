using CommunityToolkit.Mvvm.ComponentModel;

namespace MusicScroll.ViewModels;

public class MainViewModel : ViewModelBase
{
    public HomeViewModel HomeVm { get; }
    public LibraryViewModel LibraryVm { get; }
    public PreferencesViewModel PreferencesVm { get; }
    public MainViewModel()
    {
        HomeVm = new HomeViewModel();
        LibraryVm = new LibraryViewModel();
        PreferencesVm = new PreferencesViewModel();
    }
}
