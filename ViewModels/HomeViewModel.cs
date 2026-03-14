using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Services;

namespace HS.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _greetingText = "";

    [ObservableProperty]
    private string _latestWeightSummary = "";

    public HomeViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var profileTask = _dataService.GetProfileAsync(userId);
        var weightsTask = _dataService.GetWeightEntriesAsync(userId);
        await Task.WhenAll(profileTask, weightsTask);

        var profile = profileTask.Result;
        var name = !string.IsNullOrWhiteSpace(profile?.Nickname)
            ? profile!.Nickname
            : _authService.CurrentUserId != null
                ? userId.Split('@')[0]
                : "";

        var hour = DateTime.Now.Hour;
        var greeting = hour < 12 ? "早上好" : hour < 18 ? "下午好" : "晚上好";
        GreetingText = $"{greeting}，{name}";

        var weights = weightsTask.Result;
        if (weights.Count > 0)
        {
            var latest = weights[0];
            LatestWeightSummary = $"最新体重：{latest.WeightKg:F1} kg（{latest.RecordedAt:MM-dd}）";
        }
        else
        {
            LatestWeightSummary = "暂无记录";
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.Logout();
        await Shell.Current.GoToAsync("//Login");
    }
}
