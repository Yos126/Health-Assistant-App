namespace HS.Services;

public interface IStepService
{
    bool IsSupported { get; }
    bool IsMonitoring { get; }
    int TodaySteps { get; }
    double TodayCaloriesBurned { get; }
    event EventHandler? StepsUpdated;
    void Start();
    void Stop();
}
