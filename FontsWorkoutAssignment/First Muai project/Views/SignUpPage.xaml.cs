using First_Muai_project.ViewModels;

namespace First_Muai_project.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel(Navigation);
    }
}
