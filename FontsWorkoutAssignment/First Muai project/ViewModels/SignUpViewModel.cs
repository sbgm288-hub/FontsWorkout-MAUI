using System.Windows.Input;
using First_Muai_project.Helpers;
using First_Muai_project.Models;
using First_Muai_project.Service;

namespace First_Muai_project.ViewModels;

public class SignUpViewModel : ViewModelBase
{
    private readonly DBMokup _db = new();
    private string? _firstName;
    private string? _lastName;
    private string? _email;
    private bool _isEmailValid;
    private string? _password;
    private string? _mobile;
    private bool _entryAsPassword;
    private string? _passwordIconCode;
    private string _signUpMessage = string.Empty;
    private bool _signUpMessageVisible;
    private Color _signUpMessageColor = Colors.Red;

    public SignUpViewModel(INavigation navigation)
    {
        EntryAsPassword = true;
        PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
        ShowPasswordCommand = new Command(TogglePasswordButton);
        SignUpCommand = new Command(SignUp, Validate);
        GoToSignInCommand = new Command(async () => await navigation.PopAsync());
    }

    public ICommand ShowPasswordCommand { get; }
    public ICommand SignUpCommand { get; }
    public ICommand GoToSignInCommand { get; }

    public string? FirstName
    {
        get => _firstName;
        set
        {
            if (_firstName != value)
            {
                _firstName = value;
                OnPropertyChanged();
                SignUpMessageVisible = false;
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? LastName
    {
        get => _lastName;
        set
        {
            if (_lastName != value)
            {
                _lastName = value;
                OnPropertyChanged();
                SignUpMessageVisible = false;
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? UserEmail
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEmailInvalid));
                SignUpMessageVisible = false;
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    // Set by the CommunityToolkit EmailValidationBehavior in the page (OneWayToSource)
    public bool IsEmailValid
    {
        get => _isEmailValid;
        set
        {
            if (_isEmailValid != value)
            {
                _isEmailValid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEmailInvalid));
            }
        }
    }

    // True once something was typed that is not a valid email address
    public bool IsEmailInvalid => !string.IsNullOrEmpty(UserEmail) && !IsEmailValid;

    public string? UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                SignUpMessageVisible = false;
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string? Mobile
    {
        get => _mobile;
        set
        {
            if (_mobile != value)
            {
                _mobile = value;
                OnPropertyChanged();
                SignUpMessageVisible = false;
                (SignUpCommand as Command)?.ChangeCanExecute();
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

    public string? PasswordIconCode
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

    public string SignUpMessage
    {
        get => _signUpMessage;
        set
        {
            if (_signUpMessage != value)
            {
                _signUpMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool SignUpMessageVisible
    {
        get => _signUpMessageVisible;
        set
        {
            if (_signUpMessageVisible != value)
            {
                _signUpMessageVisible = value;
                OnPropertyChanged();
            }
        }
    }

    public Color SignUpMessageColor
    {
        get => _signUpMessageColor;
        set
        {
            if (_signUpMessageColor != value)
            {
                _signUpMessageColor = value;
                OnPropertyChanged();
            }
        }
    }

    private void TogglePasswordButton()
    {
        EntryAsPassword = !EntryAsPassword;
        PasswordIconCode = EntryAsPassword
            ? FontHelper.CLOSED_EYE_ICON
            : FontHelper.OPEN_EYE_ICON;
    }

    private async void SignUp()
    {
        // The button only requires non-empty fields; correctness is checked on click
        if (!IsEmailValid)
        {
            ShowMessage(AppMessages.invalidEmailMessage, Colors.Red);
            return;
        }

        if (UserPassword!.Length <= 5)
        {
            ShowMessage(AppMessages.shortPasswordMessage, Colors.Red);
            return;
        }

        if (Mobile!.Length != 10 || !Mobile.All(char.IsDigit))
        {
            ShowMessage(AppMessages.invalidMobileMessage, Colors.Red);
            return;
        }

        User newUser = new User
        {
            FirstName = FirstName!.Trim(),
            LastName = LastName!.Trim(),
            UserEmail = UserEmail!,
            UserPassword = UserPassword,
            Mobile = Mobile
        };

        //Register user into DB
        if (!_db.AddUser(newUser))
        {
            ShowMessage(AppMessages.emailTakenMessage, Colors.Red);
            return;
        }

        ShowMessage(AppMessages.loginMessage, Colors.Green);

        // Block a double click and leave the message visible for a moment
        IsBusy = true;
        ((Command)SignUpCommand).ChangeCanExecute();
        await Task.Delay(700);

        //Save User to Current User, Go to Main Page
        App.EnterApp(newUser);
    }

    private void ShowMessage(string message, Color color)
    {
        SignUpMessage = message;
        SignUpMessageColor = color;
        SignUpMessageVisible = true;
    }

    // Enables the button once every field has some text
    private bool Validate() =>
        !IsBusy &&
        !string.IsNullOrWhiteSpace(FirstName) &&
        !string.IsNullOrWhiteSpace(LastName) &&
        !string.IsNullOrWhiteSpace(UserEmail) &&
        !string.IsNullOrWhiteSpace(UserPassword) &&
        !string.IsNullOrWhiteSpace(Mobile);
}
