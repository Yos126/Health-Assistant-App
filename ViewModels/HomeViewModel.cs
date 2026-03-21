using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Services;

namespace HS.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;
    private readonly IStepService _stepService;

    [ObservableProperty]
    private string _weightCardText = "—";

    [ObservableProperty]
    private string _bmiCardText = "—";

    [ObservableProperty]
    private string _stepsText = "—";

    [ObservableProperty]
    private string _caloriesBurnedText = "—";

    [ObservableProperty]
    private string _goalText = "";

    [ObservableProperty]
    private string _progressText = "";

    [ObservableProperty]
    private double _goalProgress;

    [ObservableProperty]
    private string _remainingText = "";

    [ObservableProperty]
    private bool _hasGoalProgress;

    [ObservableProperty]
    private string _trendHint = "Add weight entries to see 7-day trend";

    [ObservableProperty]
    private bool _hasTrendData;

    /// <summary>
    /// 近7日体重数据（从早到晚），用于折线图
    /// </summary>
    [ObservableProperty]
    private List<double> _trendData = new();

    public HomeViewModel(IAuthService authService, IDataService dataService, IStepService stepService)
    {
        _authService = authService;
        _dataService = dataService;
        _stepService = stepService;
        _stepService.StepsUpdated += (_, _) => UpdateStepsDisplay();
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
        var weights = weightsTask.Result;
        var latest = weights.Count > 0 ? weights[0] : null;

        WeightCardText = latest != null ? $"{latest.WeightKg:F1} kg" : "—";

        if (latest != null && profile?.HeightCm > 0)
        {
            var bmi = BmiService.CalculateBmi(latest.WeightKg, profile.HeightCm.Value);
            BmiCardText = bmi.HasValue ? bmi.Value.ToString("F1") : "—";
        }
        else
        {
            BmiCardText = "—";
        }

        UpdateStepsDisplay();

        if (profile?.TargetWeightKg > 0 && latest != null)
        {
            var start = profile.CurrentWeightKg ?? latest.WeightKg;
            var target = profile.TargetWeightKg.Value;
            var total = Math.Abs(start - target);
            var done = Math.Abs(latest.WeightKg - target);
            GoalText = $"Goal: {target:F1} kg";
            var progress = total > 0 ? Math.Clamp(1 - (done / total), 0, 1) : 0;
            GoalProgress = progress;
            ProgressText = $"{(int)(progress * 100)}%";
            RemainingText = $"Remaining: {Math.Abs(latest.WeightKg - target):F1} kg";
            HasGoalProgress = true;
        }
        else
        {
            HasGoalProgress = false;
            ProgressText = "";
        }

        // 近7日体重：按日期升序（从早到晚）供折线图使用
        var sevenDaysAgo = DateTime.Today.AddDays(-7);
        var last7 = weights
            .Where(w => w.RecordedAt.Date >= sevenDaysAgo)
            .OrderBy(w => w.RecordedAt.Date)
            .GroupBy(w => w.RecordedAt.Date)
            .Select(g => g.OrderByDescending(w => w.RecordedAt).First().WeightKg)
            .ToList();

        TrendData = new List<double>(last7);
        HasTrendData = TrendData.Count >= 2;
        if (!HasTrendData)
            TrendHint = "Add weight entries to see 7-day trend";

        _stepService.Start();
    }

    private void UpdateStepsDisplay()
    {
        if (_stepService.IsSupported)
        {
            StepsText = _stepService.TodaySteps.ToString("N0");
            CaloriesBurnedText = _stepService.TodayCaloriesBurned.ToString("F0") + " kcal";
        }
        else
        {
            StepsText = "—";
            CaloriesBurnedText = "—";
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.Logout();
        await Shell.Current.GoToAsync("//Login");
    }
}
