using First_Muai_project.ViewModels;

namespace First_Muai_project.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage()
    {
        InitializeComponent();
        BindingContext = new SignInViewModel(Navigation);
    }
}
