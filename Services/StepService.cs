using Plugin.Maui.Pedometer;

namespace HS.Services;

public class StepService : IStepService
{
    private const string StepsKey = "steps_today";
    private const string StepsDateKey = "steps_date";
    private const double KcalPerStep = 0.04;

    private readonly Plugin.Maui.Pedometer.IPedometer _pedometer;
    private int _persistedSteps;
    private DateTime _persistedDate = DateTime.MinValue;
    private int _sessionSteps;
    private bool _initialized;

    public StepService(Plugin.Maui.Pedometer.IPedometer pedometer)
    {
        _pedometer = pedometer;
        _pedometer.ReadingChanged += OnReadingChanged;
    }

    public bool IsSupported => _pedometer.IsSupported;
    public bool IsMonitoring => _pedometer.IsMonitoring;

    public int TodaySteps
    {
        get
        {
            if (!_initialized) LoadPersisted();
            if (_persistedDate.Date != DateTime.Today)
                return _sessionSteps;
            return _persistedSteps + _sessionSteps;
        }
    }

    public double TodayCaloriesBurned => TodaySteps * KcalPerStep;

    public void Start()
    {
        if (!IsSupported) return;
        if (IsMonitoring) return;

        LoadPersisted();
        if (_persistedDate.Date != DateTime.Today)
        {
            _persistedSteps = 0;
            _persistedDate = DateTime.Today;
        }
        _sessionSteps = 0;

        _pedometer.Start();
    }

    public void Stop()
    {
        if (IsMonitoring)
        {
            PersistSteps();
            _pedometer.Stop();
        }
    }

    private void OnReadingChanged(object? sender, PedometerData e)
    {
        _sessionSteps = e.NumberOfSteps;
        PersistSteps();
        MainThread.BeginInvokeOnMainThread(() => StepsUpdated?.Invoke(this, EventArgs.Empty));
    }

    private void LoadPersisted()
    {
        _persistedSteps = Preferences.Default.Get(StepsKey, 0);
        var dateStr = Preferences.Default.Get(StepsDateKey, "");
        _persistedDate = string.IsNullOrEmpty(dateStr) || !DateTime.TryParse(dateStr, out var d) ? DateTime.MinValue : d;
        _initialized = true;
    }

    private void PersistSteps()
    {
        var total = _persistedDate.Date == DateTime.Today ? _persistedSteps + _sessionSteps : _sessionSteps;
        Preferences.Default.Set(StepsKey, total);
        Preferences.Default.Set(StepsDateKey, DateTime.Today.ToString("yyyy-MM-dd"));
    }

    public event EventHandler? StepsUpdated;
}
