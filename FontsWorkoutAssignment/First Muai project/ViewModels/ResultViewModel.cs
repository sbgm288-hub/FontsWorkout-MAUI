using System.Windows.Input;
using First_Muai_project.Models;
using First_Muai_project.Views;

namespace First_Muai_project.ViewModels;

// IQueryAttributable - מקבל את התוצאה שנשלחה ב-GoToAsync
public class ResultViewModel : ViewModelBase, IQueryAttributable
{
    private ScanResult? _result;

    public ResultViewModel()
    {
        AnotherCheckCommand = new Command(async () =>
            await Shell.Current.GoToAsync($"//{nameof(MainPage)}/{nameof(NewCheckPage)}"));
        HomeCommand = new Command(async () => await Shell.Current.GoToAsync($"//{nameof(MainPage)}"));
    }

    public ICommand AnotherCheckCommand { get; }
    public ICommand HomeCommand { get; }

    public ScanResult? Result
    {
        get => _result;
        set
        {
            if (_result != value)
            {
                _result = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RiskTitle));
                OnPropertyChanged(nameof(HasNoWarnings));
            }
        }
    }

    public string RiskTitle => $"רמת סיכון: {Result?.RiskName}";

    public bool HasNoWarnings => Result != null && Result.Warnings.Count == 0;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("result"))
            Result = query["result"] as ScanResult;
    }
}
