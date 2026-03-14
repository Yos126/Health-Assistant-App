using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _nickname = "";

    [ObservableProperty]
    private string _heightText = "";

    [ObservableProperty]
    private string _birthDateText = "";

    [ObservableProperty]
    private string _gender = "";

    public string UserEmail =>
        _authService.TryGetUserId(out _) ? "(已登录)" : "";

    public ProfileViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var profile = await _dataService.GetProfileAsync(userId);
        if (profile != null)
        {
            Nickname = profile.Nickname;
            HeightText = profile.HeightCm?.ToString("F0") ?? "";
            BirthDateText = profile.BirthDate?.ToString("yyyy-MM-dd") ?? "";
            Gender = profile.Gender;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!string.IsNullOrWhiteSpace(HeightText))
        {
            if (!double.TryParse(HeightText, out var h) || h <= 50 || h > 250)
            {
                SetError("请输入有效的身高（cm）");
                return;
            }
        }

        if (!string.IsNullOrWhiteSpace(BirthDateText))
        {
            if (!DateOnly.TryParseExact(BirthDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                SetError("请输入有效的出生日期（yyyy-MM-dd）");
                return;
            }
        }

        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        HasError = false;
        IsBusy = true;
        try
        {
            var profile = new UserProfile
            {
                UserId = userId,
                Nickname = Nickname.Trim(),
                HeightCm = double.TryParse(HeightText, out var hv) ? hv : null,
                BirthDate = DateOnly.TryParseExact(BirthDateText, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var bd) ? bd : null,
                Gender = Gender
            };
            await _dataService.SaveProfileAsync(profile);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
