using System.Collections.ObjectModel;
using System.Windows.Input;
using First_Muai_project.Models;
using First_Muai_project.Service;
using First_Muai_project.Views;

namespace First_Muai_project.ViewModels;

public class HistoryViewModel : ViewModelBase
{
    private readonly HistoryService _history = new();
    private ScanResult? _selectedResult;

    public HistoryViewModel()
    {
        NewCheckCommand = new Command(async () =>
            await Shell.Current.GoToAsync($"//{nameof(MainPage)}/{nameof(NewCheckPage)}"));
        ClearCommand = new Command(async () => await Clear());
    }

    public ICommand NewCheckCommand { get; }
    public ICommand ClearCommand { get; }

    // ObservableCollection מעדכן את המסך לבד כשמוסיפים או מוחקים איבר
    public ObservableCollection<ScanResult> Results { get; } = new();

    public bool HasResults => Results.Count > 0;

    // הבחירה ברשימה פותחת את מסך התוצאה
    public ScanResult? SelectedResult
    {
        get => _selectedResult;
        set
        {
            if (_selectedResult != value)
            {
                _selectedResult = value;
                OnPropertyChanged();
                if (value != null)
                    OpenResult(value);
            }
        }
    }

    private string UserEmail => (App.Current as App)?.CurrentUser?.UserEmail ?? string.Empty;

    // נקרא בכל פעם שהמסך מופיע
    public void Load()
    {
        SelectedResult = null;
        Results.Clear();
        foreach (ScanResult result in _history.GetByUser(UserEmail))
            Results.Add(result);
        OnPropertyChanged(nameof(HasResults));
    }

    private async void OpenResult(ScanResult result)
    {
        Dictionary<string, object> parameters = new Dictionary<string, object>();
        parameters.Add("result", result);
        await Shell.Current.GoToAsync(nameof(ResultPage), parameters);
    }

    private async Task Clear()
    {
        bool isSure = await Shell.Current.DisplayAlertAsync(
            "מחיקת היסטוריה", "למחוק את כל הבדיקות?", "מחיקה", "ביטול");
        if (!isSure) return;

        _history.Clear(UserEmail);
        Load();
    }
}
