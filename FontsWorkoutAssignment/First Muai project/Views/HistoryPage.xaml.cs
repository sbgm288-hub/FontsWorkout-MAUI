using First_Muai_project.ViewModels;

namespace First_Muai_project.Views;

public partial class HistoryPage : ContentPage
{
    private readonly HistoryViewModel _viewModel = new();

    public HistoryPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Load();
    }
}
