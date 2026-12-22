using CommunityToolkit.Mvvm.ComponentModel;

namespace Desktop.ViewModels;

public class ViewModelBase : ObservableObject
{
    public static MainWindowViewModel? Shell { get; set; }

    protected void ShowToast(string message, bool isError = false)
        => Shell?.ShowToast(message, isError);
}
