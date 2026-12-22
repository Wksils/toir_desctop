using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Services;

namespace Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase _currentPage = null!;
    [ObservableProperty] private bool _isAuthenticated;
    [ObservableProperty] private string _userName = "";
    [ObservableProperty] private string _userRoleAndWorkshop = "";

    [ObservableProperty] private string _toastMessage = "";
    [ObservableProperty] private bool _isToastVisible;
    [ObservableProperty] private string _toastBackground = "#1677FF";

    [ObservableProperty] private bool _isLocked;
    [ObservableProperty] private string _unlockPassword = "";
    [ObservableProperty] private string _unlockError = "";

    public MainWindowViewModel()
    {
        Shell = this;

        if (ApiService.Instance.TryRestoreSession())
            OnLoginSuccess();
        else
            CurrentPage = new LoginViewModel();
    }

    public void OnLoginSuccess()
    {
        var user = ApiService.Instance.CurrentUser!;
        UserName = user.FullName;
        UserRoleAndWorkshop = string.IsNullOrWhiteSpace(user.WorkshopName)
            ? user.Role
            : $"{user.Role} • {user.WorkshopName}";
        IsAuthenticated = true;
        Navigate("dashboard");
    }

    [RelayCommand]
    public void Navigate(string section)
    {
        CurrentPage = section switch
        {
            "dashboard" => new DashboardViewModel(),
            "equipment" => new EquipmentViewModel(),
            "orders" => new WorkOrdersViewModel(),
            "schedule" => new ScheduleViewModel(),
            "reports" => new ReportsViewModel(),
            _ => new DashboardViewModel()
        };
    }

    [RelayCommand]
    private void Logout()
    {
        ApiService.Instance.Logout();
        IsAuthenticated = false;
        IsLocked = false;
        CurrentPage = new LoginViewModel();
    }

    public void LockScreen()
    {
        if (!IsAuthenticated || IsLocked) return;
        UnlockPassword = "";
        UnlockError = "";
        IsLocked = true;
    }

    [RelayCommand]
    private async Task UnlockAsync()
    {
        if (string.IsNullOrWhiteSpace(UnlockPassword))
        {
            UnlockError = "Введите пароль";
            return;
        }

        try
        {
            var email = ApiService.Instance.CurrentUser?.Email ?? "";
            await ApiService.Instance.PostAsync<object>("api/Auth/login", new { email, password = UnlockPassword });
            IsLocked = false;
            UnlockPassword = "";
            UnlockError = "";
        }
        catch
        {
            UnlockError = "Неверный пароль";
        }
    }

    public async void ShowToast(string message, bool isError = false)
    {
        ToastMessage = message;
        ToastBackground = isError ? "#DC2626" : "#16A34A";
        IsToastVisible = true;
        await Task.Delay(2500);
        IsToastVisible = false;
    }
}

public class PlaceholderViewModel(string title) : ViewModelBase
{
    public string Title { get; } = title;
}