using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private bool _rememberMe;
    [ObservableProperty] private bool _showPassword;
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private bool _isBusy;

    public char PasswordMaskChar => ShowPassword ? '\0' : '•';

    partial void OnShowPasswordChanged(bool value)
        => OnPropertyChanged(nameof(PasswordMaskChar));

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните email и пароль.";
            return;
        }

        IsBusy = true;
        ErrorMessage = "";

        try
        {
            var result = await ApiService.Instance.PostAsync<LoginResponse>(
                "api/Auth/login",
                new { email = Email.Trim(), password = Password });

            ApiService.Instance.SetSession(result.AccessToken, result.User, RememberMe);
            Shell?.OnLoginSuccess();
            ShowToast($"Добро пожаловать, {result.User.FullName}!");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ForgotPassword()
        => ShowToast("Для сброса пароля обратитесь к администратору системы.", isError: false);
}