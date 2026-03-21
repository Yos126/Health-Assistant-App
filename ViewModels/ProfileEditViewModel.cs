using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class ProfileEditViewModel : BaseViewModel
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

    public ProfileEditViewModel(IAuthService authService, IDataService dataService)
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
            Gender = profile.Gender switch { "男" => "Male", "女" => "Female", "其他" => "Other", _ => profile.Gender ?? "" };
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!string.IsNullOrWhiteSpace(HeightText) && (!double.TryParse(HeightText, out var h) || h <= 50 || h > 250))
        {
            SetError("Please enter a valid height (cm)");
            return;
        }

        if (!string.IsNullOrWhiteSpace(BirthDateText) &&
            !DateOnly.TryParseExact(BirthDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            SetError("Please enter a valid birth date (yyyy-MM-dd)");
            return;
        }

        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        HasError = false;
        IsBusy = true;
        try
        {
            var profile = await _dataService.GetProfileAsync(userId) ?? new UserProfile { UserId = userId };
            profile.UserId = userId;
            profile.Nickname = Nickname.Trim();
            profile.HeightCm = double.TryParse(HeightText, out var hv) ? hv : null;
            profile.BirthDate = DateOnly.TryParseExact(BirthDateText, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var bd) ? bd : null;
            profile.Gender = Gender;
            await _dataService.SaveProfileAsync(profile);
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
