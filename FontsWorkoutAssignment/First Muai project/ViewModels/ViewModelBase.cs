using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace First_Muai_project.ViewModels;

public abstract class ViewModelBase : INotifyPropertyChanged
{
    private bool isBusy;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsBusy
    {
        get => isBusy;
        set
        {
            if (isBusy == value) return;
            isBusy = value;
            OnPropertyChanged();
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
