using First_Muai_project.ViewModels;

namespace First_Muai_project.Views;

public partial class ResultPage : ContentPage
{
    public ResultPage()
    {
        InitializeComponent();
        BindingContext = new ResultViewModel();
    }
}
