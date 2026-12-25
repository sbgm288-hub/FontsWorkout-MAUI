using System.Windows.Input;
using First_Muai_project.Views;

namespace First_Muai_project.ViewModels;

public class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        NewCheckCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(NewCheckPage)));
        HistoryCommand = new Command(async () => await Shell.Current.GoToAsync($"//{nameof(HistoryPage)}"));
    }

    public ICommand NewCheckCommand { get; }
    public ICommand HistoryCommand { get; }

    public string HelloText => $"שלום, {(App.Current as App)?.CurrentUser?.FirstName}";
}
