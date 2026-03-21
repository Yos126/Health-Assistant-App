using HS.Models;

namespace HS.Services;

public interface IDataService
{
    Task<List<WeightEntry>> GetWeightEntriesAsync(string userId);
    Task AddWeightEntryAsync(WeightEntry entry);
    Task DeleteWeightEntryAsync(string entryId);

    Task<UserProfile?> GetProfileAsync(string userId);
    Task SaveProfileAsync(UserProfile profile);
}
