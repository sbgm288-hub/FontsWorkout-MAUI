using First_Muai_project.ViewModels;

namespace First_Muai_project.Views
{
    public partial class TeacherSignUpPage : ContentPage
    {
        public TeacherSignUpPage()
        {
            InitializeComponent();
            BindingContext = new SignUpViewModel(Navigation);
        }
    }
}
