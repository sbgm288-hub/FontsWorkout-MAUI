using First_Muai_project.Service;
using First_Muai_project.ViewModels;

namespace First_Muai_project.Views;

public partial class NewCheckPage : ContentPage
{
    private readonly NewCheckViewModel _viewModel = new(new RuleAnalyzer());

    public NewCheckPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    // יצאו מהמסך באמצע הניתוח - מבטלים אותו
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.CancelCommand.Execute(null);
    }
}
