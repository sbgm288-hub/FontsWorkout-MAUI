using System.Windows.Input;
using First_Muai_project.Helpers;
using First_Muai_project.Models;
using First_Muai_project.Service;
using First_Muai_project.Views;

namespace First_Muai_project.ViewModels;

// למסך יש שלושה מצבים: הזנת הודעה, ניתוח בתהליך (IsBusy), הניתוח נכשל (IsFailed)
public class NewCheckViewModel : ViewModelBase
{
    private readonly IMessageAnalyzer _analyzer;
    private readonly HistoryService _history = new();
    private CancellationTokenSource? _cancelSource;

    private string _messageText = string.Empty;
    private string _errorText = string.Empty;
    private bool _isFailed;

    public NewCheckViewModel(IMessageAnalyzer analyzer)
    {
        _analyzer = analyzer;
        AnalyzeCommand = new Command(async () => await Analyze());
        CancelCommand = new Command(() => _cancelSource?.Cancel());
        EditCommand = new Command(() => IsFailed = false);
    }

    public ICommand AnalyzeCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand EditCommand { get; }

    public string MessageText
    {
        get => _messageText;
        set
        {
            if (_messageText != value)
            {
                _messageText = value;
                OnPropertyChanged();
                ErrorText = string.Empty;
            }
        }
    }

    public string ErrorText
    {
        get => _errorText;
        set
        {
            if (_errorText != value)
            {
                _errorText = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorText);

    public bool IsFailed
    {
        get => _isFailed;
        set
        {
            if (_isFailed != value)
            {
                _isFailed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsInputVisible));
            }
        }
    }

    public bool IsInputVisible => !IsBusy && !IsFailed;

    public async Task Analyze()
    {
        if (IsBusy) return;

        if (string.IsNullOrWhiteSpace(MessageText))
        {
            ErrorText = AppMessages.emptyTextMessage;
            return;
        }

        IsFailed = false;
        SetBusy(true);
        _cancelSource = new CancellationTokenSource();

        try
        {
            ScanResult result = await _analyzer.AnalyzeAsync(MessageText, _cancelSource.Token);
            result.UserEmail = (App.Current as App)?.CurrentUser?.UserEmail ?? string.Empty;
            _history.Add(result);

            // העברת אובייקט למסך התוצאה
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("result", result);
            await Shell.Current.GoToAsync(nameof(ResultPage), parameters);

            // כדי שב"בדיקה נוספת" השדה יהיה ריק
            MessageText = string.Empty;
        }
        catch (OperationCanceledException)
        {
            // המשתמש לחץ על "ביטול" - חוזרים להזנת ההודעה
        }
        catch (Exception)
        {
            IsFailed = true;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool value)
    {
        IsBusy = value;
        OnPropertyChanged(nameof(IsInputVisible));
    }
}
