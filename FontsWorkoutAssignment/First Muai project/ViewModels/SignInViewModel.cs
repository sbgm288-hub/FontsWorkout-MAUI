using System.Windows.Input;
using First_Muai_project.Helpers;
using First_Muai_project.Service;
using First_Muai_project.Views;

namespace First_Muai_project.ViewModels;

public class SignInViewModel : ViewModelBase
{
    private DBMokup _db;
    private INavigation _navigation;
    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _loginMessage;
    private bool _signInMessageVisible;
    private Color _signInMessageColor = Colors.Red;
    private bool _entryAsPassword;
    private string _passwordIconCode;

    // navigation מגיע מהדף, כי לפני ההתחברות עדיין אין Shell
    public SignInViewModel(INavigation navigation)
    {
        _navigation = navigation;
        _entryAsPassword = true;
        _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
        _signInMessageVisible = false;
        _loginMessage = string.Empty;
        _db = new DBMokup();

        ShowPasswordCommand = new Command(TogglePassordButton);
        SignInCommand = new Command(SignIn, CanSignIn);
        GoToSignUpCommand = new Command(async () => await _navigation.PushAsync(new SignUpPage()));
    }

    public ICommand ShowPasswordCommand { get; }
    public ICommand SignInCommand { get; }
    public ICommand GoToSignUpCommand { get; }

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged();
                ((Command)SignInCommand).ChangeCanExecute();
            }
        }
    }

    public string UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                ((Command)SignInCommand).ChangeCanExecute();
            }
        }
    }

    public string LoginMessage
    {
        get => _loginMessage;
        set
        {
            if (_loginMessage != value)
            {
                _loginMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool SignInMessageVisible
    {
        get => _signInMessageVisible;
        set
        {
            if (_signInMessageVisible != value)
            {
                _signInMessageVisible = value;
                OnPropertyChanged();
            }
        }
    }

    public Color SignInMessageColor
    {
        get => _signInMessageColor;
        set
        {
            if (_signInMessageColor != value)
            {
                _signInMessageColor = value;
                OnPropertyChanged();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (_entryAsPassword != value)
            {
                _entryAsPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string PasswordIconCode
    {
        get => _passwordIconCode;
        set
        {
            if (_passwordIconCode != value)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }

    private bool CanSignIn()
    {
        return !IsBusy && !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword));
    }

    private void TogglePassordButton()
    {
        EntryAsPassword = !EntryAsPassword;
        if (EntryAsPassword)
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
        else
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;
    }

    private async void SignIn()
    {
        SignInMessageVisible = true;

        if (_db.IsExist(UserName, UserPassword))
        {
            LoginMessage = AppMessages.loginMessage;
            SignInMessageColor = Colors.Green;

            // מונע לחיצה כפולה בזמן המעבר, ומשאיר רגע לראות את ההודעה
            IsBusy = true;
            ((Command)SignInCommand).ChangeCanExecute();
            await Task.Delay(700);

            //Navigate to MainPage
            App.EnterApp(_db.GetUser(UserName, UserPassword)!);
        }
        else
        {
            LoginMessage = AppMessages.loginErrorMessage;
            SignInMessageColor = Colors.Red;
        }
    }
}
