using System.Windows.Input;
using First_Muai_project.Views;

namespace First_Muai_project.ViewModels;

public class AppShellViewModel : ViewModelBase
{
    public AppShellViewModel()
    {
        LogoutCommand = new Command(Logout);
    }

    public ICommand LogoutCommand { get; }

    public bool IsAdmin => (App.Current as App)?.CurrentUser?.IsAdmin ?? false;

    // מוחקים את המשתמש הנוכחי וחוזרים למסך הכניסה
    private void Logout()
    {
        (App.Current as App)!.CurrentUser = null;
        OnPropertyChanged(nameof(IsAdmin));
        App.Current!.Windows[0].Page = new NavigationPage(new SignInPage());
    }
}
