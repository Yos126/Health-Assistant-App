using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Services;

namespace HS.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = "";

    [ObservableProperty]
    private string _password = "";

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy) return;
        HasError = false;
        IsBusy = true;
        try
        {
            var (success, error) = await _authService.LoginAsync(Email, Password);
            if (success)
                await Shell.Current.GoToAsync("//MainTabs");
            else
                SetError(error ?? "登录失败");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
