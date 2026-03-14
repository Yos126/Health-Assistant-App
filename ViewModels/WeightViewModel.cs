using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class WeightViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private ObservableCollection<WeightEntry> _entries = new();

    [ObservableProperty]
    private string _newWeightText = "";

    [ObservableProperty]
    private string _newNote = "";

    public WeightViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var list = await _dataService.GetWeightEntriesAsync(userId);
        Entries.Clear();
        foreach (var entry in list)
            Entries.Add(entry);
    }

    [RelayCommand]
    private async Task AddEntryAsync()
    {
        if (!double.TryParse(NewWeightText, out var weight) || weight <= 0 || weight > 300)
        {
            SetError("请输入有效的体重（kg）");
            return;
        }

        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        HasError = false;
        IsBusy = true;
        try
        {
            var entry = new WeightEntry
            {
                UserId = userId,
                WeightKg = weight,
                RecordedAt = DateTime.UtcNow,
                Note = string.IsNullOrWhiteSpace(NewNote) ? null : NewNote.Trim()
            };
            await _dataService.AddWeightEntryAsync(entry);
            await LoadAsync();
            NewWeightText = "";
            NewNote = "";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
