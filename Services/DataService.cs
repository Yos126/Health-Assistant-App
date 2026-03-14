using HS.Models;

namespace HS.Services;

public class DataService : IDataService
{
    private readonly List<WeightEntry> _weights = new();
    private readonly List<UserProfile> _profiles = new();

    public Task<List<WeightEntry>> GetWeightEntriesAsync(string userId)
    {
        var result = _weights
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.RecordedAt)
            .ToList();
        return Task.FromResult(result);
    }

    public Task AddWeightEntryAsync(WeightEntry entry)
    {
        _weights.Add(entry);
        return Task.CompletedTask;
    }

    public Task<UserProfile?> GetProfileAsync(string userId)
    {
        var profile = _profiles.FirstOrDefault(p => p.UserId == userId);
        return Task.FromResult(profile);
    }

    public Task SaveProfileAsync(UserProfile profile)
    {
        var existing = _profiles.FindIndex(p => p.UserId == profile.UserId);
        if (existing >= 0)
            _profiles[existing] = profile;
        else
            _profiles.Add(profile);
        return Task.CompletedTask;
    }
}
