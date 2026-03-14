using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Services;

namespace HS.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = "";

    [ObservableProperty]
    private string _password = "";

    [ObservableProperty]
    private string _confirmPassword = "";

    public RegisterViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (IsBusy) return;

        if (string.IsNullOrWhiteSpace(Email) ||
            !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            SetError("请输入有效的邮箱地址");
            return;
        }

        if (Password.Length < 8 ||
            !Regex.IsMatch(Password, @"[A-Z]") ||
            !Regex.IsMatch(Password, @"[a-z]"))
        {
            SetError("密码须至少 8 位，并包含大小写字母");
            return;
        }

        if (Password != ConfirmPassword)
        {
            SetError("两次输入的密码不一致");
            return;
        }

        HasError = false;
        IsBusy = true;
        try
        {
            var (success, error) = await _authService.RegisterAsync(Email, Password);
            if (success)
                await Shell.Current.GoToAsync("//Login");
            else
                SetError(error ?? "注册失败");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("//Login");
    }
}
