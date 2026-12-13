using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Zerostrap.UI.ViewModels.Settings;

public class NotifyPropertyChangedViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        Zerostrap.Utility.SettingGuide.Notify(this, propertyName);
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
